using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>Drains up to <see cref="DrainManaAction.Amount"/> mana from the target.</summary>
internal sealed class DrainManaRunner : ActionRunner<DrainManaAction>
{
    protected override void Apply(DrainManaAction action, StepRun run, Unit target) =>
        run.Battle.DrainMana(run.Context.SourceId, target.Id, action.Amount);
}
