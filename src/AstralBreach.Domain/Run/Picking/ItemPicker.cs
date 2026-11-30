using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Draws one item from a pool, weighted by rarity. A draw that doesn't favor high rarity, which only act 1 has, keeps
/// to common and rare items while the pool has any, so mythic gear stays out of the earliest drops.
/// </summary>
internal static class ItemPicker
{
    public static ItemDefinition PickWeighted(IReadOnlyList<ItemDefinition> pool, DeterministicRng rng, ItemDraw draw)
    {
        List<ItemDefinition> candidates = Candidates(pool, draw);
        return candidates[WeightedPick.Index(candidates, item => ItemDropWeights.For(item.Rarity, draw), rng)];
    }

    private static List<ItemDefinition> Candidates(IReadOnlyList<ItemDefinition> pool, ItemDraw draw)
    {
        if (draw.PreferHighRarity)
        {
            return [.. pool];
        }

        var earlyItems = pool.Where(static item => item.Rarity is ItemRarity.Common or ItemRarity.Rare).ToList();
        return earlyItems.Count > 0 ? earlyItems : [.. pool];
    }
}
