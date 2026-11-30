using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public interface ITargetingPolicyResolver
{
    Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies);
}
