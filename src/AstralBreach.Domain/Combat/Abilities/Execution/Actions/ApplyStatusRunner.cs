using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class ApplyStatusRunner : ActionRunner<ApplyStatusAction>
{
    protected override void Apply(ApplyStatusAction action, StepRun run, Unit target) =>
        run.Battle.ApplyStatus(run.Context.SourceId, target.Id, action.Status, action.Stacks);
}
