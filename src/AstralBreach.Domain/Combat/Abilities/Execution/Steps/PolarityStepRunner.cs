using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>Runs the Solar step while the battle is Solar, else the Umbral step.</summary>
internal sealed class PolarityStepRunner : StepRunner<PolarityStep>
{
    protected override void Run(PolarityStep step, EffectContext context, EffectKinds kinds) =>
        kinds.Run(context.Battle.Polarity == BattlePolarity.Solar ? step.Solar : step.Umbral, context);
}
