using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class VanguardMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Vanguard;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}
