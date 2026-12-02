using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class GainConduitStepRunner : StepRunner<GainConduitStep>
{
    protected override void Run(GainConduitStep step, EffectContext context, EffectKinds kinds) =>
        context.Battle.AddConduit(step.Conduit);
}
