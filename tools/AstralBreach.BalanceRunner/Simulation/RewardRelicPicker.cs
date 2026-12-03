using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Picks the relic an act's boss rewards from the first tier the game offers that holds one the run lacks.</summary>
internal static class RewardRelicPicker
{
    /// <summary>
    /// A relic the run does not own, drawn with <paramref name="rng"/> from the first of <see cref="BossRelicTiers"/>'s
    /// tiers that has one, so a run draws from <paramref name="rng"/> once.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run owns every relic a boss can offer.</exception>
    public static RelicDefId Pick(
        IReadOnlyCollection<RelicDefId> owned,
        ImmutableArray<RelicDefinition> relics,
        string commanderId,
        int fightNumber,
        DeterministicRng rng)
    {
        ImmutableArray<RelicDefinition> available = BossRelicTiers.Unowned(relics, owned).FirstOrDefault(tier => !tier.IsEmpty);
        return available.IsDefaultOrEmpty
            ? throw new InvalidOperationException(
                $"Commander '{commanderId}' owns every relic a boss offers, so the boss of fight {fightNumber} has none to reward.")
            : available[rng.NextInt(available.Length)].Id;
    }
}
