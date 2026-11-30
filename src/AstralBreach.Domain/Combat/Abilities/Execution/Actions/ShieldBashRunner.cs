using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// Turns a shield into a hit. Aimed at an ally, the ally's shield hits the enemy nearest it; aimed at anyone
/// else, the source's shield hits that unit. The hit is the base damage plus the shield times the ratio, rounded,
/// then the source's apex multiplier.
/// </summary>
internal sealed class ShieldBashRunner : ActionRunner<ShieldBashAction>
{
    protected override void Apply(ShieldBashAction action, StepRun run, Unit target)
    {
        EffectContext context = run.Context;
        bool allyTarget = target.Faction == context.SourceFaction;
        int shield = allyTarget ? target.Shield : context.SourceUnit?.Shield ?? 0;
        Unit? victim = allyTarget ? NearestEnemy(run, target) : target;
        if (victim is not { IsAlive: true })
        {
            return;
        }

        int damage = ApexScaling.Scaled(context.SourceUnit, action.BaseDamage, shield, action.ShieldRatio);
        run.Strike(context.SourceId, victim, damage, action.DamageType);
    }

    private static Unit? NearestEnemy(StepRun run, Unit ally) =>
        UnitQueries.NearestFirst(run.Battle, run.Context.EnemyFaction, run.Context.PositionOf(ally) ?? run.Context.TargetHex)
            .FirstOrDefault();
}
