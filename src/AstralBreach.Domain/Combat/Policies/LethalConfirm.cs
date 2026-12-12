using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Checks whether an attacker's basic Kinetic hit can finish an in-range target after Armor.</summary>
internal static class LethalConfirm
{
    public static bool CanKillWithBasicAttack(PositionedUnit actor, PositionedUnit target)
    {
        int attack = actor.Unit.EffectiveAttack;
        if (attack <= 0 || !actor.CanReach(target))
        {
            return false;
        }

        int expectedKinetic = Math.Max(1, attack - target.Unit.Stats.Armor);
        return expectedKinetic >= LethalDamage.For(target.Unit);
    }
}
