using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Brings each special type the rolls left below its act minimum up to it, a promoted skirmish at a time, until it is
/// met or no skirmish can be promoted. Elites are promoted only where elites may stand, forges never on the floor
/// before the pre-boss forges, and a shrine goes to the second floor only when no rolled floor can take one.
/// </summary>
internal static class BudgetRepair
{
    private static readonly ImmutableArray<RepairPlan> Plans =
    [
        new(MapNodeType.Elite, [new FloorSpan(FloorRoleConstraintRule.FirstEliteFloor, RolledFloors.Last)]),
        new(MapNodeType.ForgeCamp, [new FloorSpan(RolledFloors.First, RolledFloors.Last - 1)]),
        new(MapNodeType.VoidMarket, [RolledFloors.All]),
        new(MapNodeType.ArmoryRelay, [RolledFloors.All]),
        new(MapNodeType.AnomalyShrine,
        [
            RolledFloors.All,
            new FloorSpan(FloorRoleConstraintRule.SkirmishOrShrineFloor, FloorRoleConstraintRule.SkirmishOrShrineFloor)
        ])
    ];

    public static void Repair(MapDraft draft, SpecialNodeTally tally, DeterministicRng rng)
    {
        foreach (RepairPlan plan in Plans)
        {
            RepairBudget(draft, plan, tally, rng);
        }
    }

    private static void RepairBudget(MapDraft draft, RepairPlan plan, SpecialNodeTally tally, DeterministicRng rng)
    {
        while (tally.IsShortOf(plan.Type))
        {
            int before = tally.Of(plan.Type);
            foreach (FloorSpan span in plan.Spans)
            {
                SkirmishPromotion.PromoteOne(draft, plan.Type, span, tally, rng);
                if (tally.Of(plan.Type) > before)
                {
                    break;
                }
            }

            if (tally.Of(plan.Type) == before)
            {
                return;
            }
        }
    }
}
