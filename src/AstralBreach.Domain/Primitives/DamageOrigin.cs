namespace AstralBreach.Domain.Primitives;

/// <summary>What dealt a hit: the one fact that decides whether it can crit, whether it counts as an ability's, and how a view shows it.</summary>
public enum DamageOrigin
{
    /// <summary>A unit's basic attack, the only hit that can be critical.</summary>
    Attack = 0,

    /// <summary>An ability or order: its steps and its splash.</summary>
    Ability = 1,

    /// <summary>A target's thorns striking back at the unit that hit it.</summary>
    Reflected = 2,

    /// <summary>True damage that kills: an execute threshold's finishing hit, or a sacrifice.</summary>
    Lethal = 3,

    /// <summary>A unit knocked into a wall or another unit.</summary>
    Collision = 4,

    /// <summary>A Blight synergy's once-a-second burn of a blighted unit.</summary>
    BlightBurn = 5,

    /// <summary>A blighted unit's death bursting into the units beside it.</summary>
    BlightDetonation = 6,

    /// <summary>A Plasma Burn status ticking.</summary>
    PlasmaBurn = 7,

    /// <summary>A Rift Bleed status taking its toll when its bearer moves or attacks.</summary>
    RiftBleed = 8,

    /// <summary>An Overload status arcing from the target of an ability hit to the units beside it.</summary>
    OverloadArc = 9,

    /// <summary>A commander's health cost paid to cast an order or card.</summary>
    HealthCost = 10,
}
