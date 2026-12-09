using System.Collections.Immutable;

namespace PixelForge.Palette;

/// <summary>An ordered run of colours from deepest shadow (index 0) to brightest highlight, built in OKLCH.</summary>
public sealed class PaletteRamp
{
    private const float ShadowHue = 278f;
    private const float HighlightHue = 82f;
    private const float MinLightness = 0.10f;
    private const float MaxLightness = 0.98f;

    private PaletteRamp(ImmutableArray<Rgb> steps) => Steps = steps;

    public ImmutableArray<Rgb> Steps { get; }

    public int Count => Steps.Length;

    public Rgb Darkest => Steps[0];

    public Rgb Brightest => Steps[^1];

    public Rgb this[int index] => Steps[Math.Clamp(index, 0, Steps.Length - 1)];

    public static PaletteRamp Create(Rgb baseColor, RampStyle style)
    {
        ArgumentNullException.ThrowIfNull(style);
        ArgumentOutOfRangeException.ThrowIfLessThan(style.Steps, 2);
        Oklch origin = Oklch.FromRgb(baseColor);
        var steps = ImmutableArray.CreateBuilder<Rgb>(style.Steps);
        for (int i = 0; i < style.Steps; i++)
        {
            float t = i / (float)(style.Steps - 1);
            steps.Add(Step(origin, style, t).ToRgb());
        }

        return new PaletteRamp(steps.MoveToImmutable());
    }

    /// <summary>
    /// A ramp parameterised by <paramref name="t"/> in [0, 1]; the base colour sits a little above the middle.
    /// Very bright or very dark bases are re-anchored so both ends keep room to climb and no two steps collapse.
    /// </summary>
    private static Oklch Step(Oklch origin, RampStyle style, float t)
    {
        const float pivot = 0.55f;
        float anchor = Math.Clamp(origin.L, MinLightness + (style.ShadowDrop * 0.5f), MaxLightness - (style.HighlightLift * 0.5f));
        float drop = MathF.Min(style.ShadowDrop, anchor - MinLightness);
        float lift = MathF.Min(style.HighlightLift, MaxLightness - anchor);
        float lightness = t < pivot
            ? anchor - (drop * Curve((pivot - t) / pivot))
            : anchor + (lift * Curve((t - pivot) / (1f - pivot)));
        float hue = t < pivot
            ? RotateToward(origin.H, ShadowHue, style.HueShiftDegrees * ((pivot - t) / pivot))
            : RotateToward(origin.H, HighlightHue, style.HueShiftDegrees * ((t - pivot) / (1f - pivot)));
        float chromaFalloff = 1f - (0.45f * MathF.Abs(t - pivot));
        float chroma = origin.C * style.ChromaScale * chromaFalloff;
        return new Oklch(lightness, chroma, hue);
    }

    private static float Curve(float x) => x * (0.6f + (0.4f * x));

    /// <summary>Rotates a hue toward a target along the shorter arc, by at most <paramref name="degrees"/>.</summary>
    private static float RotateToward(float hue, float target, float degrees)
    {
        float delta = ((target - hue + 540f) % 360f) - 180f;
        float step = Math.Clamp(delta, -degrees, degrees);
        return (hue + step + 360f) % 360f;
    }
}
