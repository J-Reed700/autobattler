using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class NearestTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.Nearest;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}
