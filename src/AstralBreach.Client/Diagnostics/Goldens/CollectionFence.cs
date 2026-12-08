using System.Runtime;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Keeps .NET garbage collections out of the frames in which Godot's finalizers run. Two golden runs on a loaded
/// machine crashed on the finalizer thread with "Disposable not registered", from Variant.Disposer.Finalize and from
/// StringName.Finalize; the cause is not established. godotengine/godot#123707 reports that exception and suspects a
/// double dispose, which this fence does not prevent. godotengine/godot#125385 suggests Godot hands native code
/// unpinned pointers into the managed values it destroys, so a compacting collection during that call could corrupt
/// the heap; this fence rules that out. A golden scene plays each frame inside a no-GC region: the one collection a
/// frame gets runs as it starts, after every finalizer the last one queued has finished, and the finalizers it queues
/// run while no collection can.
/// </summary>
internal sealed class CollectionFence
{
    // The most small objects a frame may allocate before a collection ends the fence. The campaign golden's late boss
    // battle frames (645+ node/resource blocks with 3D cosmetics and combat log entries) sit near 128 MB per frame,
    // so 256 MB keeps every frame well inside the fence without mid-frame collections.
    private const long FrameBudgetBytes = 256L * 1024 * 1024;
    private const long BytesPerMegabyte = 1024L * 1024;

    private bool _holding;
    private int _frame;

    /// <summary>
    /// Runs <paramref name="work"/> before a scene's first frame, outside every fenced frame, so it may allocate as much
    /// as it needs, then collects and lets every finalizer run, as <see cref="Stop"/> does, so the first frame starts
    /// with none queued. The work must make no engine objects: only the frames' own collections are fenced from them.
    /// </summary>
    public static T RunBeforeFirstFrame<T>(Func<T> work)
    {
        T result = work();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        return result;
    }

    /// <summary>
    /// Ends the last frame's fence, collects once, and holds collections off until the next frame starts. Call it
    /// first thing in each frame.
    /// </summary>
    /// <param name="frame">The frame about to play, which an overrun found at the next call names.</param>
    /// <exception cref="InvalidOperationException">
    /// The last frame allocated more small objects than the budget, so a collection ran during it, or the runtime
    /// can't set the budget aside.
    /// </exception>
    public void StartFrame(int frame)
    {
        Release();
        if (!GC.TryStartNoGCRegion(FrameBudgetBytes))
        {
            throw new InvalidOperationException($"The runtime could not set aside {FrameBudgetBytes / BytesPerMegabyte} MB for a frame without collections.");
        }

        _holding = true;
        _frame = frame;
    }

    /// <summary>
    /// Ends the fence and lets every finalizer run while this thread waits, so the engine shuts down with nothing
    /// left to finalize. Call it once, after the last frame.
    /// </summary>
    /// <exception cref="InvalidOperationException">The last frame allocated more small objects than the budget.</exception>
    public void Stop()
    {
        Release();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    private void Release()
    {
        if (!_holding)
        {
            return;
        }

        GC.WaitForPendingFinalizers();
        if (GCSettings.LatencyMode != GCLatencyMode.NoGCRegion)
        {
            throw new InvalidOperationException(
                $"A collection ran during frame {_frame}: the frame allocated more small objects than the " +
                $"{FrameBudgetBytes / BytesPerMegabyte} MB budget. Raise it in CollectionFence.");
        }

        GC.EndNoGCRegion();
        _holding = false;
    }
}
