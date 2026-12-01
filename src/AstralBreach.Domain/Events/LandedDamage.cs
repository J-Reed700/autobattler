using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>The damage a hit landed: how much, how the target's shield and HP took it, and what dealt it.</summary>
/// <param name="FinalAmount">The damage that landed, after the target's armor and any Overload.</param>
/// <param name="ShieldAbsorbed">The part of it the target's shield took.</param>
/// <param name="HpDamage">The part of it the target's HP took, no more than the HP it had.</param>
/// <param name="DamageType">The kind of damage.</param>
/// <param name="IsAbilityDamage">Whether an ability dealt it.</param>
public readonly record struct LandedDamage(
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    DamageType DamageType,
    bool IsAbilityDamage);
