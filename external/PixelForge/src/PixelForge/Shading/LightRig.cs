using System.Numerics;
using PixelForge.Palette;

namespace PixelForge.Shading;

/// <summary>
/// A key light (direction toward the light), a coloured rim light from behind for silhouette separation,
/// and how much of the sky's ambient fill reaches surfaces.
/// </summary>
public sealed record LightRig(Vector3 ToKey, Vector3 ToRim, Rgb RimColor, float AmbientFill)
{
    public static LightRig Portrait(Rgb rimColor) => new(
        ToKey: Vector3.Normalize(new Vector3(-0.55f, 0.85f, 0.75f)),
        ToRim: Vector3.Normalize(new Vector3(0.85f, 0.35f, -0.65f)),
        RimColor: rimColor,
        AmbientFill: 0.24f);

    /// <summary>High-contrast edge separation from the back-right with deeper shadows.</summary>
    public static LightRig DramaticRim(Rgb rimColor) => new(
        ToKey: Vector3.Normalize(new Vector3(-0.65f, 0.55f, 0.55f)),
        ToRim: Vector3.Normalize(new Vector3(0.90f, 0.40f, -0.75f)),
        RimColor: rimColor,
        AmbientFill: 0.14f);

    /// <summary>Warm upward furnace/arcane key light from below-front.</summary>
    public static LightRig ForgeUnderlight(Rgb rimColor) => new(
        ToKey: Vector3.Normalize(new Vector3(-0.35f, -0.45f, 0.85f)),
        ToRim: Vector3.Normalize(new Vector3(0.75f, 0.65f, -0.55f)),
        RimColor: rimColor,
        AmbientFill: 0.26f);

    /// <summary>Crisp zenith overhead key light for paladins and solar titans.</summary>
    public static LightRig ZenithHero(Rgb rimColor) => new(
        ToKey: Vector3.Normalize(new Vector3(-0.20f, 0.95f, 0.45f)),
        ToRim: Vector3.Normalize(new Vector3(0.85f, 0.25f, -0.65f)),
        RimColor: rimColor,
        AmbientFill: 0.22f);
}
