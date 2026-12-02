using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Each cosmetic rarity's weight in a trophy drop: a draw that favors mythic trophies leans hardest towards them after
/// a boss, a plain boss drop leans towards rare ones, and an ordinary drop leans towards common ones.
/// </summary>
internal static class CosmeticDropWeights
{
    public static int For(CosmeticRarity rarity, bool preferMythic, bool isBoss) => (preferMythic, isBoss) switch
    {
        (true, _) => FavoringMythic(rarity, isBoss),
        (false, true) => rarity switch
        {
            CosmeticRarity.Mythic => 4,
            CosmeticRarity.Rare => 5,
            _ => 2
        },
        _ => rarity switch
        {
            CosmeticRarity.Mythic => 2,
            CosmeticRarity.Rare => 4,
            _ => 5
        }
    };

    private static int FavoringMythic(CosmeticRarity rarity, bool isBoss) => rarity switch
    {
        CosmeticRarity.Mythic => isBoss ? 8 : 5,
        CosmeticRarity.Rare => 4,
        _ => 1
    };
}
