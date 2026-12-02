using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The heading of a gear module's card, which the armory's DRAFT GEAR tab and the vault's gear column share: the armory
/// emblem, CYBERNETIC GEAR and the rarity badge, then the module's name and the stats it grants. Each screen words it
/// with <see cref="GearCardHeadingMapper"/>.
/// </summary>
public static class GearCardHeading
{
    /// <summary>
    /// Adds <paramref name="heading"/> to <paramref name="content"/>, its emblem and badge in its rarity's color. A
    /// module granting no stats shows no stats line.
    /// </summary>
    public static void Add(ArtLibrary art, VBoxContainer content, GearCardHeadingModel heading)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(heading);
        Color rarityColor = AstralUiKit.ForItemRarity(heading.Rarity);
        OfferHeading.AddTopRow(content, art.GetMapIcon("map_icon_armory"), "CYBERNETIC GEAR", heading.RarityBadge, rarityColor);
        OfferHeading.AddName(content, heading.Name);

        if (heading.Stats is not null)
        {
            var statsLbl = new Label
            {
                Text = heading.Stats,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 11, AstralPalette.AccentBrassBright, bold: true);
            content.AddChild(statsLbl);
        }
    }
}
