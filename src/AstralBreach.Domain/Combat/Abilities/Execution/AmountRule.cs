using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Computes amounts of kind TAmount for an action on the target.</summary>
internal abstract class AmountRule<TAmount> : IAmountRule
    where TAmount : Amount
{
    public Type Kind => typeof(TAmount);

    public int Evaluate(Amount amount, StepRun run, Unit target) => Evaluate((TAmount)amount, run, target);

    protected abstract int Evaluate(TAmount amount, StepRun run, Unit target);
}
