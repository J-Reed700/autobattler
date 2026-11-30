using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>The base amount plus a bonus for each star the step started with.</summary>
internal sealed class PlusPerStarAmountRule : AmountRule<PlusPerStarAmount>
{
    protected override int Evaluate(PlusPerStarAmount amount, StepRun run, Unit target) =>
        run.Evaluate(amount.Base, target) + (run.StartStars * amount.BonusPerStar);
}
