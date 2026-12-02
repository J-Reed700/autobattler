using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Chooses the targets of selectors of kind TSelector, in the order the step acts on them.</summary>
internal abstract class TargetChooser<TSelector> : ITargetChooser
    where TSelector : TargetSelector
{
    public Type Kind => typeof(TSelector);

    public IEnumerable<Unit> Choose(TargetSelector selector, StepRun run) => Choose((TSelector)selector, run);

    protected abstract IEnumerable<Unit> Choose(TSelector selector, StepRun run);

    protected static IEnumerable<Unit> IfAlive(Unit? unit) => unit is { IsAlive: true } ? [unit] : [];
}
