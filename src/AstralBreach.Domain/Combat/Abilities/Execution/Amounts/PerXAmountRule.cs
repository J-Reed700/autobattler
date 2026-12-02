using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>
/// PerX for each X spent, plus the source's flux times the ratio, rounded. Apex does not apply. An effect with no
/// source unit counts flux 0, so it deals only the X part.
/// </summary>
internal sealed class PerXAmountRule : AmountRule<PerXAmount>
{
    protected override int Evaluate(PerXAmount amount, StepRun run, Unit target)
    {
        int flux = run.Context.SourceUnit?.EffectiveFlux ?? 0;
        return (amount.PerX * Math.Max(0, run.Context.XValue)) + (int)Math.Round(flux * amount.FluxRatio);
    }
}
