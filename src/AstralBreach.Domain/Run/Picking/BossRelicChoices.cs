using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// The relics a beaten boss offers: unowned boss relics first, then rare ones, then any non-starter relic, each tier
/// shuffled, until the offer is full.
/// </summary>
internal static class BossRelicChoices
{
    private static readonly ImmutableArray<Func<RelicDefinition, bool>> Tiers =
    [
        static relic => relic.Rarity == RelicRarity.Boss,
        static relic => relic.Rarity == RelicRarity.Rare,
        static relic => relic.Rarity != RelicRarity.Starter
    ];

    public static ImmutableArray<RelicDefId> Pick(
        IReadOnlyList<RelicDefinition> pool, IReadOnlyCollection<RelicDefId> owned, int count, DeterministicRng rng)
    {
        var chosen = new List<RelicDefinition>(count);
        foreach (Func<RelicDefinition, bool> tier in Tiers)
        {
            AppendTier(pool.Where(relic => !owned.Contains(relic.Id) && !chosen.Contains(relic) && tier(relic)).ToList(), chosen, count, rng);
        }

        return [.. chosen.Select(static relic => relic.Id)];
    }

    private static void AppendTier(List<RelicDefinition> tierCandidates, List<RelicDefinition> chosen, int count, DeterministicRng rng)
    {
        if (chosen.Count >= count || tierCandidates.Count == 0)
        {
            return;
        }

        rng.Shuffle(tierCandidates);
        chosen.AddRange(tierCandidates.Take(count - chosen.Count));
    }
}
