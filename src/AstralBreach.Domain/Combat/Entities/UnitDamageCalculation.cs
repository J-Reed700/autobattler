using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>Computes mitigated final damage from Armor and Overload before Shield and HP absorption.</summary>
internal static class UnitDamageCalculation
{
    public static int FinalDamage(int rawAmount, DamageType damageType, int armor, bool hasOverload)
    {
        double amount = rawAmount;

        // Armor mitigates Kinetic damage.
        if (damageType == DamageType.Kinetic && armor > 0)
        {
            amount = Math.Max(1.0, amount - armor);
        }

        // Overload amplifies all non-true damage taken.
        if (damageType != DamageType.True && hasOverload)
        {
            amount *= Unit.OverloadDamageMultiplier;
        }

        return Math.Max(1, (int)Math.Round(amount));
    }
}
