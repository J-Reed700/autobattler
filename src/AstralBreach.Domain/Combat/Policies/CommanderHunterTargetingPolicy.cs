using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class CommanderHunterTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.CommanderHunter;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderByDescending(e => e.Unit.IsCommander ? 1 : 0)
            .ThenBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}
