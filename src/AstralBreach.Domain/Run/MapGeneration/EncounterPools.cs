using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// The encounters an act's battles are drawn from, by tier. Content stocks every act with its required tiers (the
/// validator checks it), so an empty required pool is broken content and refused. In Act 1, skirmishes also split
/// out their gentler half for the opening floors (<see cref="FloorRoleConstraintRule.EarlySkirmishLastFloor"/> and below)
/// so early floors never roll the act's sharpest skirmish spikes.
/// </summary>
internal sealed record EncounterPools(
    ImmutableArray<EncounterDefId> Skirmishes,
    ImmutableArray<EncounterDefId> EarlySkirmishes,
    ImmutableArray<EncounterDefId> Elites,
    ImmutableArray<EncounterDefId> Bosses)
{
    public static EncounterPools For(
        int actNumber,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        ImmutableArray<EncounterTier> required = ActMapLayout.ForAct(actNumber).RequiredEncounterTiers;
        ImmutableArray<EncounterDefinition> actSkirmishes = Matching(actNumber, encounters, EncounterTier.Skirmish);
        RequireIfNeeded(actNumber, EncounterTier.Skirmish, actSkirmishes.IsEmpty, required);
        return new(
            [.. actSkirmishes.Select(static encounter => encounter.Id)],
            EarlySkirmishPool(actNumber, actSkirmishes, units),
            Pool(actNumber, encounters, EncounterTier.Elite, required),
            Pool(actNumber, encounters, EncounterTier.Boss, required));
    }

    private static ImmutableArray<EncounterDefId> EarlySkirmishPool(
        int actNumber,
        ImmutableArray<EncounterDefinition> actSkirmishes,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        if (actNumber != RunActs.First || actSkirmishes.Length < 2)
        {
            return [];
        }

        int earlyCount = actSkirmishes.Length / 2;
        return
        [
            .. actSkirmishes
                .OrderBy(encounter => EncounterThreat.Score(encounter, units))
                .ThenBy(static encounter => encounter.Id.Value, StringComparer.Ordinal)
                .Take(earlyCount)
                .Select(static encounter => encounter.Id)
        ];
    }

    private static ImmutableArray<EncounterDefId> Pool(
        int actNumber,
        IReadOnlyList<EncounterDefinition> encounters,
        EncounterTier tier,
        ImmutableArray<EncounterTier> required)
    {
        ImmutableArray<EncounterDefinition> matched = Matching(actNumber, encounters, tier);
        RequireIfNeeded(actNumber, tier, matched.IsEmpty, required);
        return [.. matched.Select(static encounter => encounter.Id)];
    }

    private static ImmutableArray<EncounterDefinition> Matching(
        int actNumber,
        IReadOnlyList<EncounterDefinition> encounters,
        EncounterTier tier) =>
        [.. encounters.Where(encounter => encounter.ActNumber == actNumber && encounter.Tier == tier)];

    private static void RequireIfNeeded(
        int actNumber,
        EncounterTier tier,
        bool isEmpty,
        ImmutableArray<EncounterTier> required)
    {
        if (isEmpty && required.Contains(tier))
        {
            throw new InvalidOperationException($"Act {actNumber} has no {tier} encounter; content must stock every required tier of every act.");
        }
    }
}
