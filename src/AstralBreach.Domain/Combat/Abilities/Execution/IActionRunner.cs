using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

internal interface IActionRunner : IKindRule
{
    void Apply(UnitAction action, StepRun run, Unit target);
}
