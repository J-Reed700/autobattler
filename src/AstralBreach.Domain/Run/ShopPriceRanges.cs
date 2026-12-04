using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The span each Void Market offer's base price is rolled from, by its rarity, before pricing.</summary>
internal static class ShopPriceRanges
{
    /// <summary>A card's span by rarity, a rarer card dearer: a common's tops out below a rare's, a rare's at a heroic's floor.</summary>
    public static PriceRange ForCard(CardRarity rarity) => rarity switch
    {
        CardRarity.Heroic => new PriceRange(95, 120),
        CardRarity.Rare => new PriceRange(70, 95),
        CardRarity.Common or CardRarity.Starter => new PriceRange(45, 65),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown card rarity.")
    };

    /// <summary>A relic's span: rare and boss relics share the dearer one, and the cheaper starts where a heroic card's ends.</summary>
    public static PriceRange ForRelic(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Rare or RelicRarity.Boss => new PriceRange(150, 180),
        RelicRarity.Common or RelicRarity.Starter => new PriceRange(120, 145),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown relic rarity.")
    };

    /// <summary>An item's span by rarity, a rarer item dearer, up to a mythic's, which overlaps a relic's.</summary>
    public static PriceRange ForItem(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Mythic => new PriceRange(125, 155),
        ItemRarity.Rare => new PriceRange(85, 110),
        ItemRarity.Common => new PriceRange(55, 75),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown item rarity.")
    };
}
