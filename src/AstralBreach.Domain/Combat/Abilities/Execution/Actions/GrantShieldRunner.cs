using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class GrantShieldRunner : ActionRunner<GrantShieldAction>
{
    protected override void Apply(GrantShieldAction action, StepRun run, Unit target) =>
        run.Battle.GrantShield(run.Context.SourceId, target.Id, run.Evaluate(action.Amount, target));
}
