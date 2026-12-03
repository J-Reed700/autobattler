using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>The target is pulled toward the point; without a point, it stays.</summary>
internal sealed class PullRunner : ActionRunner<PullAction>
{
    protected override void Apply(PullAction action, StepRun run, Unit target)
    {
        if (run.Resolve(action.Toward) is HexCoord toward)
        {
            run.Battle.TryPullUnitToward(target.Id, toward, action.Distance);
        }
    }
}
