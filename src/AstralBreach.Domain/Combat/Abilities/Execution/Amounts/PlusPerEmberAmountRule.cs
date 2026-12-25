using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>The base amount plus a bonus for each Ember the step started with.</summary>
internal sealed class PlusPerEmberAmountRule : AmountRule<PlusPerEmberAmount>
{
    protected override int Evaluate(PlusPerEmberAmount amount, StepRun run, Unit target) =>
        run.Evaluate(amount.Base, target) + (run.StartEmbers * amount.BonusPerEmber);
}
