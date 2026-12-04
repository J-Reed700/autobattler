using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// Words a gear module's card heading from the catalog's definition of the module, for the armory's DRAFT GEAR tab and
/// the vault's gear column alike.
/// </summary>
public static class GearCardHeadingMapper
{
    /// <summary>The heading of <paramref name="item"/>'s card.</summary>
    public static GearCardHeadingModel For(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        string stats = ItemStatSummaryText.For(item);
        return new GearCardHeadingModel(item.Rarity, BadgeText.For(item.Rarity), item.Name, stats.Length == 0 ? null : stats);
    }
}
