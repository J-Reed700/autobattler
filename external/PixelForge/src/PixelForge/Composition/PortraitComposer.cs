using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Shading;

namespace PixelForge.Composition;

/// <summary>
/// Paints the card-art backdrop behind a sprite: Bayer-dithered gradient, varied architectural/aura motif,
/// and an optional ground contact shadow under the sprite's feet so figures feel anchored in space.
/// </summary>
public static class PortraitComposer
{
    public static PixelCanvas Compose(PixelCanvas sprite, Rgb backdrop, Rgb accent) =>
        Compose(sprite, backdrop, accent, PortraitBackdropStyle.Halo, groundShadow: true);

    public static PixelCanvas Compose(
        PixelCanvas sprite,
        Rgb backdrop,
        Rgb accent,
        PortraitBackdropStyle style,
        bool groundShadow = true)
    {
        ArgumentNullException.ThrowIfNull(sprite);
        PaletteRamp ramp = PaletteRamp.Create(backdrop, RampStyle.Backdrop);
        PaletteRamp halo = PaletteRamp.Create(backdrop.Lerp(accent, 0.35f), RampStyle.Backdrop);
        var canvas = new PixelCanvas(sprite.Width, sprite.Height);
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                canvas[x, y] = Background(x, y, canvas.Width, canvas.Height, ramp, halo, style);
            }
        }

        if (groundShadow)
        {
            ApplyGroundShadow(canvas, sprite, ramp);
        }

        canvas.Blit(sprite, 0, 0);
        return canvas;
    }

    private static Rgba32 Background(
        int x,
        int y,
        int width,
        int height,
        PaletteRamp ramp,
        PaletteRamp halo,
        PortraitBackdropStyle style)
    {
        float dither = OrderedDither.Threshold(x, y);
        return style switch
        {
            PortraitBackdropStyle.Arch => PaintArch(x, y, width, height, ramp, halo, dither),
            PortraitBackdropStyle.Vignette => PaintVignette(x, y, width, height, ramp, halo, dither),
            PortraitBackdropStyle.DiagonalRays => PaintRays(x, y, width, height, ramp, halo, dither),
            PortraitBackdropStyle.HexGrid => PaintHexGrid(x, y, width, height, ramp, halo, dither),
            PortraitBackdropStyle.Halo => PaintHalo(x, y, width, height, ramp, halo, dither),
            _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unsupported portrait backdrop style."),
        };
    }

    private static Rgba32 PaintHalo(int x, int y, int width, int height, PaletteRamp ramp, PaletteRamp halo, float dither)
    {
        float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(width * 0.5f, height * 0.40f)) / (width * 0.36f);
        if (dist is > 0.96f and < 1.04f)
        {
            return halo[3].ToRgba32();
        }

        if (dist < 1f)
        {
            int index = Math.Clamp((int)(((1f - dist) * 3.2f) + dither), 0, 3);
            return halo[index + 1].ToRgba32();
        }

        return VerticalRamp(y, height, ramp, dither);
    }

    private static Rgba32 PaintArch(int x, int y, int width, int height, PaletteRamp ramp, PaletteRamp halo, float dither)
    {
        float nx = MathF.Abs(((x + 0.5f) / width) - 0.5f);
        float ny = (y + 0.5f) / height;
        bool insideArch = nx < 0.34f && (ny > 0.36f || ((nx / 0.34f) * (nx / 0.34f)) + (((0.36f - ny) / 0.24f) * ((0.36f - ny) / 0.24f)) < 1f);
        if (insideArch)
        {
            float glow = (1f - (nx / 0.34f)) * 0.65f + ((1f - ny) * 0.35f);
            return halo[Math.Clamp((int)((glow * 2.5f) + dither), 0, 3) + 1].ToRgba32();
        }

        bool pillarEdge = MathF.Abs(nx - 0.34f) < 0.025f && ny > 0.34f;
        return pillarEdge ? halo[3].ToRgba32() : VerticalRamp(y, height, ramp, dither);
    }

    private static Rgba32 PaintVignette(int x, int y, int width, int height, PaletteRamp ramp, PaletteRamp halo, float dither)
    {
        float dx = ((x + 0.5f) / width) - 0.5f;
        float dy = ((y + 0.5f) / height) - 0.45f;
        float r = MathF.Sqrt((dx * dx) + (dy * dy)) / 0.55f;
        float glow = Math.Clamp(1f - r, 0f, 1f);
        int idx = Math.Clamp((int)((glow * 3.2f) + dither), 0, 3);
        return glow > 0.22f ? halo[idx + 1].ToRgba32() : ramp[Math.Clamp((int)((glow * 2f) + dither), 0, 2)].ToRgba32();
    }

    private static Rgba32 PaintRays(int x, int y, int width, int height, PaletteRamp ramp, PaletteRamp halo, float dither)
    {
        float proj = ((x * 0.7f) + (y * 0.55f)) / width;
        float wave = MathF.Sin(proj * 18f);
        if (wave > 0.62f)
        {
            float t = 1f - (y / (float)height);
            return halo[Math.Clamp((int)((t * 1.8f) + dither), 0, 2) + 1].ToRgba32();
        }

        return VerticalRamp(y, height, ramp, dither);
    }

    private static Rgba32 PaintHexGrid(int x, int y, int width, int height, PaletteRamp ramp, PaletteRamp halo, float dither)
    {
        int cell = Math.Max(10, width / 8);
        int gy = y / cell;
        int lx = Math.Abs(((x + ((gy & 1) * (cell / 2))) % cell) - (cell / 2));
        int ly = Math.Abs((y % cell) - (cell / 2));
        bool edge = (lx + ly) == (cell / 2);
        if (edge && y < (height * 3) / 4 && ((x + y) & 1) == 0)
        {
            return halo[2].ToRgba32();
        }

        return VerticalRamp(y, height, ramp, dither);
    }

    private static Rgba32 VerticalRamp(int y, int height, PaletteRamp ramp, float dither)
    {
        float t = 1f - (y / (float)height);
        return ramp[Math.Clamp((int)((t * 2.4f) + dither), 0, 3)].ToRgba32();
    }

    private static void ApplyGroundShadow(PixelCanvas canvas, PixelCanvas sprite, PaletteRamp ramp)
    {
        (int maxY, int minX, int maxX) = FindFootSpan(sprite);
        if (maxY < 0 || maxX <= minX)
        {
            return;
        }

        float cx = (minX + maxX) * 0.5f;
        float cy = MathF.Min(canvas.Height - 3f, maxY + 0.5f);
        float rx = MathF.Max(8f, (maxX - minX) * 0.58f);
        float ry = MathF.Max(3f, rx * 0.24f);
        Rgba32 shadowColor = ramp[0].ToRgba32();
        int y0 = Math.Max(0, (int)MathF.Floor(cy - ry));
        int y1 = Math.Min(canvas.Height - 1, (int)MathF.Ceiling(cy + ry));
        int x0 = Math.Max(0, (int)MathF.Floor(cx - rx));
        int x1 = Math.Min(canvas.Width - 1, (int)MathF.Ceiling(cx + rx));
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                float nx = (x - cx) / rx;
                float ny = (y - cy) / ry;
                float dist = (nx * nx) + (ny * ny);
                if (dist <= 0.65f || (dist <= 1f && OrderedDither.Threshold(x, y) < 1f - dist))
                {
                    canvas[x, y] = shadowColor;
                }
            }
        }
    }

    private static (int MaxY, int MinX, int MaxX) FindFootSpan(PixelCanvas sprite)
    {
        int maxY = -1;
        for (int y = sprite.Height - 1; y >= 0 && maxY < 0; y--)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A != 0)
                {
                    maxY = y;
                    break;
                }
            }
        }

        if (maxY < 0)
        {
            return (-1, 0, 0);
        }

        int minX = sprite.Width;
        int maxX = 0;
        int bandTop = Math.Max(0, maxY - 12);
        for (int y = bandTop; y <= maxY; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A != 0)
                {
                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                }
            }
        }

        return (maxY, minX, maxX);
    }
}
