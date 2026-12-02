using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// The target ally dies to lethal True damage (not a hit of the step), the source's living commander heals, and
/// the enemy with the least health plus shield takes the burst.
/// </summary>
internal sealed class SacrificeRunner : ActionRunner<SacrificeAction>
{
    protected override void Apply(SacrificeAction action, StepRun run, Unit target)
    {
        IBattleCombatContext battle = run.Battle;
        EffectContext context = run.Context;
        battle.DealDamage(context.SourceId, target.Id, LethalDamage.For(target), DamageType.True, isAbilityDamage: true);
        if (battle.GetCommander(context.SourceFaction) is { IsAlive: true } commander && action.CommanderHeal > 0)
        {
            battle.HealUnit(context.SourceId, commander.Id, action.CommanderHeal);
        }

        if (UnitQueries.LowestHealth(battle, context.EnemyFaction) is Unit enemy)
        {
            run.Strike(context.SourceId, enemy, run.Evaluate(action.BurstDamage, enemy), action.BurstDamageType);
        }
    }
}
