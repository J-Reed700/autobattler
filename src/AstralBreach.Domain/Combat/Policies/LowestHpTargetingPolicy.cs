using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class LowestHpTargetingPolicy : ITargetingPolicy
{
    public PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        return enemies
            .OrderBy(e => e.Unit.CurrentHp + e.Unit.Shield)
            .ThenBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();
    }
}
