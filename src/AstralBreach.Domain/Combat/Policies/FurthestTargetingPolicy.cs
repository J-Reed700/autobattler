using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class FurthestTargetingPolicy : ITargetingPolicy
{
    public PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        return enemies
            .OrderByDescending(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();
    }
}
