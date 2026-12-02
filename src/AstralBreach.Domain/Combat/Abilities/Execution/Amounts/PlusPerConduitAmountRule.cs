using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>The base amount plus a bonus for each point of Conduit the step started with.</summary>
internal sealed class PlusPerConduitAmountRule : AmountRule<PlusPerConduitAmount>
{
    protected override int Evaluate(PlusPerConduitAmount amount, StepRun run, Unit target) =>
        run.Evaluate(amount.Base, target) + (run.StartConduit * amount.BonusPerConduit);
}
