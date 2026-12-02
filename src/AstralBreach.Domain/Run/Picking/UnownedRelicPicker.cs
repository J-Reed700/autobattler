using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Picks relics the run doesn't own: ordinary relics of the commander's faction first, widening to any non-starter relic
/// and then to any relic when too few are left. Rare relics can be favored; otherwise every candidate is equally likely.
/// </summary>
internal sealed class UnownedRelicPicker(IReadOnlyList<RelicDefinition> pool, IReadOnlyCollection<RelicDefId> owned, CommanderFaction faction)
{
    private const int FavoredRareWeight = 3;
    private const int OtherWeight = 1;

    public List<RelicDefinition> Pick(int count, DeterministicRng rng, bool preferRare) =>
        Pick(count, rng, preferRare, new HashSet<RelicDefId>());

    /// <summary>Picks as <see cref="Pick(int, DeterministicRng, bool)"/> does, never picking one of <paramref name="excluded"/>.</summary>
    public List<RelicDefinition> Pick(int count, DeterministicRng rng, bool preferRare, IReadOnlySet<RelicDefId> excluded)
    {
        List<RelicDefinition> candidates = Candidates(count, excluded);
        return preferRare ? PickFavoringRare(candidates, count, rng) : PickShuffled(candidates, count, rng);
    }

    private List<RelicDefinition> Candidates(int count, IReadOnlySet<RelicDefId> excluded)
    {
        var unavailable = new HashSet<RelicDefId>(owned);
        unavailable.UnionWith(excluded);
        var candidates = pool
            .Where(relic => !unavailable.Contains(relic.Id) &&
                            relic.Rarity is not (RelicRarity.Starter or RelicRarity.Boss) &&
                            faction.Fits(relic.FactionTag))
            .ToList();
        if (candidates.Count < count)
        {
            AddMissing(candidates, unavailable, static relic => relic.Rarity != RelicRarity.Starter);
        }

        if (candidates.Count < count)
        {
            AddMissing(candidates, unavailable, static _ => true);
        }

        return candidates;
    }

    private void AddMissing(List<RelicDefinition> candidates, HashSet<RelicDefId> unavailable, Func<RelicDefinition, bool> predicate)
    {
        foreach (RelicDefinition relic in pool)
        {
            if (!unavailable.Contains(relic.Id) && predicate(relic) && !candidates.Exists(candidate => candidate.Id == relic.Id))
            {
                candidates.Add(relic);
            }
        }
    }

    private static List<RelicDefinition> PickFavoringRare(List<RelicDefinition> candidates, int count, DeterministicRng rng)
    {
        int toPick = Math.Min(count, candidates.Count);
        var picked = new List<RelicDefinition>(toPick);
        for (int k = 0; k < toPick && candidates.Count > 0; k++)
        {
            int index = WeightedPick.Index(candidates, static relic => relic.Rarity == RelicRarity.Rare ? FavoredRareWeight : OtherWeight, rng);
            picked.Add(candidates[index]);
            candidates.RemoveAt(index);
        }

        return picked;
    }

    private static List<RelicDefinition> PickShuffled(List<RelicDefinition> candidates, int count, DeterministicRng rng)
    {
        rng.Shuffle(candidates);
        return candidates.GetRange(0, Math.Min(count, candidates.Count));
    }
}
