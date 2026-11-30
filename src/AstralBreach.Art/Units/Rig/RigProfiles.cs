using System.Collections.Immutable;
using System.Numerics;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// Immutable 2D polygon and lathe silhouettes for heavy mechs, flyers, beasts, insectoids, and turrets.
/// </summary>
public static class RigProfiles
{
    /// <summary>Heroic V-tapered mech chest chassis: narrow 0.14 waist flaring 2.8x to angled shoulders.</summary>
    public static ImmutableArray<Vector2> TitanChassis { get; } =
    [
        new(-0.15f, -0.22f),
        new(0.15f, -0.22f),
        new(0.42f, 0.20f),
        new(0.32f, 0.34f),
        new(0.10f, 0.28f),
        new(-0.10f, 0.28f),
        new(-0.32f, 0.34f),
        new(-0.42f, 0.20f),
    ];

    /// <summary>Swept armored pauldron wing fin mounted outboard of mech shoulders.</summary>
    public static ImmutableArray<Vector2> TitanWingFin { get; } =
    [
        new(-0.08f, -0.14f),
        new(0.14f, -0.06f),
        new(0.34f, 0.24f),
        new(0.12f, 0.28f),
        new(-0.10f, 0.08f),
    ];

    /// <summary>Razor-swept stealth delta UAV wing planform in XY (rotated flat into XZ plane).</summary>
    public static ImmutableArray<Vector2> StealthDeltaWing { get; } =
    [
        new(0.00f, 0.62f),
        new(0.16f, 0.22f),
        new(0.76f, -0.26f),
        new(0.68f, -0.44f),
        new(0.24f, -0.24f),
        new(0.00f, -0.42f),
        new(-0.24f, -0.24f),
        new(-0.68f, -0.44f),
        new(-0.76f, -0.26f),
        new(-0.16f, 0.22f),
    ];

    /// <summary>Raked vertical stealth stabilizer fin side-profile (+X = forward, +Y = up).</summary>
    public static ImmutableArray<Vector2> StealthTailFin { get; } =
    [
        new(-0.18f, 0.00f),
        new(0.12f, 0.00f),
        new(-0.08f, 0.18f),
        new(-0.24f, 0.16f),
    ];

    /// <summary>Hollow fluted jellyfish / spore-sac bell revolved around +Y.</summary>
    public static ImmutableArray<Vector2> JellyfishBell { get; } =
    [
        new(0.45f, -0.04f),
        new(0.42f, 0.14f),
        new(0.26f, 0.30f),
        new(0.00f, 0.34f),
        new(0.00f, 0.24f),
        new(0.22f, 0.20f),
        new(0.34f, 0.08f),
        new(0.37f, -0.04f),
    ];

    /// <summary>Sloped armored rail-turret gun shield side-profile (+X = forward, +Y = up).</summary>
    public static ImmutableArray<Vector2> TurretShield { get; } =
    [
        new(-0.34f, -0.14f),
        new(0.28f, -0.14f),
        new(0.40f, 0.02f),
        new(0.16f, 0.22f),
        new(-0.24f, 0.22f),
        new(-0.38f, 0.04f),
    ];

    /// <summary>Wide swept mantis scythe blade with wicked inner hook (+X = forward reach, +Y = vertical arc).</summary>
    public static ImmutableArray<Vector2> MantisScytheBlade { get; } =
    [
        new(-0.04f, 0.06f),
        new(0.22f, 0.20f),
        new(0.46f, 0.04f),
        new(0.56f, -0.26f),
        new(0.38f, -0.06f),
        new(0.18f, 0.04f),
        new(-0.04f, -0.04f),
    ];

    /// <summary>Faceted dorsal wing-case carapace shell for insectoids.</summary>
    public static ImmutableArray<Vector2> MantisCarapace { get; } =
    [
        new(0.00f, 0.26f),
        new(0.18f, 0.14f),
        new(0.24f, -0.16f),
        new(0.06f, -0.32f),
        new(-0.06f, -0.32f),
        new(-0.24f, -0.16f),
        new(-0.18f, 0.14f),
    ];
}
