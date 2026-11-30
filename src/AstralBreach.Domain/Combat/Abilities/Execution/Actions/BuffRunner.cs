using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class BuffRunner : ActionRunner<BuffAction>
{
    protected override void Apply(BuffAction action, StepRun run, Unit target) =>
        run.Battle.BuffUnitStats(target.Id, action.Modifier);
}
