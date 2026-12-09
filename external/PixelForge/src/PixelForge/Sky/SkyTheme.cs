using PixelForge.Palette;

namespace PixelForge.Sky;

/// <summary>
/// The ramps a sky is painted from: the gradient itself, the nebula gas, the halo around the celestial body,
/// and the colour of the brightest stars. Everything derives from the scene's backdrop and energy colours, so sky and scene agree.
/// </summary>
public sealed record SkyTheme(PaletteRamp Gradient, PaletteRamp Nebula, PaletteRamp Halo, Rgb Star)
{
    private static readonly Rgb White = new(1f, 1f, 1f);

    public static SkyTheme Create(Rgb backdrop, Rgb energy) => new(
        PaletteRamp.Create(backdrop, RampStyle.Backdrop),
        PaletteRamp.Create(backdrop.Lerp(energy, 0.28f), RampStyle.Backdrop),
        PaletteRamp.Create(backdrop.Lerp(energy, 0.5f), RampStyle.Backdrop),
        energy.Lerp(White, 0.7f));

    /// <summary>The colour distant scenery fades toward: the sky just above the horizon.</summary>
    public Rgb Haze => Gradient[3];
}
