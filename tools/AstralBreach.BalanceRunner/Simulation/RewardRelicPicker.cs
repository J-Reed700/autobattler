using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Picks the relic an act's boss rewards: one of the boss relics, and once they are all owned, one of the rare relics.</summary>
internal static class RewardRelicPicker
{
    /// <summary>
    /// A relic the run does not own, drawn with <paramref name="rng"/>. The boss pool is drawn from first, and the rare pool
    /// only when the boss pool has nothing left, so a run draws from <paramref name="rng"/> once either way.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run owns every relic of both pools.</exception>
    public static RelicDefId Pick(
        IReadOnlyCollection<RelicDefId> owned,
        RewardRelicPools pools,
        string commanderId,
        int fightNumber,
        DeterministicRng rng) =>
        RandomUnowned(owned, pools.Boss, rng)
            ?? RandomUnowned(owned, pools.Rare, rng)
            ?? throw new InvalidOperationException(
                $"Commander '{commanderId}' owns every boss relic and rare relic, so the boss of fight {fightNumber} has none to reward.");

    private static RelicDefId? RandomUnowned(IReadOnlyCollection<RelicDefId> owned, ImmutableArray<RelicDefId> pool, DeterministicRng rng)
    {
        List<RelicDefId> available = pool.Where(relic => !owned.Contains(relic)).ToList();
        return available.Count > 0 ? available[rng.NextInt(available.Count)] : null;
    }
}
