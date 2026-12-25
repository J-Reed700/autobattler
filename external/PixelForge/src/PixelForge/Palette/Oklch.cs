namespace PixelForge.Palette;

/// <summary>
/// A colour in OKLCH (Björn Ottosson's perceptual OKLab, in polar form). Ramps are built here because equal
/// steps in L look like equal steps in brightness and hue can be rotated without the lightness drifting.
/// </summary>
public readonly record struct Oklch(float L, float C, float H)
{
    public static Oklch FromRgb(Rgb color)
    {
        float r = ToLinear(color.R);
        float g = ToLinear(color.G);
        float b = ToLinear(color.B);
        float l = MathF.Cbrt((0.4122214708f * r) + (0.5363325363f * g) + (0.0514459929f * b));
        float m = MathF.Cbrt((0.2119034982f * r) + (0.6806995451f * g) + (0.1073969566f * b));
        float s = MathF.Cbrt((0.0883024619f * r) + (0.2817188376f * g) + (0.6299787005f * b));
        float labL = (0.2104542553f * l) + (0.7936177850f * m) - (0.0040720468f * s);
        float labA = (1.9779984951f * l) - (2.4285922050f * m) + (0.4505937099f * s);
        float labB = (0.0259040371f * l) + (0.7827717662f * m) - (0.8086757660f * s);
        float hue = MathF.Atan2(labB, labA) * (180f / MathF.PI);
        return new Oklch(labL, MathF.Sqrt((labA * labA) + (labB * labB)), hue < 0f ? hue + 360f : hue);
    }

    /// <summary>Signed shortest angular delta in [-180, 180] from <paramref name="fromHue"/> to <paramref name="toHue"/>.</summary>
    public static float ShortestHueDelta(float fromHue, float toHue) =>
        ((toHue - fromHue + 540f) % 360f) - 180f;

    /// <summary>Converts to sRGB, reducing chroma until the colour fits the gamut so hues never clip into a different colour.</summary>
    public Rgb ToRgb()
    {
        float chroma = C;
        for (int attempt = 0; attempt < 24; attempt++)
        {
            (float r, float g, float b) = ToLinearRgb(chroma);
            if (InGamut(r) && InGamut(g) && InGamut(b))
            {
                return new Rgb(FromLinear(r), FromLinear(g), FromLinear(b));
            }

            chroma *= 0.88f;
        }

        (float lr, float lg, float lb) = ToLinearRgb(0f);
        return new Rgb(FromLinear(lr), FromLinear(lg), FromLinear(lb));
    }

    private (float R, float G, float B) ToLinearRgb(float chroma)
    {
        float radians = H * (MathF.PI / 180f);
        float a = chroma * MathF.Cos(radians);
        float b = chroma * MathF.Sin(radians);
        float l = L + (0.3963377774f * a) + (0.2158037573f * b);
        float m = L - (0.1055613458f * a) - (0.0638541728f * b);
        float s = L - (0.0894841775f * a) - (1.2914855480f * b);
        l = l * l * l;
        m = m * m * m;
        s = s * s * s;
        return (
            (4.0767416621f * l) - (3.3077115913f * m) + (0.2309699292f * s),
            (-1.2684380046f * l) + (2.6097574011f * m) - (0.3413193965f * s),
            (-0.0041960863f * l) - (0.7034186147f * m) + (1.7076147010f * s));
    }

    private static bool InGamut(float channel) => channel is >= -0.0005f and <= 1.0005f;

    private static float ToLinear(float c) => c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f);

    private static float FromLinear(float c)
    {
        float clamped = Math.Clamp(c, 0f, 1f);
        return clamped <= 0.0031308f ? clamped * 12.92f : (1.055f * MathF.Pow(clamped, 1f / 2.4f)) - 0.055f;
    }
}
