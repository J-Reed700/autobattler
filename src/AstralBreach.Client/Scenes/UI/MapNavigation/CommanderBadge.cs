using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The header bar's commander: the portrait in a small frame then
/// the name, which names the commander's title on hover.
/// </summary>
internal sealed class CommanderBadge
{
    private readonly ArtLibrary _art;
    private readonly TextureRect _portrait;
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
            TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddChild(_portrait);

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
        _portrait.Texture = _art.GetUnitPortrait(commander.Portrait);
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
