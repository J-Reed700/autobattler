using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>Half the inner amount, rounded down, but at least AtLeast.</summary>
internal sealed class HalfAmountRule : AmountRule<HalfAmount>
{
    protected override int Evaluate(HalfAmount amount, StepRun run, Unit target) =>
        Math.Max(amount.AtLeast, run.Evaluate(amount.Of, target) / 2);
}
