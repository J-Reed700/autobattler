using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class CommanderHunterTargetingPolicy : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        IReadOnlyList<PositionedUnit> enemies = context.Enemies;
        if (enemies.Count == 0)
        {
            return null;
        }

        PositionedUnit actor = context.Actor;
        PositionedUnit best = default;
        (int CommanderRank, int Distance, UnitId Id) bestKey = default;
        for (int i = 0; i < enemies.Count; i++)
        {
            PositionedUnit enemy = enemies[i];
            var key = (enemy.Unit.IsCommander ? 0 : 1, actor.DistanceTo(enemy), enemy.Unit.Id);
            if (i == 0 || key.CompareTo(bestKey) < 0)
            {
                best = enemy;
                bestKey = key;
            }
        }

        TargetReason reason = best.Unit.IsCommander ? TargetReason.CommanderHunt : TargetReason.Role;
        return new TargetSelection(best, reason);
    }
}
