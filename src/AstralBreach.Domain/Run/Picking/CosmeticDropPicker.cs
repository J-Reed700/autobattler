using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>Draws an eligible unowned hero trophy weighted by rarity; none when every eligible trophy is owned.</summary>
internal static class CosmeticDropPicker
{
    public static CosmeticDefId? Pick(
        IReadOnlyList<HeroCosmeticDefinition> pool,
        IReadOnlySet<CosmeticDefId> owned,
        DeterministicRng rng,
        bool preferMythic,
        bool isBoss,
        bool isApex)
    {
        var unowned = pool
            .Where(cosmetic => !owned.Contains(cosmetic.Id) && cosmetic.Acquisition.Unlock.IsEligibleForDrop(isBoss, isApex))
            .ToList();
        if (unowned.Count == 0)
        {
            return null;
        }

        return WeightedDraw.Pick(unowned, cosmetic => CosmeticDropWeights.For(cosmetic.Rarity, preferMythic, isBoss), rng).Id;
    }
}
