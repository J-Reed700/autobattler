using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>The damage a hit landed: how much, how the target's shield and HP took it, and what dealt it.</summary>
/// <param name="FinalAmount">The damage that landed, after the target's armor and any Overload.</param>
/// <param name="ShieldAbsorbed">The part of it the target's shield took.</param>
/// <param name="HpDamage">The part of it the target's HP took, no more than the HP it had.</param>
/// <param name="DamageType">The kind of damage.</param>
/// <param name="Origin">What dealt it.</param>
/// <param name="IsCritical">Whether the hit was a critical one.</param>
/// <param name="BrokeShield">Whether the hit took the last of the target's shield.</param>
public readonly record struct LandedDamage(
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    DamageType DamageType,
    DamageOrigin Origin,
    bool IsCritical,
    bool BrokeShield)
{
    /// <summary>Whether the hit counts as an ability's, as its origin decides.</summary>
    public bool IsAbilityDamage => Origin.IsAbility();
}
