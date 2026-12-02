using System.Numerics;

/// <summary>
/// Plane-outline helpers for slab parts (shield boards, hex plates, rims): regular polygons, insetting an outline, clipping
/// one outline to a convex one, cutting one along a jagged line, a point-inside test, a clipped honeycomb, a mitred rim band,
/// and signed area. Outlines run counter-clockwise in X/Y.
/// </summary>
public static class Polygons
{
    /// <summary>A regular polygon of <paramref name="sides"/> corners on a circle of <paramref name="radius"/>, the first at <paramref name="startDegrees"/>.</summary>
    public static Vector2[] Regular(int sides, float radius, float startDegrees = 90f)
    {
        float start = startDegrees * MathF.PI / 180f;
        return Enumerable.Range(0, sides).Select(k => radius * new Vector2(MathF.Cos(start + (MathF.Tau * k / sides)), MathF.Sin(start + (MathF.Tau * k / sides)))).ToArray();
    }

    /// <summary>The outline moved <paramref name="distance"/> inward, each corner along its bisector so the edges stay parallel.</summary>
    public static Vector2[] Inset(IReadOnlyList<Vector2> outline, float distance)
    {
        int n = outline.Count;
        var inset = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            Vector2 before = outline[(k + n - 1) % n], at = outline[k], after = outline[(k + 1) % n];
            Vector2 n1 = Inward(at - before), n2 = Inward(after - at);
            Vector2 bisector = Vector2.Normalize(n1 + n2);
            inset[k] = at + (bisector * (distance / MathF.Max(0.35f, Vector2.Dot(bisector, n1))));
        }
        return inset;
    }

    /// <summary>The part of <paramref name="subject"/> inside the convex outline <paramref name="window"/> (Sutherland-Hodgman).</summary>
    public static List<Vector2> Clip(IReadOnlyList<Vector2> subject, IReadOnlyList<Vector2> window)
    {
        var kept = subject.ToList();
        for (int k = 0; k < window.Count && kept.Count > 0; k++)
        {
            Vector2 a = window[k], b = window[(k + 1) % window.Count];
            var input = kept;
            kept = [];
            for (int i = 0; i < input.Count; i++)
            {
                Vector2 p = input[i], q = input[(i + 1) % input.Count];
                float sp = Side(a, b, p), sq = Side(a, b, q);
                if (sp >= 0) kept.Add(p);
                if ((sp >= 0) != (sq >= 0)) kept.Add(p + ((q - p) * (sp / (sp - sq))));
            }
        }
        return kept;
    }

    /// <summary>
    /// Pointy-topped hex cells of corner radius <paramref name="cell"/> tiling the plane round the origin with
    /// <paramref name="seam"/> between neighbours, each clipped to the convex <paramref name="window"/>. Slivers under a fifth
    /// of a whole cell are dropped.
    /// </summary>
    public static IEnumerable<Vector2[]> Honeycomb(IReadOnlyList<Vector2> window, float cell, float seam)
    {
        Vector2[] tile = Regular(6, cell - (seam / MathF.Sqrt(3f)));
        float across = MathF.Sqrt(3f) * cell, full = Area(tile), reach = window.Max(p => p.Length());
        int rows = (int)(reach / (1.5f * cell)) + 1, cols = (int)(reach / across) + 1;
        for (int j = -rows; j <= rows; j++)
        {
            for (int i = -cols; i <= cols; i++)
            {
                var centre = new Vector2((i + ((j & 1) * 0.5f)) * across, j * 1.5f * cell);
                List<Vector2> piece = Clip(tile.Select(p => p + centre).ToArray(), window);
                if (piece.Count >= 3 && Area(piece) > full * 0.2f) yield return [.. piece];
            }
        }
    }

    /// <summary>The band between an outline and its inset by <paramref name="width"/>, as one mitred quad per edge (a rim).</summary>
    public static IEnumerable<Vector2[]> Band(IReadOnlyList<Vector2> outline, float width)
    {
        Vector2[] inner = Inset(outline, width);
        for (int k = 0; k < outline.Count; k++)
        {
            int m = (k + 1) % outline.Count;
            yield return [outline[k], outline[m], inner[m], inner[k]];
        }
    }

    /// <summary>
    /// The part of the convex <paramref name="outline"/> left of <paramref name="line"/> as it runs, the line going into the
    /// outline once and out once. The first <paramref name="intact"/> edges are the outline's own, from where the line comes
    /// out round to where it goes in; the rest follow the line.
    /// </summary>
    public static Vector2[] Cut(IReadOnlyList<Vector2> outline, IReadOnlyList<Vector2> line, out int intact)
    {
        var crossings = Crossings(outline, line).ToList();
        if (crossings.Count != 2) throw new ArgumentException("The line must cross the outline exactly twice.", nameof(line));
        var (inEdge, inSegment, entry) = crossings[0];
        var (outEdge, outSegment, exit) = crossings[1];
        var cut = new List<Vector2> { exit };
        for (int k = (outEdge + 1) % outline.Count; ; k = (k + 1) % outline.Count)
        {
            cut.Add(outline[k]);
            if (k == inEdge) break;
        }
        intact = cut.Count;
        cut.Add(entry);
        for (int j = inSegment + 1; j <= outSegment; j++) cut.Add(line[j]);
        return [.. cut];
    }

    /// <summary>Whether <paramref name="p"/> lies inside <paramref name="outline"/>, convex or not (even-odd).</summary>
    public static bool Contains(IReadOnlyList<Vector2> outline, Vector2 p)
    {
        bool inside = false;
        for (int k = 0, m = outline.Count - 1; k < outline.Count; m = k++)
        {
            Vector2 a = outline[k], b = outline[m];
            if ((a.Y > p.Y) != (b.Y > p.Y) && p.X < a.X + ((b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y))) inside = !inside;
        }
        return inside;
    }

    /// <summary>The signed area: positive for a counter-clockwise outline.</summary>
    public static float Area(IReadOnlyList<Vector2> outline)
    {
        float twice = 0;
        for (int k = 0; k < outline.Count; k++)
        {
            Vector2 u = outline[k], v = outline[(k + 1) % outline.Count];
            twice += (u.X * v.Y) - (v.X * u.Y);
        }
        return twice * 0.5f;
    }

    /// <summary>Where <paramref name="line"/> crosses the outline's edges, in order along the line: the edge, the line's segment, the point.</summary>
    private static IEnumerable<(int Edge, int Segment, Vector2 At)> Crossings(IReadOnlyList<Vector2> outline, IReadOnlyList<Vector2> line)
    {
        for (int j = 0; j + 1 < line.Count; j++)
        {
            Vector2 p = line[j], d = line[j + 1] - p;
            var hits = new List<(float T, int Edge, Vector2 At)>();
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i], e = outline[(i + 1) % outline.Count] - a;
                float across = Cross(d, e);
                if (MathF.Abs(across) < 1e-9f) continue;
                float t = Cross(a - p, e) / across, s = Cross(a - p, d) / across;
                if (t >= 0 && t < 1 && s >= 0 && s < 1) hits.Add((t, i, p + (d * t)));
            }
            foreach (var hit in hits.OrderBy(h => h.T)) yield return (hit.Edge, j, hit.At);
        }
    }

    private static float Cross(Vector2 a, Vector2 b) => (a.X * b.Y) - (a.Y * b.X);

    /// <summary>The unit normal on the inside (left) of an edge running counter-clockwise.</summary>
    private static Vector2 Inward(Vector2 edge) => Vector2.Normalize(new Vector2(-edge.Y, edge.X));

    /// <summary>Positive when <paramref name="p"/> lies left of the line from <paramref name="a"/> to <paramref name="b"/>.</summary>
    private static float Side(Vector2 a, Vector2 b, Vector2 p) => ((b.X - a.X) * (p.Y - a.Y)) - ((b.Y - a.Y) * (p.X - a.X));
}
