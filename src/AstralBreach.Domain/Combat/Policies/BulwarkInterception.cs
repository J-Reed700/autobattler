using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Enforces Bulwark frontline protection: nearby Taunt overrides targeting within
/// <see cref="ThreatTuning.BulwarkTauntRadius"/>, and an adjacent Bodyguard intercepts hits aimed at a guarded ally.
/// </summary>
internal static class BulwarkInterception
{
    public static TargetSelection? FindDirectTaunt(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        PositionedUnit? taunter = null;
        int bestDist = int.MaxValue;
        for (int i = 0; i < enemies.Count; i++)
        {
            PositionedUnit enemy = enemies[i];
            if (!IsBulwark(enemy))
            {
                continue;
            }

            int dist = actor.DistanceTo(enemy);
            if (dist <= ThreatTuning.BulwarkTauntRadius &&
                (!taunter.HasValue || dist < bestDist || (dist == bestDist && enemy.Unit.Id < taunter.Value.Unit.Id)))
            {
                taunter = enemy;
                bestDist = dist;
            }
        }

        return taunter.HasValue ? new TargetSelection(taunter.Value, TargetReason.Taunted) : null;
    }

    public static TargetSelection GuardIfProtected(
        PositionedUnit actor,
        TargetSelection chosen,
        IReadOnlyList<PositionedUnit> allEnemies)
    {
        if (IsBulwark(chosen.Target))
        {
            return chosen;
        }

        PositionedUnit? bodyguard = null;
        int bestDist = int.MaxValue;
        int actorRange = actor.Unit.Stats.Range;
        for (int i = 0; i < allEnemies.Count; i++)
        {
            PositionedUnit enemy = allEnemies[i];
            if (!IsBulwark(enemy) ||
                enemy.Unit.Id == chosen.Target.Unit.Id ||
                chosen.Target.DistanceTo(enemy) > ThreatTuning.BulwarkGuardRadius)
            {
                continue;
            }

            int dist = actor.DistanceTo(enemy);
            if (dist <= actorRange &&
                (!bodyguard.HasValue || dist < bestDist || (dist == bestDist && enemy.Unit.Id < bodyguard.Value.Unit.Id)))
            {
                bodyguard = enemy;
                bestDist = dist;
            }
        }

        return bodyguard.HasValue ? new TargetSelection(bodyguard.Value, TargetReason.Guarded) : chosen;
    }

    private static bool IsBulwark(PositionedUnit unit) =>
        unit.Unit.MovementArchetype == MovementArchetype.Bulwark;
}
