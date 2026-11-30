using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class LowestHpTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.LowestHp;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderBy(e => e.Unit.CurrentHp + e.Unit.Shield)
            .ThenBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}
