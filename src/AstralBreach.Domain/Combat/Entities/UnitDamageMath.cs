using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// Single-owner math for resolving raw damage against Armor, Overload, Shield, and HP, returning both the combat
/// <see cref="DamageResult"/> and its exact <see cref="DamageBreakdown"/> for causal telemetry.
/// </summary>
internal static class UnitDamageMath
{
    /// <summary>Resolves <paramref name="rawAmount"/> of <paramref name="damageType"/> against a living unit's defenses.</summary>
    public static (DamageResult Result, DamageBreakdown Breakdown, int NextShield, int NextHp) Resolve(
        int rawAmount,
        DamageType damageType,
        int armor,
        bool hasOverload,
        int currentShield,
        int currentHp)
    {
        double afterArmor = damageType == DamageType.Kinetic && armor > 0
            ? Math.Max(1.0, rawAmount - armor)
            : rawAmount;
        int armorMitigated = rawAmount - (int)Math.Round(afterArmor);

        bool appliesOverload = damageType != DamageType.True && hasOverload;
        double afterOverload = appliesOverload
            ? afterArmor * Unit.OverloadDamageMultiplier
            : afterArmor;

        int finalDamage = Math.Max(1, (int)Math.Round(afterOverload));
        int overloadBonus = appliesOverload
            ? finalDamage - (int)Math.Round(afterArmor)
            : 0;

        int shieldAbsorbed = Math.Min(currentShield, finalDamage);
        int nextShield = currentShield - shieldAbsorbed;
        int remaining = finalDamage - shieldAbsorbed;
        int hpDamage = Math.Min(currentHp, remaining);
        int nextHp = currentHp - hpDamage;
        int overkill = remaining - hpDamage;

        bool brokeShield = shieldAbsorbed > 0 && nextShield == 0;
        bool killed = nextHp <= 0;
        var result = new DamageResult(rawAmount, finalDamage, shieldAbsorbed, hpDamage, false, brokeShield, killed);
        var breakdown = new DamageBreakdown(armorMitigated, overloadBonus, overkill);
        return (result, breakdown, nextShield, nextHp);
    }
}
