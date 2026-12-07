using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// Relocates the target unit (including multi-hex immovable units) using the action's strategy,
/// displacing any single-hex occupants to their nearest open hexes.
/// </summary>
internal sealed class RelocateRunner : ActionRunner<RelocateAction>
{
    protected override void Apply(RelocateAction action, StepRun run, Unit target) =>
        run.Battle.TryRelocateUnit(target.Id, action.Strategy);
}
