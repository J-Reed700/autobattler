using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>
/// Base plus the source's flux times the ratio, rounded; then the source's apex multiplier. An effect with no
/// source unit counts flux 0 and no multiplier, so it deals the base.
/// </summary>
internal sealed class FluxScaledAmountRule : AmountRule<FluxScaledAmount>
{
    protected override int Evaluate(FluxScaledAmount amount, StepRun run, Unit target)
    {
        Unit? source = run.Context.SourceUnit;
        return ApexScaling.Scaled(source, amount.Base, source?.EffectiveFlux ?? 0, amount.FluxRatio);
    }
}
