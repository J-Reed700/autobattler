using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

internal sealed class ShiftPolarityStepRunner : StepRunner<ShiftPolarityStep>
{
    protected override void Run(ShiftPolarityStep step, EffectContext context, EffectKinds kinds) =>
        context.Battle.ShiftPolarity(step.BonusConduit);
}
