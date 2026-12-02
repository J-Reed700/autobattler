using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

/// <summary>
/// Draws the hand-drawn face pixels into a render, in two steps around the tone resolve: <see cref="Shade"/> first moves
/// the skin's own tones under a stamp's shading characters and smooths away the crease lines, rim light and glints the
/// renderer put on the skin there, then <see cref="Ink"/> covers pixels with the stamp's inks. A stamp pixel lands only
/// where the render shows a surface at the mark's own depth, so a hood brim or a raised arm in front of the face hides it
/// and nothing spills off the head; when the mark names its skin, shading lands only on that skin and an ink only on the
/// skin or the hair. A symmetric stamp is a whole face and is drawn symmetric: a pixel lands only where its twin across
/// the centre lands too, twins are shaded from the same tone, and the stamp is widened by <see cref="Margin"/> columns of
/// plain skin so the smoothing reaches the face's edges. A face never loses one brow to a hood's edge, one eye corner to
/// the side the light falls from, or gains a pale rim down one cheek. Each mark is projected once and its stamp laid down
/// as one block, so a face's features never drift apart.
/// </summary>
public static class FacePass
{
    /// <summary>Columns of plain skin a whole face's stamp is widened by on each side: past the edge of any head it fits.</summary>
    private const int Margin = 3;

    /// <summary>Before the tones are resolved: shades the skin under each stamp's shading characters.</summary>
    public static void Shade(ToneMap tones, GBuffer buffer, OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        foreach (var (m, stamp, x0, y0) in Laid(cam, marks))
        {
            var shaded = new List<(int X, int Y, ToneTexel Tone)>();
            foreach (var (c, x, y, twin) in Landing(buffer, cam, m, stamp, x0, y0))
            {
                if (Stamp.Shade(c) is int step) shaded.Add((x, y, Shaded(tones, x, twin, y, m.Draw, step)));
            }
            foreach (var (x, y, tone) in shaded) tones[x, y] = tone;
        }
    }

    /// <summary>After the tones are resolved: covers pixels with each stamp's inks.</summary>
    public static void Ink(PixelCanvas canvas, GBuffer buffer, OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        foreach (var (m, stamp, x0, y0) in Laid(cam, marks))
        {
            foreach (var (c, x, y, _) in Landing(buffer, cam, m, stamp, x0, y0))
            {
                if (stamp.Inks.TryGetValue(c, out Rgba32 ink)) canvas[x, y] = ink;
            }
        }
    }

    /// <summary>
    /// For checks: each mark drawn, with its stamp's box, its ink pixel count and the ink pixels that do not land.
    /// </summary>
    public static IEnumerable<FaceLanding> Audit(GBuffer buffer, OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        foreach (var (m, stamp, x0, y0) in Laid(cam, marks))
        {
            var landed = Landing(buffer, cam, m, stamp, x0, y0).Select(p => (p.X, p.Y)).ToHashSet();
            var inks = Enumerable.Range(0, stamp.Height)
                .SelectMany(sy => Enumerable.Range(0, stamp.Width)
                    .Where(sx => stamp.Inks.ContainsKey(stamp.Rows[sy][sx]))
                    .Select(sx => (X: x0 + sx, Y: y0 + sy)))
                .ToList();
            var dropped = inks.Where(p => !landed.Contains(p)).ToList();
            yield return new FaceLanding(x0, y0, stamp.Width, stamp.Height, inks.Count, dropped);
        }
    }

    /// <summary>
    /// Each mark that faces the camera, with the stamp drawn for its size (a whole face widened by its margin) and the pixel
    /// its top-left corner lands on.
    /// </summary>
    private static IEnumerable<(PlacedMark Mark, Stamp Stamp, int X, int Y)> Laid(OrthoCamera cam, IReadOnlyList<PlacedMark> marks)
    {
        foreach (PlacedMark m in marks)
        {
            float facing = -Vector3.Dot(m.Normal, cam.Forward);
            if (facing < 0.25f || m.Draw.Pick(m.Stature / cam.PixelWorldSize, facing) is not { } picked) continue;
            Stamp stamp = picked.Symmetric ? picked.Padded(Margin) : picked;
            Vector3 d = m.At - cam.Target;
            int px = (int)MathF.Floor((Vector3.Dot(d, cam.Right) / cam.PixelWorldSize) + (cam.Width * 0.5f));
            int py = (int)MathF.Floor((cam.Height * 0.5f) - (Vector3.Dot(d, cam.Up) / cam.PixelWorldSize));
            yield return (m, stamp, px - stamp.AnchorX, py - stamp.AnchorY);
        }
    }

    /// <summary>
    /// Each pixel of a laid stamp that lands, with the column of its twin across the centre (its own column on a stamp
    /// that is not symmetric). A pixel lands where both it and its twin show a surface it may cover.
    /// </summary>
    private static IEnumerable<(char C, int X, int Y, int Twin)> Landing(GBuffer buffer, OrthoCamera cam, PlacedMark m, Stamp stamp, int x0, int y0)
    {
        for (int sy = 0; sy < stamp.Height; sy++)
        {
            for (int sx = 0; sx < stamp.Width; sx++)
            {
                char c = stamp.Rows[sy][sx];
                int x = x0 + sx, y = y0 + sy, twin = stamp.Symmetric ? x0 + stamp.Width - 1 - sx : x;
                if (Covers(buffer, cam, m, c, x, y) && Covers(buffer, cam, m, c, twin, y)) yield return (c, x, y, twin);
            }
        }
    }

    /// <summary>
    /// Whether pixel (x, y) shows a surface at the mark's own depth that stamp character <paramref name="c"/> may cover:
    /// a shading character only the mark's skin, an ink the skin or the hair; anything there when the mark names no skin.
    /// </summary>
    private static bool Covers(GBuffer buffer, OrthoCamera cam, PlacedMark m, char c, int x, int y)
    {
        if (!buffer.Contains(x, y)) return false;
        GBufferTexel t = buffer[x, y];
        if (!t.Hit || MathF.Abs(Vector3.Dot(t.Position - m.At, cam.Forward)) >= m.Draw.Reach * m.Scale) return false;
        return m.Draw.Skin is not { } skin || t.Material == skin || (Stamp.Shade(c) is null && t.Material == m.Draw.Hair);
    }

    /// <summary>
    /// The texel at (x, y) moved <paramref name="step"/> ramp steps, a crease, rim or glint on the skin first smoothed into it. A
    /// darkening step starts from the darker of the texel and its twin at <paramref name="twin"/>, a lightening step from
    /// the lighter, so both sides of a face come out alike whichever side the light falls from.
    /// </summary>
    private static ToneTexel Shaded(ToneMap tones, int x, int twin, int y, Feature draw, int step)
    {
        ToneTexel t = Smoothed(tones, x, y, draw);
        if (t.Kind != ToneKind.Surface) return t;
        ToneTexel pair = Smoothed(tones, twin, y, draw);
        int other = pair.Kind == ToneKind.Surface ? pair.Tone : t.Tone;
        int from = step < 0 ? Math.Min(t.Tone, other) : step > 0 ? Math.Max(t.Tone, other) : t.Tone;
        return t with { Tone = Math.Max(0, from + step) };
    }

    /// <summary>
    /// The texel at (x, y), a crease line, rim light or glint the renderer put on the skin smoothed into the surface around
    /// it: on a face those read as stray lines and as one cheek lit unlike the other.
    /// </summary>
    private static ToneTexel Smoothed(ToneMap tones, int x, int y, Feature draw)
    {
        ToneTexel t = tones[x, y];
        bool stray = t.Kind is ToneKind.InnerLine or ToneKind.Rim or ToneKind.Glint;
        return stray && t.Material == draw.Skin ? t with { Kind = ToneKind.Surface, Tone = Around(tones, x, y, t) } : t;
    }

    /// <summary>The most common tone among the plain surface pixels of the same material around (x, y).</summary>
    private static int Around(ToneMap tones, int x, int y, ToneTexel line)
    {
        var counts = new Dictionary<int, int>();
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                ToneTexel n = tones.At(x + dx, y + dy);
                if (n.Kind == ToneKind.Surface && n.Material == line.Material) counts[n.Tone] = counts.GetValueOrDefault(n.Tone) + 1;
            }
        }
        return counts.Count == 0 ? 1 : counts.MaxBy(c => (c.Value, c.Key)).Key;
    }
}
