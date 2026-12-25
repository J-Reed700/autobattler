using PixelForge.Imaging;

namespace PixelForge.Sky;

/// <summary>
/// Three magnitudes of star: faint single pixels, bright single pixels, and a handful of four-point
/// diffraction crosses. Stars thin out toward the horizon where the haze would swallow them.
/// </summary>
public static class StarField
{
    private const float FaintChance = 0.012f;
    private const float BrightChance = 0.0022f;
    private const int CrossCount = 7;

    public static void Scatter(PixelCanvas canvas, SkyTheme theme, uint seed)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(theme);
        int horizon = (int)(canvas.Height * 0.72f);
        if (horizon <= 0)
        {
            return;
        }

        Rgba32 faint = theme.Gradient[5].ToRgba32();
        Rgba32 bright = theme.Star.ToRgba32();
        ScatterSpecks(canvas, horizon, seed, faint, bright);
        ScatterCrosses(canvas, horizon, seed, bright, theme.Gradient[4].ToRgba32());
    }

    private static void ScatterSpecks(PixelCanvas canvas, int horizon, uint seed, Rgba32 faint, Rgba32 bright)
    {
        for (int y = 0; y < horizon; y++)
        {
            float thinning = 1f - (y / (float)horizon);
            for (int x = 0; x < canvas.Width; x++)
            {
                float roll = ValueNoise.Hash(x, y, seed + 101u);
                if (roll < BrightChance * thinning)
                {
                    canvas[x, y] = bright;
                }
                else if (roll < FaintChance * thinning)
                {
                    canvas[x, y] = faint;
                }
            }
        }
    }

    private static void ScatterCrosses(PixelCanvas canvas, int horizon, uint seed, Rgba32 bright, Rgba32 arm)
    {
        if (canvas.Width < 7 || horizon < 6)
        {
            return;
        }

        for (int i = 0; i < CrossCount; i++)
        {
            int x = 3 + (int)(ValueNoise.Hash(i, 7, seed) * (canvas.Width - 6));
            int y = 3 + (int)(ValueNoise.Hash(i, 13, seed) * (horizon * 0.8f));
            Cross(canvas, x, y, bright, arm);
        }
    }

    private static void Cross(PixelCanvas canvas, int x, int y, Rgba32 core, Rgba32 arm)
    {
        Plot(canvas, x, y, core);
        Plot(canvas, x - 1, y, arm);
        Plot(canvas, x + 1, y, arm);
        Plot(canvas, x, y - 1, arm);
        Plot(canvas, x, y + 1, arm);
        Plot(canvas, x, y - 2, arm);
        Plot(canvas, x, y + 2, arm);
    }

    private static void Plot(PixelCanvas canvas, int x, int y, Rgba32 color)
    {
        if (canvas.Contains(x, y))
        {
            canvas[x, y] = color;
        }
    }
}
