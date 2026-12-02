using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>Draws a hero trophy the player doesn't own yet, weighted by rarity; none when every trophy is owned.</summary>
internal static class CosmeticDropPicker
{
    public static CosmeticDefId? Pick(
        IReadOnlyList<HeroCosmeticDefinition> pool,
        IReadOnlySet<CosmeticDefId> owned,
        DeterministicRng rng,
        bool preferMythic,
        bool isBoss)
    {
        var unowned = pool.Where(cosmetic => !owned.Contains(cosmetic.Id)).ToList();
        if (unowned.Count == 0)
        {
            return null;
        }

        return unowned[WeightedPick.Index(unowned, cosmetic => CosmeticDropWeights.For(cosmetic.Rarity, preferMythic, isBoss), rng)].Id;
    }
}
