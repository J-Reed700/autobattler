using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>Summons the units one by one next to the step's point; without a point, none.</summary>
internal sealed class SummonStepRunner : StepRunner<SummonStep>
{
    protected override void Run(SummonStep step, EffectContext context, EffectKinds kinds)
    {
        if (context.Resolve(step.At) is not HexCoord anchor)
        {
            return;
        }

        for (int i = 0; i < step.Count; i++)
        {
            context.Battle.TrySummonUnitNear(step.Unit, context.SourceFaction, anchor);
        }
    }
}
