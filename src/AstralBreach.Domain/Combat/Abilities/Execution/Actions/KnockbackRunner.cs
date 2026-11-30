using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// The target is pushed away from the point; a unit it collides with and the target itself take the collision
/// damage and status. Without a point, nothing happens.
/// </summary>
internal sealed class KnockbackRunner : ActionRunner<KnockbackAction>
{
    protected override void Apply(KnockbackAction action, StepRun run, Unit target)
    {
        if (run.Resolve(action.AwayFrom) is not HexCoord awayFrom)
        {
            return;
        }

        run.Battle.KnockbackUnit(
            run.Context.SourceId,
            target.Id,
            awayFrom,
            action.Distance,
            run.Evaluate(action.CollisionDamage, target),
            action.CollisionStatus?.Status,
            action.CollisionStatus?.Stacks ?? 0);
    }
}
