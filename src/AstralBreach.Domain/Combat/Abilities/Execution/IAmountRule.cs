using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

internal interface IAmountRule : IKindRule
{
    int Evaluate(Amount amount, StepRun run, Unit target);
}
