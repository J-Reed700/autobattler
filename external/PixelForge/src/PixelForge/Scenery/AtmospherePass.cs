using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Shading;

namespace PixelForge.Scenery;

/// <summary>
/// Aerial perspective for the far layer: every opaque pixel is pulled toward the sky's haze colour, harder near
/// the horizon where mist pools. The pull is quantised into a few dithered steps so the hazed skyline keeps a
/// small, deliberate palette instead of a smooth fade.
/// </summary>
public static class AtmospherePass
{
    private const int Steps = 4;

    public static void Apply(PixelCanvas layer, Rgb haze, float topAmount, float horizonAmount, int horizonRow)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(horizonRow);
        ApplyInternal(layer, tones: null, palette: null, haze, topAmount, horizonAmount, horizonRow, emissiveHazeScale: 1f);
    }

    /// <summary>Haze pass that keeps emissive accents (lava, beacons, windows) glowing through distant mist.</summary>
    public static void Apply(
        PixelCanvas layer,
        ToneMap tones,
        ScenePalette palette,
        Rgb haze,
        float topAmount,
        float horizonAmount,
        int horizonRow,
        float emissiveHazeScale = 0.22f)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentNullException.ThrowIfNull(tones);
        ArgumentNullException.ThrowIfNull(palette);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(horizonRow);
        ApplyInternal(layer, tones, palette, haze, topAmount, horizonAmount, horizonRow, emissiveHazeScale);
    }

    private static void ApplyInternal(
        PixelCanvas layer,
        ToneMap? tones,
        ScenePalette? palette,
        Rgb haze,
        float topAmount,
        float horizonAmount,
        int horizonRow,
        float emissiveHazeScale)
    {
        for (int y = 0; y < layer.Height; y++)
        {
            float depth = Math.Clamp(y / (float)horizonRow, 0f, 1f);
            float baseAmount = float.Lerp(topAmount, horizonAmount, depth * depth);
            for (int x = 0; x < layer.Width; x++)
            {
                Rgba32 pixel = layer[x, y];
                if (pixel.A == 0)
                {
                    continue;
                }

                float amount = IsEmissive(tones, palette, x, y) ? baseAmount * emissiveHazeScale : baseAmount;
                float stepped = MathF.Floor((amount * Steps) + BlueNoiseDither.Threshold(x, y)) / Steps;
                var rgb = new Rgb(pixel.R / 255f, pixel.G / 255f, pixel.B / 255f);
                layer[x, y] = rgb.Lerp(haze, Math.Clamp(stepped, 0f, 1f)).ToRgba32();
            }
        }
    }

    private static bool IsEmissive(ToneMap? tones, ScenePalette? palette, int x, int y)
    {
        if (tones is null || palette is null || x >= tones.Width || y >= tones.Height)
        {
            return false;
        }

        ToneTexel texel = tones[x, y];
        return texel.Kind != ToneKind.Empty && palette[texel.Material].Emissive;
    }
}
