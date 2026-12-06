using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// Relocates the target unit (including multi-hex immovable units) using the action's strategy and optional
/// destination point, displacing any single-hex occupants to their nearest open hexes.
/// </summary>
internal sealed class RelocateRunner : ActionRunner<RelocateAction>
{
    protected override void Apply(RelocateAction action, StepRun run, Unit target)
    {
        HexCoord? destination = action.Destination is not null ? run.Resolve(action.Destination) : null;
        run.Battle.TryRelocateUnit(target.Id, action.Strategy, destination);
    }
}
