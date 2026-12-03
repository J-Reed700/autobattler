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
    public static ImmutableArray<RelicDefId> Pick(
        IReadOnlyList<RelicDefinition> pool, IReadOnlyCollection<RelicDefId> owned, int count, DeterministicRng rng)
    {
        var chosen = new List<RelicDefinition>(count);
        foreach (ImmutableArray<RelicDefinition> tier in BossRelicTiers.Unowned(pool, owned))
        {
            AppendTier([.. tier.Where(relic => !chosen.Contains(relic))], chosen, count, rng);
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
