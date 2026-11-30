using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

internal sealed class FlatAmountRule : AmountRule<FlatAmount>
{
    protected override int Evaluate(FlatAmount amount, StepRun run, Unit target) => amount.Value;
}
