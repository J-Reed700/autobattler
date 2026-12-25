using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Runs a golden scene inside the engine for tools/client-goldens.sh.
/// <list type="bullet">
/// <item>It reads where to write the recording from the user argument <c>--golden-out=&lt;file&gt;</c>.</item>
/// <item>It plays the scenario one frame at a time and checks every frame is the fixed 1/60 s step that
/// <c>--fixed-fps 60</c> gives, so no wall clock reaches the recording.</item>
/// <item>It plays every frame inside a <see cref="CollectionFence"/>, the first frame's setting up included, so
/// Godot's finalizers never meet a garbage collection.</item>
/// <item>Every <see cref="ProgressFrames"/> frames it prints <c>CLIENT GOLDEN SCENE PROGRESS: &lt;scene&gt; frame
/// &lt;f&gt;, &lt;n&gt; checkpoints</c>, so the script can tell a run that stalled from a slow one.</item>
/// <item>When the scenario ends it writes the recording, prints
/// <c>CLIENT GOLDEN SCENE DONE: &lt;scene&gt; &lt;n&gt; checkpoints</c> and quits.</item>
/// <item>Any failure, setting up included, is pushed as an engine error naming the scene and the frame it was playing,
/// and quits with code 1, so a broken run never passes for a short one.</item>
/// </list>
/// </summary>
internal sealed class GoldenSceneHost
{
    public const string OutputArgument = "--golden-out=";

    // Two seconds of play: about a line a second at full speed.
    private const int ProgressFrames = 120;
    private const double FrameStep = 1.0 / 60.0;

    private readonly Node _scene;
    private readonly string _sceneName;
    private readonly Func<GoldenRecording, GoldenSceneRunner> _setUp;
    private readonly GoldenRecording _recording;
    private readonly CollectionFence _fence = new();
    private GoldenSceneRunner? _runner;
    private int _frames;
    private string _outputPath = string.Empty;
    private bool _stopped;

    /// <param name="scene">The scene's root node, which the engine processes before the subject.</param>
    /// <param name="setUp">Builds the subject and the scenario on the first frame, inside the host's failure handling.</param>
    public GoldenSceneHost(Node scene, Func<GoldenRecording, GoldenSceneRunner> setUp)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(setUp);
        _scene = scene;
        _sceneName = Path.GetFileNameWithoutExtension(scene.SceneFilePath);
        _setUp = setUp;
        _recording = new GoldenRecording(_sceneName, scene.GetViewport().CanvasItemDefaultTextureFilter);
    }

    /// <summary>Plays one frame. Call it from the scene root's <c>_Process</c>.</summary>
    public void Advance(double delta)
    {
        if (_stopped)
        {
            return;
        }

        try
        {
            AdvanceChecked(delta);
        }
        catch (Exception failure)
        {
            _fence.Stop();
            GD.PushError($"CLIENT GOLDEN SCENE FAIL: {_sceneName} at frame {_frames}: {failure}");
            _stopped = true;
            _scene.GetTree().Quit(1);
        }
    }

    private void AdvanceChecked(double delta)
    {
        _frames++;
        if (delta != FrameStep)
        {
            throw new InvalidOperationException($"The frame step is {delta} s, not 1/60 s: run the scene with --fixed-fps 60.");
        }

        _fence.StartFrame(_frames);
        if (_runner is null)
        {
            _outputPath = OutputPath();
            _runner = _setUp(_recording);
        }

        _runner.Advance();
        if (_frames % ProgressFrames == 0)
        {
            GD.Print($"CLIENT GOLDEN SCENE PROGRESS: {_sceneName} frame {_frames}, {_recording.Checkpoints} checkpoints");
        }

        if (_runner.IsFinished)
        {
            File.WriteAllText(_outputPath, _recording.Text);
            GD.Print($"CLIENT GOLDEN SCENE DONE: {_sceneName} {_recording.Checkpoints} checkpoints");
            _stopped = true;

            // The capture wrapped thousands of engine objects. Collecting them here releases every one before the
            // engine shuts down, which otherwise reports the ones still held as leaked, as errors, at exit.
            _fence.Stop();
            _scene.GetTree().Quit();
        }
    }

    private static string OutputPath()
    {
        string? argument = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith(OutputArgument, StringComparison.Ordinal));
        return argument is not null && argument.Length > OutputArgument.Length
            ? argument[OutputArgument.Length..]
            : throw new InvalidOperationException($"No {OutputArgument}<file> user argument says where to write the recording.");
    }
}
