using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Runs the steps of kind TStep.</summary>
internal abstract class StepRunner<TStep> : IStepRunner
    where TStep : EffectStep
{
    public Type Kind => typeof(TStep);

    public void Run(EffectStep step, EffectContext context, EffectKinds kinds) => Run((TStep)step, context, kinds);

    protected abstract void Run(TStep step, EffectContext context, EffectKinds kinds);
}
