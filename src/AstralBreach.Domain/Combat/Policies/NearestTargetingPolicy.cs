using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class NearestTargetingPolicy : ITargetingPolicy
{
    public PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        return enemies
            .OrderBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();
    }
}
