using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class StripShieldRunner : ActionRunner<StripShieldAction>
{
    protected override void Apply(StripShieldAction action, StepRun run, Unit target) =>
        run.Battle.StripAllShield(target.Id);
}
