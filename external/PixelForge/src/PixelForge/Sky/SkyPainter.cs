using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Shading;

namespace PixelForge.Sky;

/// <summary>
/// Paints an opaque sky the way a pixel artist would: a few flat gradient bands broken by blue-noise dither,
/// a domain-warped nebula quantised to four tones and swept along a diagonal so it reads as composed rather
/// than random, a stepped halo behind the celestial body, then the starfield on top.
/// </summary>
public static class SkyPainter
{
    private const float NebulaScale = 2.4f;
    private const float NebulaFloor = 0.5f;

    public static PixelCanvas Paint(int width, int height, SkyTheme theme, SkyGlow glow, uint seed)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(glow);
        var canvas = new PixelCanvas(width, height);
        float slope = (ValueNoise.Hash(1, 2, seed) - 0.5f) * 0.6f;
        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                canvas[x, y] = PixelAt(x, y, canvas, theme, glow, seed, slope);
            }
        });
        StarField.Scatter(canvas, theme, seed);
        return canvas;
    }

    private static Rgba32 PixelAt(int x, int y, PixelCanvas canvas, SkyTheme theme, SkyGlow glow, uint seed, float slope)
    {
        float dither = BlueNoiseDither.Threshold(x, y);
        float halo = Halo(x, y, glow, dither);
        if (halo > 0f)
        {
            return theme.Halo[(int)halo].ToRgba32();
        }

        float nebula = Nebula(x, y, canvas, seed, slope);
        int gas = (int)MathF.Floor(((nebula - NebulaFloor) * 9f) + dither);
        if (gas > 0)
        {
            return theme.Nebula[Math.Min(gas, 4)].ToRgba32();
        }

        float t = y / (float)canvas.Height;
        int band = Math.Clamp((int)MathF.Floor((MathF.Pow(t, 1.5f) * 3.4f) + dither), 0, 4);
        return Darken(theme.Gradient, band, gas < -2).ToRgba32();
    }

    /// <summary>The halo's ramp index (1..4), or 0 outside it.</summary>
    private static float Halo(int x, int y, SkyGlow glow, float dither)
    {
        if (glow.Radius <= 0f)
        {
            return 0f;
        }

        float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), glow.Center) / glow.Radius;
        if (distance >= 1f)
        {
            return 0f;
        }

        float strength = MathF.Pow(1f - distance, 1.6f);
        return MathF.Min(MathF.Floor((strength * 4.5f) + dither), 4f);
    }

    /// <summary>Warped gas, strongest along a tilted band across the upper sky and absent near the horizon.</summary>
    private static float Nebula(int x, int y, PixelCanvas canvas, uint seed, float slope)
    {
        float u = x / (float)canvas.Height;
        float v = y / (float)canvas.Height;
        float gas = ValueNoise.Warped(new Vector2(u, v) * NebulaScale, seed);
        float bandCentre = 0.32f + (slope * (u - 0.9f));
        float band = MathF.Exp(-MathF.Pow((v - bandCentre) / 0.24f, 2f));
        return gas * (0.55f + (0.75f * band));
    }

    /// <summary>Dust lanes: where the gas thins right out, the sky drops one band darker.</summary>
    private static Rgb Darken(PaletteRamp gradient, int band, bool dust) => gradient[dust ? Math.Max(band - 1, 0) : band];
}
