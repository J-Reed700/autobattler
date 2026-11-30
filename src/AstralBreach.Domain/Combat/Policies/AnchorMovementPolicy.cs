using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class AnchorMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Anchor;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null) => MovementDecision.Stay;
}
