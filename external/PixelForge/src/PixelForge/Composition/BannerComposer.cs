using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Shading;

namespace PixelForge.Composition;

/// <summary>
/// Paints the sky behind a banner diorama: a dithered gradient, an elliptical accent glow behind the subject
/// (never wider than about twice the banner's height, so wide strips keep their glow on the subject),
/// and a sparse, deterministic starfield in the upper half.
/// </summary>
public static class BannerComposer
{
    public static PixelCanvas Compose(PixelCanvas scene, Rgb backdrop, Rgb accent)
    {
        ArgumentNullException.ThrowIfNull(scene);
        PaletteRamp sky = PaletteRamp.Create(backdrop, RampStyle.Backdrop);
        PaletteRamp glow = PaletteRamp.Create(backdrop.Lerp(accent, 0.4f), RampStyle.Backdrop);
        var canvas = new PixelCanvas(scene.Width, scene.Height);
        var center = new Vector2(scene.Width * 0.5f, scene.Height * 0.45f);
        var radii = new Vector2(MathF.Min(scene.Width * 0.3f, scene.Height * 1.1f), scene.Height * 0.55f);
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                float glowDistance = ((new Vector2(x + 0.5f, y + 0.5f) - center) / radii).Length();
                canvas[x, y] = Sky(x, y, canvas.Height, sky, glow, glowDistance);
            }
        }

        canvas.Blit(scene, 0, 0);
        return canvas;
    }

    private static Rgba32 Sky(int x, int y, int height, PaletteRamp sky, PaletteRamp glow, float glowDistance)
    {
        float dither = OrderedDither.Threshold(x, y);
        if (glowDistance < 1f)
        {
            int index = Math.Clamp((int)(((1f - glowDistance) * 3f) + dither), 0, 3);
            return glow[index + 1].ToRgba32();
        }

        if (y < height / 2 && IsStar(x, y))
        {
            return sky[sky.Steps.Length - 2].ToRgba32();
        }

        float t = 1f - (y / (float)height);
        int band = Math.Clamp((int)((t * 2.6f) + dither), 0, 3);
        return sky[band].ToRgba32();
    }

    private static bool IsStar(int x, int y)
    {
        uint h = (uint)((x * 73856093) ^ (y * 19349663));
        h ^= h >> 13;
        h *= 0x5bd1e995u;
        h ^= h >> 15;
        return (h & 0x3Fu) == 0;
    }
}
