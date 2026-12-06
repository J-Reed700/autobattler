using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>Cleanly removes the target unit from the battlefield without triggering death rules or rewards.</summary>
internal sealed class DespawnRunner : ActionRunner<DespawnAction>
{
    protected override void Apply(DespawnAction action, StepRun run, Unit target) =>
        run.Battle.DespawnUnit(target.Id);
}
