using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Drawing;

/// <summary>
/// The Controls of a golden scene that draw themselves, and what each drew. Each Control's canvas is made here, a
/// <see cref="RecordingCanvas"/> wrapped round its own, so the engine's own redraws are what is recorded; a capture
/// writes, for each Control in the order its canvas was made, how many times the engine has drawn it and the calls of
/// its latest draw. The dummy renderer of a headless run keeps no canvas commands, so this is all a golden can see.
/// Each call is a block of its own, so a checkpoint after a draw that moved one pulsing ring writes that ring alone.
/// </summary>
internal sealed class CanvasDrawings
{
    private readonly List<DrawnControl> _controls = [];

    /// <summary>The canvas <paramref name="item"/> is to draw on from now on: its own, recorded.</summary>
    public ICanvas Record(CanvasItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        string type = item.GetType().Name;
        int earlier = _controls.Count(control => control.Type == type);
        var canvas = new RecordingCanvas(item, new ItemCanvas(item));
        _controls.Add(new DrawnControl(type, earlier == 0 ? $"draws of {type}" : $"draws of {type} #{earlier + 1}", canvas));
        return canvas;
    }

    /// <summary>Per recorded Control, a block of its draw count, then a block for each call of its latest draw.</summary>
    public IEnumerable<GoldenBlock> Blocks() => _controls.SelectMany(Blocks);

    private static IEnumerable<GoldenBlock> Blocks(DrawnControl control)
    {
        RecordingCanvas canvas = control.Canvas;
        string count = canvas.Draws == 0
            ? $"{control.Key}: never drawn"
            : $"{control.Key}: {canvas.Draws} draws, the latest with {canvas.LastDraw.Count} calls";
        IEnumerable<GoldenBlock> calls = canvas.LastDraw.Select((call, index) =>
        {
            string key = $"{control.Key}, call {index + 1}";
            return new GoldenBlock(key, $"{key}: {call}");
        });
        return calls.Prepend(new GoldenBlock(control.Key, count));
    }

    // One recorded Control: its class, which names it, its block's key, and its canvas.
    private sealed record DrawnControl(string Type, string Key, RecordingCanvas Canvas);
}
