using PixelForge.Palette;
using PixelForge.Shading;

/// <summary>
/// Surface styles that keep every highlight below a unit's glowing eyes: brushed metal whose glints never reach white, and
/// glows capped at their own colour. A white glint or a white-cored glow near the face reads as another eye at board size,
/// so a unit whose eyes must stay the brightest thing on it takes these in place of its faction's styles.
/// </summary>
public static class MutedStyles
{
    /// <summary>Brushed metal whose glints and rim light climb only <paramref name="lift"/> above its lit tone, never to white.</summary>
    public static SurfaceStyle Dulled(string hex, float lift = 0.1f) =>
        new(PaletteRamp.Create(Rgb.FromHex(hex), RampStyle.Metal with { HighlightLift = lift }), 0.6f, 30f, false);

    /// <summary>A glow whose brightest step is <paramref name="hex"/> itself, on faces turned to the viewer, and a step darker elsewhere, with no white core.</summary>
    public static SurfaceStyle Capped(string hex) =>
        new(PaletteRamp.Create(Rgb.FromHex(hex), new RampStyle(Steps: 2, ShadowDrop: 0.15f, HighlightLift: 0f, HueShiftDegrees: 0f, ChromaScale: 1.25f)), 0f, 1f, true);
}
