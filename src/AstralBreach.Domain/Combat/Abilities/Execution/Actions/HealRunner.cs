using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class HealRunner : ActionRunner<HealAction>
{
    protected override void Apply(HealAction action, StepRun run, Unit target) =>
        run.Battle.HealUnit(run.Context.SourceId, target.Id, run.Evaluate(action.Amount, target));
}
