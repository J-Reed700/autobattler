using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

internal interface IRiderRule : IKindRule
{
    bool Permits(StepRider rider, StepRun run);

    void Before(StepRider rider, StepRun run);

    void OnHit(StepRider rider, StepRun run, UnitId? attackerId, Unit victim);

    void After(StepRider rider, StepRun run);
}
