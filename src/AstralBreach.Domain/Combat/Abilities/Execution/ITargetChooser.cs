using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

internal interface ITargetChooser : IKindRule
{
    IEnumerable<Unit> Choose(TargetSelector selector, StepRun run);
}
