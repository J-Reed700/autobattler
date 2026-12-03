using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Each item rarity's weight in a draw. A high-rarity draw is weighted by its act. Any other draw is an act 1 draw,
/// since every draw after act 1 favors high rarity (see <see cref="ItemDraw.PreferHighRarity"/>), so the standard
/// weights are act 1's alone.
/// </summary>
internal static class ItemDropWeights
{
    private const int MythicBoost = 4;

    public static int For(ItemRarity rarity, ItemDraw draw) => draw.PreferHighRarity
        ? HighRarityWeight(rarity, draw.ActNumber) + (draw.BoostsMythic && rarity == ItemRarity.Mythic ? MythicBoost : 0)
        : Act1Weight(rarity);

    /// <summary>A high-rarity draw's weights by act: a mythic's grows each act and a rare's eases in act 3, so later draws lean mythic.</summary>
    private static int HighRarityWeight(ItemRarity rarity, int actNumber) => (actNumber, rarity) switch
    {
        (1, ItemRarity.Mythic) => 3,
        (2, ItemRarity.Mythic) => 5,
        (_, ItemRarity.Mythic) => 7,
        (1 or 2, ItemRarity.Rare) => 5,
        (_, ItemRarity.Rare) => 4,
        _ => 1
    };

    /// <summary>An act 1 draw's weights: a common twice as likely as a rare, and a mythic least likely, so the first act's gear stays plain.</summary>
    private static int Act1Weight(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Common => 6,
        ItemRarity.Rare => 3,
        _ => 1
    };
}
