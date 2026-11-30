using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class CommanderHunterTargetingPolicy : ITargetingPolicy
{
    public PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        return enemies
            .OrderByDescending(e => e.Unit.IsCommander ? 1 : 0)
            .ThenBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();
    }
}
