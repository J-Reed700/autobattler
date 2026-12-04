using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The mono readouts along the top of a deck card's tile: its cost, type, rarity and upgrade level.</summary>
internal static class DeckCardTelemetry
{
    /// <summary>Adds the readouts' row to <paramref name="col"/>; the rarity's badge takes <paramref name="rarity"/>'s color.</summary>
    public static void Add(VBoxContainer col, DeckCardBadges badges, CardRarity rarity, Color typeColor)
    {
        ArgumentNullException.ThrowIfNull(col);
        ArgumentNullException.ThrowIfNull(badges);
        var topRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        topRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(topRow);

        var costLbl = new Label { Text = badges.Cost };
        AstralUiKit.StyleMonoLabel(costLbl, 11, AstralPalette.AccentBrass, bold: true);
        topRow.AddChild(costLbl);

        topRow.AddChild(AstralUiKit.CreateVerticalRule(12f));

        var typeLbl = new Label
        {
            Text = badges.Type,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(typeLbl, 10, typeColor, bold: true, letterSpacing: 1);
        topRow.AddChild(typeLbl);

        if (badges.Rarity is { } rarityBadge)
        {
            var rarityLbl = new Label { Text = rarityBadge };
            AstralUiKit.StyleMonoLabel(rarityLbl, 9, AstralUiKit.ForCardRarity(rarity), bold: true, letterSpacing: 1);
            topRow.AddChild(rarityLbl);
        }

        if (badges.Upgrade is { } upgradeBadge)
        {
            var upgLbl = new Label { Text = upgradeBadge };
            AstralUiKit.StyleMonoLabel(upgLbl, 10, AstralPalette.AccentBrassBright, bold: true);
            topRow.AddChild(upgLbl);
        }
    }
}
