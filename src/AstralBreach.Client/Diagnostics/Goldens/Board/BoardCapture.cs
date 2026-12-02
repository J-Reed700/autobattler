using AstralBreach.Client.Scenes.Board;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The board golden's state: the scene's node tree, then what the dummy renderer of a headless run can't keep, the
/// draw calls of each board's latest overlay draw.
/// </summary>
internal sealed class BoardCapture
{
    private readonly NodeTreeDump _dump = new();
    private readonly Node _scene;
    private readonly BoardOverlays _overlays;

    public BoardCapture(Node scene, BoardOverlays overlays)
    {
        _scene = scene;
        _overlays = overlays;
    }

    public GoldenState Capture() =>
        _dump.Capture(_scene).Append(_scene.GetChildren().OfType<HexBoard3DView>().Select(_overlays.LastDraw));
}
