using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// Builds a synergy drawer row: the trait's name and unit count on a tactical panel, edged in the trait's accent while
/// its synergy is active. It lights up under the pointer and opens the trait's codex entry when clicked.
/// </summary>
internal static class TraitRow
{
    /// <summary>Adds the row <paramref name="look"/> describes to the end of <paramref name="list"/>.</summary>
    public static void AddTo(VBoxContainer list, TraitRowLook look, BattleScreenState state)
    {
        StyleBoxFlat rowStyle = RowStyle(look);
        StyleBoxFlat hoverStyle = (StyleBoxFlat)rowStyle.Duplicate();
        hoverStyle.BgColor = AstralPalette.SurfaceHover;
        hoverStyle.BorderColor = look.IsActive ? AstralPalette.AccentBrassBright : AstralPalette.HairlineStrong;

        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            TooltipText = look.Tooltip
        };
        panel.AddThemeStyleboxOverride("panel", rowStyle);
        panel.MouseEntered += () => panel.AddThemeStyleboxOverride("panel", hoverStyle);
        panel.MouseExited += () => panel.AddThemeStyleboxOverride("panel", rowStyle);
        panel.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
            {
                state.Sfx?.PlayUiClick();
                GlossaryRequests.Open(panel, look.GlossaryId);
                panel.AcceptEvent();
            }
        };
        list.AddChild(panel);
        AddReadout(panel, look);
    }

    // The row's panel: raised and edged in the trait's accent while active, sunken and dim until then.
    private static StyleBoxFlat RowStyle(TraitRowLook look)
    {
        if (!look.IsActive)
        {
            return AstralUiKit.MakeTacticalPanel(BattleScreenPalette.InactiveTraitRow, AstralPalette.Hairline, cornerRadius: 2, borderWidth: 1, shadowSize: 0);
        }

        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.ForTrait(look.Trait),
            cornerRadius: 2,
            borderWidth: 1,
            shadowSize: 0);
        style.BorderWidthLeft = 2;
        return style;
    }

    // The name, then the unit count in the trait's accent while active.
    private static void AddReadout(PanelContainer panel, TraitRowLook look)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 6);
        margin.AddChild(row);

        var name = new Label
        {
            Text = look.Name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(name, 10, look.IsActive ? AstralPalette.TextPrimary : AstralPalette.TextDim, bold: look.IsActive, letterSpacing: 1);
        row.AddChild(name);

        var count = new Label
        {
            Text = look.Count,
            HorizontalAlignment = HorizontalAlignment.Right,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(count, 11, look.IsActive ? AstralPalette.ForTrait(look.Trait) : AstralPalette.TextDim, bold: look.IsActive);
        row.AddChild(count);
    }
}
