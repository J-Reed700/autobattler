using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// The encounters an act's battles are drawn from, by tier. Content short of a tier still fills the map: an act with no
/// encounters of its own draws from every act's, no skirmish falls back to the act's first encounter, no elite to the
/// skirmishes and no boss to the act's last encounter.
/// </summary>
internal sealed record EncounterPools(
    ImmutableArray<EncounterDefId> Skirmishes,
    ImmutableArray<EncounterDefId> Elites,
    ImmutableArray<EncounterDefId> Bosses)
{
    public static EncounterPools For(int actNumber, IReadOnlyList<EncounterDefinition> encounters)
    {
        List<EncounterDefinition> ofAct = [.. encounters.Where(encounter => encounter.ActNumber == actNumber)];
        IReadOnlyList<EncounterDefinition> act = ofAct.Count > 0 ? ofAct : encounters;

        ImmutableArray<EncounterDefId> skirmishes = OrElse(
            Ids(act.Where(static encounter => encounter.Tier == EncounterTier.Skirmish)),
            Ids(act.Take(1)));
        ImmutableArray<EncounterDefId> elites = OrElse(Ids(act.Where(static encounter => encounter.Tier == EncounterTier.Elite)), skirmishes);
        ImmutableArray<EncounterDefId> bosses = OrElse(
            Ids(act.Where(static encounter => encounter.Tier == EncounterTier.Boss || encounter.IsBossEncounter)),
            Ids(act.TakeLast(1)));
        return new EncounterPools(skirmishes, elites, bosses);
    }

    private static ImmutableArray<EncounterDefId> Ids(IEnumerable<EncounterDefinition> encounters) =>
        [.. encounters.Select(static encounter => encounter.Id)];

    private static ImmutableArray<EncounterDefId> OrElse(ImmutableArray<EncounterDefId> pool, ImmutableArray<EncounterDefId> fallback) =>
        pool.IsEmpty ? fallback : pool;
}
