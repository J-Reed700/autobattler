using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// BattleScreen's right dock around the log, built the same way: a column holding the log under a stand-in for the
/// unit inspector, which BattleScreen puts above the log and gives the larger share of the column's height.
/// </summary>
internal static class CombatLogDock
{
    // Where BattleScreen's layout puts the right dock in the game's 1440 x 900 window: right of the board, below the
    // 2 px accent and 56 px top bar, and above the 244 px command dock.
    public static readonly Vector2 DockPosition = new(1132.0f, 58.0f);
    public static readonly Vector2 DockSize = new(308.0f, 598.0f);

    public static VBoxContainer Around(CombatLogPanel log)
    {
        ArgumentNullException.ThrowIfNull(log);
        var dock = new VBoxContainer
        {
            Name = "RightDock",
            CustomMinimumSize = new Vector2(308.0f, 0.0f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        dock.AddThemeConstantOverride("separation", 4);
        dock.AddChild(new Control
        {
            Name = "InspectorStandIn",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(304.0f, 0.0f),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.35f,
        });
        dock.AddChild(log);
        return dock;
    }
}
