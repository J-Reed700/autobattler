using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>The base amount plus a bonus for each stack of the status on the unit it applies to.</summary>
internal sealed class PlusPerTargetStatusAmountRule : AmountRule<PlusPerTargetStatusAmount>
{
    protected override int Evaluate(PlusPerTargetStatusAmount amount, StepRun run, Unit target) =>
        run.Evaluate(amount.Base, target) + (target.Statuses.GetStacks(amount.Status) * amount.BonusPerStack);
}
