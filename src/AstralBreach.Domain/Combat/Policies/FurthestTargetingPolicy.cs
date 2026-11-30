using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class FurthestTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.Furthest;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderByDescending(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}
