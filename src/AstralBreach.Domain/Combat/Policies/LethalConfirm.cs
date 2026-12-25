using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Checks whether an attacker's basic Kinetic hit can finish an in-range target after Armor and Overload.</summary>
internal static class LethalConfirm
{
    public static bool CanKillWithBasicAttack(PositionedUnit actor, PositionedUnit target)
    {
        int attack = actor.Unit.EffectiveAttack;
        if (attack <= 0 || !actor.CanReach(target))
        {
            return false;
        }

        return target.Unit.PreviewDamage(attack, DamageType.Kinetic) >= LethalDamage.For(target.Unit);
    }
}
