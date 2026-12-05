using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class FurthestTargetingPolicy : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        PositionedUnit actor = context.Actor;
        PositionedUnit? chosen = context.Enemies
            .OrderByDescending(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();

        return chosen.HasValue ? new TargetSelection(chosen.Value, TargetReason.Role) : null;
    }
}
