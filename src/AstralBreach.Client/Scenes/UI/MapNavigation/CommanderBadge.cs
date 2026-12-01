using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The header bar's commander: the portrait in a small frame (the name's initial for a commander without portrait art),
/// then the name, which names the commander's title on hover.
/// </summary>
internal sealed class CommanderBadge
{
    private readonly ArtLibrary _art;
    private readonly TextureRect _portrait;
    private readonly Label _initial;
    private readonly Label _name;

    /// <summary>Builds the badge at the end of <paramref name="row"/>.</summary>
    public CommanderBadge(ArtLibrary art, HBoxContainer row)
    {
        _art = art;
        PanelContainer frame = AddFrame(row);
        _portrait = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false
        };
        frame.AddChild(_portrait);

        _initial = new Label
        {
            Text = "V",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_initial, 14, AstralPalette.AccentBrass, bold: true);
        frame.AddChild(_initial);

        _name = new Label
        {
            Text = "Commander",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        AstralUiKit.StyleBodyLabel(_name, 14, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(_name);
    }

    /// <summary>Shows <paramref name="commander"/>.</summary>
    public void Show(CommanderBadgeModel commander)
    {
        Texture2D? portrait = _art.GetUnitPortrait(commander.Portrait);
        _portrait.Texture = portrait;
        _portrait.Visible = portrait is not null;
        _initial.Visible = portrait is null;
        _initial.Text = commander.Initial;
        _name.Text = commander.Name;
        _name.TooltipText = commander.Tooltip;
    }

    private static PanelContainer AddFrame(HBoxContainer row)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(34f, 34f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, AstralPalette.HairlineStrong, cornerRadius: 2, borderWidth: 1, shadowSize: 0));
        row.AddChild(frame);
        return frame;
    }
}
