using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class NearestTargetingPolicy : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        PositionedUnit actor = context.Actor;
        UnitId? lockedId = context.Threat.LockedTargetOf(actor.Unit.Id);

        PositionedUnit? chosen = context.Enemies
            .OrderBy(e => LethalConfirm.CanKillWithBasicAttack(actor, e) ? 0 : 1)
            .ThenBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => lockedId.HasValue && e.Unit.Id == lockedId.Value ? 0 : 1)
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();

        return chosen.HasValue ? new TargetSelection(chosen.Value, TargetReason.Role) : null;
    }
}
