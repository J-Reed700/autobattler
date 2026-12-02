using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

internal sealed class GrantManaRunner : ActionRunner<GrantManaAction>
{
    protected override void Apply(GrantManaAction action, StepRun run, Unit target) =>
        run.Battle.GrantMana(run.Context.SourceId, target.Id, action.Mana);
}
