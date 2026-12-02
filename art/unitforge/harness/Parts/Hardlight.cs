using PixelForge.Palette;
using PixelForge.Shading;

/// <summary>
/// The Aegis hardlight surface: a pale cyan ramp lit from within, flat enough that a broad shape (a buckler, a hover plate,
/// a maul head or a blade of light) reads as one glowing pane rather than a lit solid.
/// </summary>
public static class Hardlight
{
    /// <summary>The emissive style to give the slot a design draws its hardlight in.</summary>
    public static SurfaceStyle Style =>
        new(PaletteRamp.Create(Rgb.FromHex("#6fdcec"), new RampStyle(Steps: 4, ShadowDrop: 0.25f, HighlightLift: 0.02f, HueShiftDegrees: 4f, ChromaScale: 1f)), 0f, 1f, true);
}
