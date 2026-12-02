using PixelForge.Palette;
using PixelForge.Shading;

/// <summary>
/// Surface styles of two close tones, a lit one and a shaded one, for creatures read at board size. With no highlight step
/// and no deep shadow step a thin bone, thread or plate edge stays one solid line instead of breaking into specks, and a
/// bone never outshines the glow it frames.
/// </summary>
public static class TwoTone
{
    /// <summary>Bone in two steps, #c4b6a0 lit over #776b57: pale enough to read as bone, never brighter than the glow beside it.</summary>
    public static SurfaceStyle Bone => Of("#a6977f", 0.15f, 0.1f, 1.15f);

    /// <summary>A matte surface whose shaded tone sits <paramref name="drop"/> below <paramref name="hex"/> in lightness and its lit tone <paramref name="lift"/> above.</summary>
    public static SurfaceStyle Of(string hex, float drop, float lift, float chroma = 1f) =>
        new(PaletteRamp.Create(Rgb.FromHex(hex), new RampStyle(Steps: 2, ShadowDrop: drop, HighlightLift: lift, HueShiftDegrees: 0f, ChromaScale: chroma)), 0f, 1f, false);
}
