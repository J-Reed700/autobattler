using System.Collections.Immutable;
using System.Globalization;
using PixelForge.Studio.Server.Reviews;

namespace PixelForge.Studio.Server.Imaging;

/// <summary>Pure C# rasterizer burning crisp vector annotations and numbered callout badges onto RGBA images.</summary>
public static class RasterDrawer
{
    private static readonly ImmutableArray<string> DigitGlyphs =
    [
        "01110,10001,10011,10101,11001,10001,01110", // 0
        "00100,01100,00100,00100,00100,00100,01110", // 1
        "01110,10001,00001,00110,01000,10000,11111", // 2
        "11110,00001,00001,01110,00001,00001,11110", // 3
        "00010,00110,01010,10010,11111,00010,00010", // 4
        "11111,10000,11110,00001,00001,10001,01110", // 5
        "01110,10000,11110,10001,10001,10001,01110", // 6
        "11111,00001,00010,00100,01000,01000,01000", // 7
        "01110,10001,10001,01110,10001,10001,01110", // 8
        "01110,10001,10001,01111,00001,00001,01110", // 9
    ];

    /// <summary>Draws an annotation scaled by <paramref name="scale"/> onto <paramref name="canvas"/>.</summary>
    public static void DrawAnnotation(RgbaImage canvas, ReviewAnnotation ann, int scale, int offsetX = 0, int offsetY = 0)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(ann);
        RgbColor color = SeverityRgb(ann.Severity);
        StrokeSpec stroke = new(scale, offsetX, offsetY, Math.Max(1, scale / 2), color);

        if (string.Equals(ann.Tool, "lasso", StringComparison.OrdinalIgnoreCase) && ann.PolygonPx is { Count: >= 2 })
        {
            DrawPolygon(canvas, ann.PolygonPx, stroke);
        }
        else if (string.Equals(ann.Tool, "arrow", StringComparison.OrdinalIgnoreCase) && ann.ArrowTailPx is { Length: 2 } && ann.ArrowTipPx is { Length: 2 })
        {
            DrawArrow(canvas, ann.ArrowTailPx, ann.ArrowTipPx, stroke);
        }
        else if (string.Equals(ann.Tool, "pin", StringComparison.OrdinalIgnoreCase) && ann.PinPx is { Length: 2 })
        {
            DrawPin(canvas, ann.PinPx, stroke);
        }
        else if (ann.BboxPx.Length == 4)
        {
            DrawBox(canvas, ann.BboxPx, stroke);
        }

        (int bx, int by) = BadgeAnchor(ann, scale, offsetX, offsetY);
        DrawNumberBadge(canvas, bx, by, ann.Id, color);
    }

    private static void DrawPolygon(RgbaImage canvas, List<int[]> pts, StrokeSpec s)
    {
        for (int i = 0; i < pts.Count; i++)
        {
            int[] a = pts[i];
            int[] c = pts[(i + 1) % pts.Count];
            if (a.Length < 2 || c.Length < 2)
            {
                continue;
            }

            DrawHaloLine(
                canvas,
                ((a[0] - s.Ox) * s.Scale) + (s.Scale / 2),
                ((a[1] - s.Oy) * s.Scale) + (s.Scale / 2),
                ((c[0] - s.Ox) * s.Scale) + (s.Scale / 2),
                ((c[1] - s.Oy) * s.Scale) + (s.Scale / 2),
                s);
        }
    }

    private static void DrawBox(RgbaImage canvas, int[] bbox, StrokeSpec s)
    {
        int x0 = (bbox[0] - s.Ox) * s.Scale;
        int y0 = (bbox[1] - s.Oy) * s.Scale;
        int x1 = ((bbox[0] + bbox[2] - s.Ox) * s.Scale) - 1;
        int y1 = ((bbox[1] + bbox[3] - s.Oy) * s.Scale) - 1;
        DrawHaloLine(canvas, x0, y0, x1, y0, s);
        DrawHaloLine(canvas, x1, y0, x1, y1, s);
        DrawHaloLine(canvas, x1, y1, x0, y1, s);
        DrawHaloLine(canvas, x0, y1, x0, y0, s);
    }

    private static void DrawArrow(RgbaImage canvas, int[] tail, int[] tip, StrokeSpec s)
    {
        int x0 = ((tail[0] - s.Ox) * s.Scale) + (s.Scale / 2);
        int y0 = ((tail[1] - s.Oy) * s.Scale) + (s.Scale / 2);
        int x1 = ((tip[0] - s.Ox) * s.Scale) + (s.Scale / 2);
        int y1 = ((tip[1] - s.Oy) * s.Scale) + (s.Scale / 2);
        DrawHaloLine(canvas, x0, y0, x1, y1, s);

        float dx = x0 - x1;
        float dy = y0 - y1;
        float len = MathF.Sqrt((dx * dx) + (dy * dy));
        if (len < 1f)
        {
            return;
        }

        float ux = dx / len;
        float uy = dy / len;
        float headLen = s.Scale * 2.5f;
        int ax = (int)MathF.Round(x1 + (ux * headLen) - (uy * headLen * 0.55f));
        int ay = (int)MathF.Round(y1 + (uy * headLen) + (ux * headLen * 0.55f));
        int bx = (int)MathF.Round(x1 + (ux * headLen) + (uy * headLen * 0.55f));
        int by = (int)MathF.Round(y1 + (uy * headLen) - (ux * headLen * 0.55f));
        DrawHaloLine(canvas, x1, y1, ax, ay, s);
        DrawHaloLine(canvas, x1, y1, bx, by, s);
    }

    private static void DrawPin(RgbaImage canvas, int[] pin, StrokeSpec s)
    {
        int cx = ((pin[0] - s.Ox) * s.Scale) + (s.Scale / 2);
        int cy = ((pin[1] - s.Oy) * s.Scale) + (s.Scale / 2);
        int rad = s.Scale + 2;
        DrawCircle(canvas, cx, cy, rad + 1, new RgbColor(16, 18, 24));
        DrawCircle(canvas, cx, cy, rad, s.Color);
        canvas.SetPixel(cx, cy, 255, 255, 255);
    }

    private static void DrawHaloLine(RgbaImage canvas, int x0, int y0, int x1, int y1, StrokeSpec s)
    {
        DrawLine(canvas, x0, y0, x1, y1, s.Thickness + 1, new RgbColor(14, 16, 22));
        DrawLine(canvas, x0, y0, x1, y1, s.Thickness, s.Color);
    }

    private static void DrawLine(RgbaImage canvas, int x0, int y0, int x1, int y1, int radius, RgbColor c)
    {
        int dx = Math.Abs(x1 - x0);
        int sx = x0 < x1 ? 1 : -1;
        int dy = -Math.Abs(y1 - y0);
        int sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;
        while (true)
        {
            FillDisc(canvas, x0, y0, radius, c);
            if (x0 == x1 && y0 == y1)
            {
                break;
            }

            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    private static void DrawCircle(RgbaImage canvas, int cx, int cy, int radius, RgbColor c)
    {
        for (int a = 0; a < 36; a++)
        {
            float rad = a * MathF.Tau / 36f;
            int x = (int)MathF.Round(cx + (MathF.Cos(rad) * radius));
            int y = (int)MathF.Round(cy + (MathF.Sin(rad) * radius));
            FillDisc(canvas, x, y, 1, c);
        }
    }

    private static void FillDisc(RgbaImage canvas, int cx, int cy, int radius, RgbColor c)
    {
        int r2 = radius * radius;
        for (int dy = -radius; dy <= radius; dy++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                if ((dx * dx) + (dy * dy) <= r2)
                {
                    canvas.SetPixel(cx + dx, cy + dy, c.R, c.G, c.B);
                }
            }
        }
    }

    private static void DrawNumberBadge(RgbaImage canvas, int cx, int cy, int id, RgbColor c)
    {
        string text = id.ToString(CultureInfo.InvariantCulture);
        int padX = 4;
        int bw = (text.Length * 6) + (padX * 2) - 1;
        int bh = 11;
        int x0 = Math.Clamp(cx - (bw / 2), 1, Math.Max(1, canvas.Width - bw - 2));
        int y0 = Math.Clamp(cy - (bh / 2), 1, Math.Max(1, canvas.Height - bh - 2));

        FillBadgeBox(canvas, x0 - 1, y0 - 1, bw + 2, bh + 2, new RgbColor(16, 18, 24));
        FillBadgeBox(canvas, x0, y0, bw, bh, c);

        int gx = x0 + padX;
        foreach (char ch in text)
        {
            DrawDigit(canvas, gx, y0 + 2, ch - '0');
            gx += 6;
        }
    }

    private static void FillBadgeBox(RgbaImage canvas, int x0, int y0, int w, int h, RgbColor c)
    {
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                canvas.SetPixel(x0 + x, y0 + y, c.R, c.G, c.B);
            }
        }
    }

    private static void DrawDigit(RgbaImage canvas, int x0, int y0, int digit)
    {
        if ((uint)digit >= (uint)DigitGlyphs.Length)
        {
            return;
        }

        string[] rows = DigitGlyphs[digit].Split(',');
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '1')
                {
                    canvas.SetPixel(x0 + x, y0 + y, 255, 255, 255);
                }
            }
        }
    }

    private static (int X, int Y) BadgeAnchor(ReviewAnnotation ann, int scale, int ox, int oy)
    {
        if (string.Equals(ann.Tool, "arrow", StringComparison.OrdinalIgnoreCase) && ann.ArrowTailPx is { Length: 2 })
        {
            return ((ann.ArrowTailPx[0] - ox) * scale, ((ann.ArrowTailPx[1] - oy) * scale) - 10);
        }

        if (string.Equals(ann.Tool, "pin", StringComparison.OrdinalIgnoreCase) && ann.PinPx is { Length: 2 })
        {
            return ((ann.PinPx[0] - ox) * scale + 10, ((ann.PinPx[1] - oy) * scale) - 10);
        }

        if (ann.BboxPx.Length >= 2)
        {
            return ((ann.BboxPx[0] - ox) * scale, ((ann.BboxPx[1] - oy) * scale) - 8);
        }

        return (12, 12);
    }

    private static RgbColor SeverityRgb(string? severity) =>
        (severity ?? "fix").ToLowerInvariant() switch
        {
            "blocker" or "critical" => new(255, 77, 79),
            "polish" => new(77, 171, 247),
            _ => new(255, 176, 32),
        };

    private readonly record struct RgbColor(byte R, byte G, byte B);

    private readonly record struct StrokeSpec(int Scale, int Ox, int Oy, int Thickness, RgbColor Color);
}
