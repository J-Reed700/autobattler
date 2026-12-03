using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.Battle;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// BattleScreen's command dock around the hand, built the same way: a panel with a hairline top edge and a row
/// holding the hand between stand-ins as wide as the energy core and the pulse controls BattleScreen puts beside it.
/// </summary>
internal static class HandDock
{
    // Where BattleScreen's layout puts the command dock in the game's window.
    public static Vector2 DockPosition => BattleLayout.CommandDock(MainRoot.WindowSize).Position;

    public static Vector2 DockSize => BattleLayout.CommandDock(MainRoot.WindowSize).Size;

    // The widths BattleScreen's energy-core margin and pulse-control margin take beside the hand.
    private const float EnergyCoreWidth = 274.0f;
    private const float ControlsWidth = 222.0f;

    public static PanelContainer Around(CardHandView hand)
    {
        ArgumentNullException.ThrowIfNull(hand);
        var dock = new PanelContainer { Name = "CommandDock", CustomMinimumSize = new Vector2(0.0f, BattleLayout.CommandDockHeight) };
        dock.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.90f),
            BorderColor = AstralPalette.HairlineStrong,
            BorderWidthTop = 1,
        });

        var row = new HBoxContainer { Name = "Row" };
        row.AddThemeConstantOverride("separation", 12);
        dock.AddChild(row);
        row.AddChild(new MarginContainer { Name = "EnergyCoreStandIn", CustomMinimumSize = new Vector2(EnergyCoreWidth, 0.0f) });
        row.AddChild(hand);
        row.AddChild(new MarginContainer { Name = "ControlsStandIn", CustomMinimumSize = new Vector2(ControlsWidth, 0.0f) });
        return dock;
    }
}
