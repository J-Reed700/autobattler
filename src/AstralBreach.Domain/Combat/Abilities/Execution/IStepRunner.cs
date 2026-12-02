using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

internal interface IStepRunner : IKindRule
{
    void Run(EffectStep step, EffectContext context, EffectKinds kinds);
}
