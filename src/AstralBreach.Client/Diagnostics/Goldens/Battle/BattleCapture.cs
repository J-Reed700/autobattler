using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The battle golden's state: the scene's node tree, the battle screen's whole subtree among it, then what the dummy
/// renderer of a headless run can't keep, the draw calls of the board overlay's latest draw.
/// </summary>
internal sealed class BattleCapture
{
    private readonly NodeTreeDump _dump = new();
    private readonly Node _scene;
    private readonly BattleBoardOverlay _overlay;

    public BattleCapture(Node scene, BattleBoardOverlay overlay)
    {
        _scene = scene;
        _overlay = overlay;
    }

    public GoldenState Capture() => _dump.Capture(_scene).Append([_overlay.LastDraw()]);
}
