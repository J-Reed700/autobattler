using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public interface ITargetingPolicy
{
    TargetingPriority Priority { get; }
    Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies);
}
