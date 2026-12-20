using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class HighestManaTargetingPolicy : ITargetingPolicy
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
        (int CastRank, double NegMana, int Distance, UnitId Id) bestKey = default;
        for (int i = 0; i < enemies.Count; i++)
        {
            PositionedUnit enemy = enemies[i];
            var key = (
                enemy.Unit.CanCastAbility ? 0 : 1,
                -enemy.Unit.Mana,
                actor.DistanceTo(enemy),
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
