namespace AstralBreach.Domain.Primitives;

/// <summary>What each <see cref="DamageOrigin"/> means for the rules a hit passes through.</summary>
public static class DamageOrigins
{
    /// <summary>
    /// Whether a hit of this origin counts as an ability's: it is not answered by thorns, it is raised by the Flux
    /// synergy, and it sets Overload arcing. Damage a status deals does not, which also keeps Overload from arcing
    /// off its own arc.
    /// </summary>
    public static bool IsAbility(this DamageOrigin origin) => origin switch
    {
        DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or DamageOrigin.Collision => true,
        DamageOrigin.Attack or DamageOrigin.BlightBurn or DamageOrigin.BlightDetonation or
            DamageOrigin.PlasmaBurn or DamageOrigin.RiftBleed or DamageOrigin.OverloadArc or
            DamageOrigin.HealthCost => false,
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Undefined damage origin."),
    };

    /// <summary>Whether a hit of this origin is Blight's: its burn each interval, or its burst when its bearer dies.</summary>
    public static bool IsBlight(this DamageOrigin origin) => origin switch
    {
        DamageOrigin.BlightBurn or DamageOrigin.BlightDetonation => true,
        DamageOrigin.Attack or DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or
            DamageOrigin.Collision or DamageOrigin.PlasmaBurn or DamageOrigin.RiftBleed or
            DamageOrigin.OverloadArc or DamageOrigin.HealthCost => false,
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Undefined damage origin."),
    };

    /// <summary>Whether a hit of this origin is dealt by a ticking or arcing status rather than a unit's attack, ability, or burst.</summary>
    public static bool IsStatusDamage(this DamageOrigin origin) => origin switch
    {
        DamageOrigin.BlightBurn or DamageOrigin.PlasmaBurn or DamageOrigin.RiftBleed or DamageOrigin.OverloadArc => true,
        DamageOrigin.Attack or DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or
            DamageOrigin.Collision or DamageOrigin.BlightDetonation or DamageOrigin.HealthCost => false,
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Undefined damage origin."),
    };

    /// <summary>Whether a hit of this origin may be critical.</summary>
    public static bool CanCrit(this DamageOrigin origin) => origin switch
    {
        DamageOrigin.Attack => true,
        DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or DamageOrigin.Collision or
            DamageOrigin.BlightBurn or DamageOrigin.BlightDetonation or DamageOrigin.PlasmaBurn or
            DamageOrigin.RiftBleed or DamageOrigin.OverloadArc or DamageOrigin.HealthCost => false,
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Undefined damage origin."),
    };
}
