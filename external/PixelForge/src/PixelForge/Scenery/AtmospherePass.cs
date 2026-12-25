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

    public static void Apply(PixelCanvas layer, HazeSettings haze)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ValidateHaze(haze);
        ApplyInternal(layer, tones: null, palette: null, haze);
    }

    /// <summary>Haze pass that keeps emissive accents (lava, beacons, windows) glowing through distant mist.</summary>
    public static void Apply(PixelCanvas layer, ToneMap tones, ScenePalette palette, HazeSettings haze)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentNullException.ThrowIfNull(tones);
        ArgumentNullException.ThrowIfNull(palette);
        ValidateHaze(haze);
        if (tones.Width != layer.Width || tones.Height != layer.Height)
        {
            throw new ArgumentException($"ToneMap size ({tones.Width}x{tones.Height}) must match layer size ({layer.Width}x{layer.Height}).", nameof(tones));
        }

        ApplyInternal(layer, tones, palette, haze);
    }

    private static void ValidateHaze(HazeSettings haze)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(haze.HorizonRow);
        if (!float.IsFinite(haze.TopAmount) || haze.TopAmount is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(haze), haze.TopAmount, "TopAmount must be in [0, 1].");
        }

        if (!float.IsFinite(haze.HorizonAmount) || haze.HorizonAmount is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(haze), haze.HorizonAmount, "HorizonAmount must be in [0, 1].");
        }

        if (!float.IsFinite(haze.EmissiveScale) || haze.EmissiveScale is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(haze), haze.EmissiveScale, "EmissiveScale must be in [0, 1].");
        }
    }

    private static void ApplyInternal(PixelCanvas layer, ToneMap? tones, ScenePalette? palette, HazeSettings haze)
    {
        for (int y = 0; y < layer.Height; y++)
        {
            float depth = Math.Clamp(y / (float)haze.HorizonRow, 0f, 1f);
            float baseAmount = float.Lerp(haze.TopAmount, haze.HorizonAmount, depth * depth);
            for (int x = 0; x < layer.Width; x++)
            {
                Rgba32 pixel = layer[x, y];
                if (pixel.A == 0)
                {
                    continue;
                }

                float amount = IsEmissive(tones, palette, x, y) ? baseAmount * haze.EmissiveScale : baseAmount;
                float stepped = MathF.Floor((amount * Steps) + BlueNoiseDither.Threshold(x, y)) / Steps;
                var rgb = new Rgb(pixel.R / 255f, pixel.G / 255f, pixel.B / 255f);
                layer[x, y] = rgb.Lerp(haze.Color, Math.Clamp(stepped, 0f, 1f)).ToRgba32(pixel.A);
            }
        }
    }

    private static bool IsEmissive(ToneMap? tones, ScenePalette? palette, int x, int y)
    {
        if (tones is null || palette is null)
        {
            return false;
        }

        ToneTexel texel = tones[x, y];
        return texel.Kind != ToneKind.Empty && palette[texel.Material].Emissive;
    }
}
