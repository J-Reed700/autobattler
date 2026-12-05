using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class CommanderHunterTargetingPolicy : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        PositionedUnit actor = context.Actor;
        PositionedUnit? chosen = context.Enemies
            .OrderByDescending(e => e.Unit.IsCommander ? 1 : 0)
            .ThenBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();

        if (!chosen.HasValue)
        {
            return null;
        }

        TargetReason reason = chosen.Value.Unit.IsCommander ? TargetReason.CommanderHunt : TargetReason.Role;
        return new TargetSelection(chosen.Value, reason);
    }
}
