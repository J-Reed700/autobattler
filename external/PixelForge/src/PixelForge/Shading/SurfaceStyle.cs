using PixelForge.Palette;

namespace PixelForge.Shading;

/// <summary>
/// How one material responds to light. <paramref name="Specular"/> in [0, 1] is how readily it throws a
/// single-pixel glint (metal ≈ 1, cloth 0); emissive surfaces ignore the key light and glow onto the background.
/// </summary>
public sealed record SurfaceStyle(PaletteRamp Ramp, float Specular, float Glossiness, bool Emissive)
{
    public static SurfaceStyle Matte(Rgb color) => new(PaletteRamp.Create(color, RampStyle.Material), 0f, 8f, false);

    public static SurfaceStyle Satin(Rgb color) => new(PaletteRamp.Create(color, RampStyle.Material), 0.45f, 18f, false);

    public static SurfaceStyle Metal(Rgb color) => new(PaletteRamp.Create(color, RampStyle.Metal), 1f, 40f, false);

    public static SurfaceStyle Glow(Rgb color) => new(PaletteRamp.Create(color, RampStyle.Emissive), 0f, 1f, true);
}
