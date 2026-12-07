using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The header bar's commander: the portrait in a 34x34 cosmetic-capable frame then
/// the name, which names the commander's title on hover.
/// </summary>
internal sealed class CommanderBadge
{
    private readonly ArtLibrary _art;
    private readonly CosmeticPortraitFrame _portrait;
    private readonly Label _name;

    /// <summary>Builds the badge at the end of <paramref name="row"/>.</summary>
    public CommanderBadge(ArtLibrary art, HBoxContainer row)
    {
        _art = art;
        _portrait = new CosmeticPortraitFrame(34.0f, AstralPalette.HairlineStrong, margin: 1.0f);
        row.AddChild(_portrait);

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
        _portrait.SetPortrait(_art.GetUnitPortrait(commander.Portrait));
        _portrait.ApplyCosmetics(commander.Cosmetics);
        _name.Text = commander.Name;
        _name.TooltipText = commander.Tooltip;
    }
}
