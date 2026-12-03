using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// The tiers a beaten boss offers its relics from, in the order it falls back through them: boss relics, then rare
/// ones, then any non-starter relic.
/// </summary>
public static class BossRelicTiers
{
    private static readonly ImmutableArray<Func<RelicDefinition, bool>> Tiers =
    [
        static relic => relic.Rarity == RelicRarity.Boss,
        static relic => relic.Rarity == RelicRarity.Rare,
        static relic => relic.Rarity != RelicRarity.Starter
    ];

    /// <summary>
    /// The relics of <paramref name="pool"/> not in <paramref name="owned"/> that each tier offers, in pool order, the
    /// first tier first. A relic of an earlier tier is also in the last.
    /// </summary>
    public static ImmutableArray<ImmutableArray<RelicDefinition>> Unowned(
        IEnumerable<RelicDefinition> pool, IReadOnlyCollection<RelicDefId> owned)
    {
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(owned);
        List<RelicDefinition> unowned = [.. pool.Where(relic => !owned.Contains(relic.Id))];
        return [.. Tiers.Select(tier => unowned.Where(tier).ToImmutableArray())];
    }
}
