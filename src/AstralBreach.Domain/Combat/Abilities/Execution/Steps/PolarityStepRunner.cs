using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>Runs the Solar step while the battle is Solar, else the Umbral step.</summary>
internal sealed class PolarityStepRunner : StepRunner<PolarityStep>
{
    protected override void Run(PolarityStep step, EffectContext context, EffectKinds kinds)
    {
        EffectStep chosen = context.Battle.Polarity switch
        {
            BattlePolarity.Solar => step.Solar,
            BattlePolarity.Umbral => step.Umbral,
            _ => throw new ArgumentOutOfRangeException(nameof(context), context.Battle.Polarity, "Unknown battle polarity.")
        };
        kinds.Run(chosen, context);
    }
}
