using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class CleanseRunner : ActionRunner<CleanseAction>
{
    protected override void Apply(CleanseAction action, StepRun run, Unit target) =>
        run.Battle.CleanseUnitStatuses(target.Id);
}
