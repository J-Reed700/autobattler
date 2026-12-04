using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// The encounters an act's battles are drawn from, by tier. Content stocks every act with a skirmish, an elite and a
/// boss (the validator checks it), so an empty pool is broken content and refused.
/// </summary>
internal sealed record EncounterPools(
    ImmutableArray<EncounterDefId> Skirmishes,
    ImmutableArray<EncounterDefId> Elites,
    ImmutableArray<EncounterDefId> Bosses)
{
    public static EncounterPools For(int actNumber, IReadOnlyList<EncounterDefinition> encounters) => new(
        Pool(actNumber, encounters, EncounterTier.Skirmish),
        Pool(actNumber, encounters, EncounterTier.Elite),
        Pool(actNumber, encounters, EncounterTier.Boss));

    private static ImmutableArray<EncounterDefId> Pool(int actNumber, IReadOnlyList<EncounterDefinition> encounters, EncounterTier tier)
    {
        ImmutableArray<EncounterDefId> pool =
            [.. encounters.Where(encounter => encounter.ActNumber == actNumber && encounter.Tier == tier).Select(static encounter => encounter.Id)];
        return pool.IsEmpty
            ? throw new InvalidOperationException($"Act {actNumber} has no {tier} encounter; content must stock every tier of every act.")
            : pool;
    }
}
