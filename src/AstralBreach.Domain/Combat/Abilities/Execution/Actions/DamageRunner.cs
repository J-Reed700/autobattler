using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class DamageRunner : ActionRunner<DamageAction>
{
    protected override void Apply(DamageAction action, StepRun run, Unit target) =>
        run.Strike(run.Context.SourceId, target, run.Evaluate(action.Amount, target), action.DamageType);
}
