using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Applies actions of kind TAction to one living target.</summary>
internal abstract class ActionRunner<TAction> : IActionRunner
    where TAction : UnitAction
{
    public Type Kind => typeof(TAction);

    public void Apply(UnitAction action, StepRun run, Unit target) => Apply((TAction)action, run, target);

    protected abstract void Apply(TAction action, StepRun run, Unit target);
}
