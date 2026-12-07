using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// The target swaps places with a partner: the source's living commander, or when the target is the commander,
/// the ally farthest from it. Both are shielded, then both gain the attack bonus.
/// </summary>
internal sealed class SwapRunner : ActionRunner<SwapAction>
{
    protected override void Apply(SwapAction action, StepRun run, Unit target)
    {
        if (target.IsImmovable || PartnerFor(run, target) is not Unit partner)
        {
            return;
        }

        IBattleCombatContext battle = run.Battle;
        UnitId? sourceId = run.Context.SourceId;
        battle.TrySwapUnits(target.Id, partner.Id);
        int shield = run.Evaluate(action.Shield, target);
        if (shield > 0)
        {
            battle.GrantShield(sourceId, target.Id, shield);
            battle.GrantShield(sourceId, partner.Id, shield);
        }

        if (action.AttackBonus > 0)
        {
            var bonus = new StatModifier { Attack = action.AttackBonus };
            battle.BuffUnitStats(target.Id, bonus);
            battle.BuffUnitStats(partner.Id, bonus);
        }
    }

    private static Unit? PartnerFor(StepRun run, Unit target)
    {
        EffectContext context = run.Context;
        if (run.Battle.GetCommander(context.SourceFaction) is { IsAlive: true, IsImmovable: false } commander && commander.Id != target.Id)
        {
            return commander;
        }

        bool hasTargetPos = run.Battle.Grid.GetUnitPosition(target.Id).HasValue;
        return run.Battle.GetAliveUnits(context.SourceFaction)
            .Where(unit => unit.Id != target.Id && !unit.IsImmovable)
            .OrderByDescending(unit => hasTargetPos && run.Battle.Grid.GetUnitPosition(unit.Id).HasValue
                ? run.Battle.Grid.DistanceBetween(target.Id, unit.Id)
                : -1)
            .ThenBy(unit => unit.Id)
            .FirstOrDefault();
    }
}
