using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>Draws an unowned hero trophy that its drop source can drop, weighted by rarity; none when every such trophy is owned.</summary>
internal static class CosmeticDropPicker
{
    public static CosmeticDefId? Pick(
        IReadOnlyList<HeroCosmeticDefinition> pool,
        IReadOnlySet<CosmeticDefId> owned,
        DeterministicRng rng,
        CosmeticDropSource source,
        CosmeticDropLean lean)
    {
        var droppable = pool
            .Where(cosmetic => !owned.Contains(cosmetic.Id) && cosmetic.Acquisition.Unlock.IsEligibleForDrop(source))
            .ToList();
        if (droppable.Count == 0)
        {
            return null;
        }

        return WeightedDraw.Pick(droppable, cosmetic => CosmeticDropWeights.For(cosmetic.Rarity, source, lean), rng).Id;
    }
}
