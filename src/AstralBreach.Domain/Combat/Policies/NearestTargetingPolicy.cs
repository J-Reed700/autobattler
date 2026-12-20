using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class NearestTargetingPolicy : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        IReadOnlyList<PositionedUnit> enemies = context.Enemies;
        if (enemies.Count == 0)
        {
            return null;
        }

        PositionedUnit actor = context.Actor;
        UnitId? lockedId = context.Threat.LockedTargetOf(actor.Unit.Id);

        PositionedUnit best = default;
        (int LethalRank, int Distance, int LockedRank, UnitId Id) bestKey = default;
        for (int i = 0; i < enemies.Count; i++)
        {
            PositionedUnit enemy = enemies[i];
            var key = (
                LethalConfirm.CanKillWithBasicAttack(actor, enemy) ? 0 : 1,
                actor.DistanceTo(enemy),
                lockedId.HasValue && enemy.Unit.Id == lockedId.Value ? 0 : 1,
                enemy.Unit.Id);
            if (i == 0 || key.CompareTo(bestKey) < 0)
            {
                best = enemy;
                bestKey = key;
            }
        }

        return new TargetSelection(best, TargetReason.Role);
    }
}
