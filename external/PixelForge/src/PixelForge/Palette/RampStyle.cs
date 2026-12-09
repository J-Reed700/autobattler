namespace PixelForge.Palette;

/// <summary>
/// How a <see cref="PaletteRamp"/> spreads around its base colour. Shadows rotate toward violet-blue and
/// highlights toward warm yellow by up to <paramref name="HueShiftDegrees"/>, the pixel-artist's hue shift.
/// </summary>
public sealed record RampStyle(int Steps, float ShadowDrop, float HighlightLift, float HueShiftDegrees, float ChromaScale)
{
    public static RampStyle Material { get; } = new(Steps: 6, ShadowDrop: 0.34f, HighlightLift: 0.26f, HueShiftDegrees: 26f, ChromaScale: 1.0f);

    public static RampStyle Metal { get; } = new(Steps: 6, ShadowDrop: 0.38f, HighlightLift: 0.34f, HueShiftDegrees: 18f, ChromaScale: 0.85f);

    public static RampStyle Emissive { get; } = new(Steps: 6, ShadowDrop: 0.22f, HighlightLift: 0.40f, HueShiftDegrees: 14f, ChromaScale: 1.25f);

    /// <summary>Pinned to the darkest lightness with only a faint lift, so a lit surface still reads as a hole in the sky.</summary>
    public static RampStyle Abyss { get; } = new(Steps: 6, ShadowDrop: 0f, HighlightLift: 0.05f, HueShiftDegrees: 10f, ChromaScale: 0.6f);

    public static RampStyle Backdrop { get; } = new(Steps: 6, ShadowDrop: 0.10f, HighlightLift: 0.22f, HueShiftDegrees: 30f, ChromaScale: 1.1f);
}
