using System.Numerics;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Rendering;

/// <summary>
/// A finished portrait token: the backdrop, a two-tone ground shadow fitted to the unit's footprint, then the sprite.
/// The shadow anchors every foot to one ground plane, so far paws seen higher up the frame still read as standing.
/// </summary>
public static class Token
{
    private const float LowBand = 0.22f, Pad = 0.07f;

    public static PixelCanvas Compose(Source src, List<MeshTri> tris, OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        PixelCanvas sprite = MeshProto.Render(tris, cam, src.Look, src.Ao, marks, OverrideLoader.LoadForSource(src, cam.Width));
        return ComposeFromSprite(sprite, src, tris, cam);
    }

    /// <summary>Composites a pre-rendered <paramref name="sprite"/> onto the token backdrop and ground shadow.</summary>
    public static PixelCanvas ComposeFromSprite(PixelCanvas sprite, Source src, List<MeshTri> tris, OrthoCamera cam)
    {
        PixelCanvas canvas = PortraitComposer.Compose(new PixelCanvas(sprite.Width, sprite.Height), src.Look.Backdrop, src.Look.Energy);
        Shadow(canvas, tris, src.Look, cam);
        canvas.Blit(sprite, 0, 0);
        return canvas;
    }

    /// <summary>
    /// Darkens the ground under the lowest part of the body: an ellipse along the footprint's principal axis. Glowing
    /// surfaces cast none, so an afterimage standing apart leaves the ground between it and the figure lit rather than
    /// stretching one long shadow across the disc.
    /// </summary>
    private static void Shadow(PixelCanvas canvas, List<MeshTri> tris, MeshProto.Look look, OrthoCamera cam)
    {
        float top = MeshProto.Points(tris).Max(p => p.Y);
        var feet = MeshProto.Points(tris.Where(t => !look.Palette[look.Map[t.Swatch]].Emissive))
            .Where(p => p.Y < top * LowBand).Select(p => new Vector2(p.X, p.Z)).ToList();
        if (feet.Count < 3) return;
        Vector2 mean = feet.Aggregate(Vector2.Zero, (a, p) => a + p) / feet.Count;
        float xx = feet.Average(p => (p.X - mean.X) * (p.X - mean.X)), zz = feet.Average(p => (p.Y - mean.Y) * (p.Y - mean.Y));
        float xz = feet.Average(p => (p.X - mean.X) * (p.Y - mean.Y));
        float angle = 0.5f * MathF.Atan2(2f * xz, xx - zz);
        Vector2 major = new(MathF.Cos(angle), MathF.Sin(angle)), minor = new(-major.Y, major.X);
        float a = feet.Max(p => MathF.Abs(Vector2.Dot(p - mean, major))) + Pad, b = feet.Max(p => MathF.Abs(Vector2.Dot(p - mean, minor))) + Pad;
        Vector2[] ring = Enumerable.Range(0, 40).Select(k =>
        {
            float t = MathF.Tau * k / 40;
            Vector2 g = mean + (major * (a * MathF.Cos(t))) + (minor * (b * MathF.Sin(t)));
            return Projection.Project(cam, new Vector3(g.X, 0f, g.Y));
        }).ToArray();
        Vector2 centre = Projection.Project(cam, new Vector3(mean.X, 0f, mean.Y));
        Fill(canvas, ring, centre);
    }

    private static void Fill(PixelCanvas canvas, Vector2[] ring, Vector2 centre)
    {
        int x0 = (int)MathF.Floor(ring.Min(p => p.X)), x1 = (int)MathF.Ceiling(ring.Max(p => p.X));
        int y0 = (int)MathF.Floor(ring.Min(p => p.Y)), y1 = (int)MathF.Ceiling(ring.Max(p => p.Y));
        Vector2[] inner = ring.Select(p => centre + ((p - centre) * 0.72f)).ToArray();
        float inkHue = Oklch.FromRgb(Rgb.FromHex("#0c0a14")).H;
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                if (!canvas.Contains(x, y) || !Inside(ring, new Vector2(x, y))) continue;
                bool isInner = Inside(inner, new Vector2(x, y));
                canvas[x, y] = ShiftShadow(canvas[x, y], isInner ? 0.16f : 0.09f, inkHue);
            }
        }
    }

    private static Rgba32 ShiftShadow(Rgba32 p, float lDrop, float inkHue)
    {
        Oklch lch = Oklch.FromRgb(new Rgb(p.R / 255f, p.G / 255f, p.B / 255f));
        float delta = ((inkHue - lch.H + 540f) % 360f) - 180f;
        float hue = (lch.H + Math.Clamp(delta, -14f, 14f) + 360f) % 360f;
        Rgb shifted = new Oklch(Math.Clamp(lch.L - lDrop, 0.04f, 0.98f), lch.C * 0.90f, hue).ToRgb();
        return shifted.ToRgba32() with { A = p.A };
    }

    private static bool Inside(Vector2[] poly, Vector2 q)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].Y > q.Y) != (poly[j].Y > q.Y) && q.X < ((poly[j].X - poly[i].X) * (q.Y - poly[i].Y) / (poly[j].Y - poly[i].Y)) + poly[i].X) inside = !inside;
        }
        return inside;
    }
}
