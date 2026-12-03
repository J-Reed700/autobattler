using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>The target is promoted a tier; a commander is not.</summary>
internal sealed class PromoteRunner : ActionRunner<PromoteAction>
{
    protected override void Apply(PromoteAction action, StepRun run, Unit target)
    {
        if (!target.IsCommander)
        {
            run.Battle.TryPromoteUnit(target.Id);
        }
    }
}
