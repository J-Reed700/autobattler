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
        PositionedUnit? taunter = enemies
            .Where(e => IsBulwark(e) && actor.DistanceTo(e) <= ThreatTuning.BulwarkTauntRadius)
            .OrderBy(e => actor.DistanceTo(e))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();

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

        PositionedUnit? bodyguard = allEnemies
            .Where(e => IsBulwark(e) &&
                        e.Unit.Id != chosen.Target.Unit.Id &&
                        chosen.Target.DistanceTo(e) <= ThreatTuning.BulwarkGuardRadius &&
                        actor.CanReach(e))
            .OrderBy(e => actor.DistanceTo(e))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();

        return bodyguard.HasValue ? new TargetSelection(bodyguard.Value, TargetReason.Guarded) : chosen;
    }

    private static bool IsBulwark(PositionedUnit unit) =>
        unit.Unit.MovementArchetype == MovementArchetype.Bulwark;
}
