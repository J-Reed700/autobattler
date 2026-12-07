using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Marks the draft's sector modifiers: first its Overclocked apex elites, late elites first for high-impact path
/// choices, then FTL-style hazards on the rolled floors' other battles, more of them each act.
/// </summary>
internal static class SectorModifierAssigner
{
    /// <summary>From this act, a map with at least <see cref="MinElitesForSecondApex"/> elites overclocks a second one.</summary>
    private const int FirstActWithSecondApex = 3;

    private const int MinElitesForSecondApex = 3;

    /// <summary>
    /// The second apex such a map overclocks, beyond the one the rule asks for: a choice to raise late acts' threat.
    /// </summary>
    private const int LateActExtraApexElites = 1;

    private static readonly ImmutableArray<SectorModifier> SectorHazards =
    [
        SectorModifier.IonStorm,
        SectorModifier.ReinforcedPerimeter,
        SectorModifier.FluxSurge,
        SectorModifier.BountySignal,
        SectorModifier.GravityWell
    ];

    public static void Assign(int actNumber, MapDraft draft, DeterministicRng rng)
    {
        OverclockApexElites(actNumber, draft, rng);
        MarkHazards(actNumber, draft, rng);
    }

    private static void OverclockApexElites(int actNumber, MapDraft draft, DeterministicRng rng)
    {
        List<MapDraftNode> elites =
        [
            .. draft.NodesOn(new FloorSpan(FloorRoleConstraintRule.FirstEliteFloor, RolledFloors.Last))
                .Where(static node => node.Type == MapNodeType.Elite)
        ];
        int apexCount = actNumber >= FirstActWithSecondApex && elites.Count >= MinElitesForSecondApex
            ? ActDensityBudgetRule.MinApexElites + LateActExtraApexElites
            : ActDensityBudgetRule.MinApexElites;

        List<MapDraftNode> late = [.. elites.Where(static elite => RolledFloors.IsLate(elite.Floor))];
        List<MapDraftNode> early = [.. elites.Where(static elite => !RolledFloors.IsLate(elite.Floor))];
        rng.Shuffle(late);
        rng.Shuffle(early);
        foreach (MapDraftNode apex in late.Concat(early).Take(apexCount))
        {
            apex.Mark(SectorModifier.Overclocked);
        }
    }

    /// <summary>An apex elite keeps its overclock; each other battle draws for a hazard, and on a hit, for which.</summary>
    private static void MarkHazards(int actNumber, MapDraft draft, DeterministicRng rng)
    {
        double chance = HazardChance(actNumber);
        IEnumerable<MapDraftNode> exposed = draft.NodesOn(RolledFloors.All)
            .Where(static node => ActMapNodeClassification.IsCombatEncounter(node.AssignedType) && node.Modifier == SectorModifier.None);
        foreach (MapDraftNode node in exposed)
        {
            if (rng.NextDouble() < chance)
            {
                node.Mark(SectorHazards[rng.NextInt(SectorHazards.Length)]);
            }
        }
    }

    /// <summary>The generator refuses a number that is no act before any pass runs, so only an act reaches here.</summary>
    private static double HazardChance(int actNumber) => actNumber switch
    {
        1 => 0.34,
        2 => 0.46,
        3 => 0.56,
        4 => 0.65,
        5 => 0.72,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no hazard chance.")
    };
}
