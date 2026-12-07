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

    /// <summary>A high-rarity draw's weights by act: a mythic's grows each act and a rare's eases in later acts, so deeper draws lean mythic.</summary>
    private static int HighRarityWeight(ItemRarity rarity, int actNumber) => rarity switch
    {
        ItemRarity.Mythic => actNumber switch
        {
            1 => 3,
            2 => 5,
            3 => 7,
            4 => 10,
            5 => 14,
            _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no item drop weights.")
        },
        ItemRarity.Rare => actNumber switch
        {
            1 or 2 => 5,
            3 => 4,
            4 => 3,
            5 => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no item drop weights.")
        },
        ItemRarity.Common => actNumber is 1 or 2 or 3 or 4 or 5
            ? 1
            : throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no item drop weights."),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown item rarity.")
    };

    /// <summary>An act 1 draw's weights: a common twice as likely as a rare, and a mythic least likely, so the first act's gear stays plain.</summary>
    private static int Act1Weight(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Common => 6,
        ItemRarity.Rare => 3,
        ItemRarity.Mythic => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown item rarity.")
    };
}
