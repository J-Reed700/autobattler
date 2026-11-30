using System.Collections.Immutable;
using System.Numerics;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Immutable 2D outlines that weapons are extruded from, each authored along +Y.</summary>
public static class WeaponProfiles
{
    /// <summary>Sleek rifle profile along +Y: sloped stock, trigger housing, raised rail and muzzle brake.</summary>
    public static ImmutableArray<Vector2> SciFiRifle { get; } =
    [
        new(-0.06f, -0.26f),
        new(0.04f, -0.24f),
        new(0.05f, -0.06f),
        new(-0.09f, -0.04f),
        new(-0.07f, 0.04f),
        new(0.06f, 0.08f),
        new(0.08f, 0.36f),
        new(0.04f, 0.40f),
        new(0.03f, 0.62f),
        new(-0.03f, 0.62f),
        new(-0.04f, 0.16f),
    ];

    /// <summary>Heavy tapered greatblade profile along +Y with notched ricasso and beveled point.</summary>
    public static ImmutableArray<Vector2> Greatblade { get; } =
    [
        new(-0.045f, 0.08f),
        new(0.045f, 0.08f),
        new(0.075f, 0.20f),
        new(0.068f, 0.86f),
        new(0.00f, 1.06f),
        new(-0.068f, 0.86f),
        new(-0.075f, 0.20f),
    ];

    /// <summary>Faceted heavy anvil hammer head with flared striking face and rear armor-piercing pick.</summary>
    public static ImmutableArray<Vector2> WarhammerHead { get; } =
    [
        new(-0.24f, -0.08f),
        new(0.18f, -0.10f),
        new(0.22f, -0.13f),
        new(0.22f, 0.13f),
        new(0.18f, 0.10f),
        new(-0.26f, 0.06f),
        new(-0.14f, 0.00f),
    ];

    /// <summary>Crescent swept scythe blade curving outward along +X from tip mount.</summary>
    public static ImmutableArray<Vector2> CurvedScythe { get; } =
    [
        new(-0.02f, 0.04f),
        new(0.16f, 0.07f),
        new(0.36f, 0.00f),
        new(0.49f, -0.16f),
        new(0.34f, -0.08f),
        new(0.15f, -0.02f),
        new(-0.02f, -0.03f),
    ];
}
