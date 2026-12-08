using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Each cosmetic rarity's weight in a trophy drop: a draw that leans mythic favors mythic trophies, hardest after a
/// boss, a plain boss drop leans towards rare ones, and an ordinary elite drop leans towards uncommon ones.
/// </summary>
internal static class CosmeticDropWeights
{
    public static int For(CosmeticRarity rarity, CosmeticDropSource source, CosmeticDropLean lean) => source switch
    {
        CosmeticDropSource.ActBoss => lean switch
        {
            CosmeticDropLean.Mythic => Weigh(rarity, mythic: 8, rare: 4, uncommon: 1),
            CosmeticDropLean.Ordinary => Weigh(rarity, mythic: 4, rare: 5, uncommon: 2),
            _ => throw new ArgumentOutOfRangeException(nameof(lean), lean, "Unknown cosmetic drop lean.")
        },
        CosmeticDropSource.Elite or CosmeticDropSource.ApexElite => lean switch
        {
            CosmeticDropLean.Mythic => Weigh(rarity, mythic: 5, rare: 4, uncommon: 1),
            CosmeticDropLean.Ordinary => Weigh(rarity, mythic: 2, rare: 4, uncommon: 5),
            _ => throw new ArgumentOutOfRangeException(nameof(lean), lean, "Unknown cosmetic drop lean.")
        },
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown cosmetic drop source.")
    };

    private static int Weigh(CosmeticRarity rarity, int mythic, int rare, int uncommon) => rarity switch
    {
        CosmeticRarity.Mythic => mythic,
        CosmeticRarity.Rare => rare,
        CosmeticRarity.Uncommon => uncommon,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown cosmetic rarity.")
    };
}
