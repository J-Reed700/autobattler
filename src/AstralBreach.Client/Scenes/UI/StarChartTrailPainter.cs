using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Paints bowed Cubic Bezier cartographer trails, hand-inked footsteps, wax breadcrumbs, and animated warp motes
/// across the expedition folio.
/// </summary>
internal static class StarChartTrailPainter
{
    private const float DashLengthPx = 7.5f;
    private const float GapLengthPx = 7.0f;

    public static void DrawAllEdges(
        ICanvas canvas,
        Color ink,
        IReadOnlyList<StarChartEdgeView> edges,
        IReadOnlyDictionary<MapNodeId, Vector2> positions,
        IReadOnlySet<(MapNodeId From, MapNodeId To)>? activePreviewEdges,
        float pulseTime)
    {
        bool hasHover = activePreviewEdges is not null;
        for (int i = 0; i < edges.Count; i++)
        {
            StarChartEdgeView edge = edges[i];
            if (!positions.TryGetValue(edge.FromId, out Vector2 from) ||
                !positions.TryGetValue(edge.ToId, out Vector2 to))
            {
                continue;
            }

            uint seed = unchecked((uint)edge.FromId.Value.GetHashCode() * 397u ^ (uint)edge.ToId.Value.GetHashCode());
            bool isPreview = hasHover && activePreviewEdges!.Contains((edge.FromId, edge.ToId));
            DrawSingleEdge(canvas, edge, (from, to), (ink, seed), (hasHover, isPreview), pulseTime);
        }
    }

    public static void DrawReachableEdge(ICanvas canvas, Vector2 from, Vector2 to, bool dimmed, uint seed, float pulseTime)
    {
        float alpha = dimmed ? 0.42f : 1.0f;
        DrawSolidCurve(canvas, from, to, StarChartTheme.WithAlpha(StarChartPalette.TrailReachableGlow, 0.36f * alpha), 6.2f, seed);
        DrawSolidCurve(canvas, from, to, StarChartTheme.WithAlpha(StarChartPalette.TrailReachableStroke, 0.96f * alpha), 2.5f, seed);
        if (!dimmed)
        {
            DrawWarpMotes(canvas, from, to, StarChartPalette.TrailReachableMote, seed, pulseTime);
        }
    }

    private static void DrawSingleEdge(
        ICanvas canvas,
        StarChartEdgeView edge,
        (Vector2 From, Vector2 To) endpoints,
        (Color Ink, uint Seed) style,
        (bool HasHover, bool IsPreview) hover,
        float pulseTime)
    {
        (Vector2 from, Vector2 to) = endpoints;
        (Color ink, uint seed) = style;

        if (hover.IsPreview)
        {
            DrawPreviewEdge(canvas, edge, from, to, seed, pulseTime);
            return;
        }

        if (edge.IsTraversed)
        {
            DrawTraversedEdge(canvas, from, to, hover.HasHover, seed);
            return;
        }

        if (edge.IsImmediateReachable)
        {
            DrawReachableEdge(canvas, from, to, hover.HasHover, seed, pulseTime);
            return;
        }

        if (edge.IsInLiveSubgraph)
        {
            float alpha = hover.HasHover ? 0.25f : 0.78f;
            DrawHandInkedFootsteps(canvas, from, to, StarChartTheme.WithAlpha(ink, alpha), seed);
            return;
        }

        DrawSolidCurve(canvas, from, to, StarChartTheme.WithAlpha(ink, hover.HasHover ? 0.10f : 0.20f), 1.2f, seed);
    }

    private static void DrawTraversedEdge(ICanvas canvas, Vector2 from, Vector2 to, bool hasHover, uint seed)
    {
        float a = hasHover ? 0.45f : 0.92f;
        DrawSolidCurve(canvas, from, to, StarChartTheme.WithAlpha(StarChartPalette.TrailTraversedGlow, 0.24f * a), 5.0f, seed);
        DrawSolidCurve(canvas, from, to, StarChartTheme.WithAlpha(StarChartPalette.TrailTraversedStroke, a), 2.5f, seed);
        (Vector2 c1, Vector2 c2) = StarChartTrailMath.GetBezierControls(from, to, seed);
        Color brass = StarChartTheme.WithAlpha(StarChartPalette.TrailTraversedWaxDot, a);
        canvas.DrawCircle(StarChartTrailMath.EvalBezier(from, c1, c2, to, 0.34f), 2.4f, brass, true, -1f, true);
        canvas.DrawCircle(StarChartTrailMath.EvalBezier(from, c1, c2, to, 0.66f), 2.4f, brass, true, -1f, true);
    }

    private static void DrawPreviewEdge(ICanvas canvas, StarChartEdgeView edge, Vector2 from, Vector2 to, uint seed, float pulseTime)
    {
        DrawSolidCurve(canvas, from, to, StarChartPalette.TrailPreviewGlow, 5.8f, seed);
        DrawSolidCurve(canvas, from, to, StarChartPalette.TrailPreviewStroke, 2.6f, seed);
        if (edge.IsImmediateReachable)
        {
            DrawWarpMotes(canvas, from, to, StarChartPalette.TrailPreviewMote, seed, pulseTime);
        }
    }

    private static void DrawSolidCurve(ICanvas canvas, Vector2 from, Vector2 to, Color color, float width, uint seed)
    {
        canvas.DrawPolyline(StarChartTrailMath.SampleBezier(from, to, seed), color, width, true);
    }

    private static void DrawHandInkedFootsteps(ICanvas canvas, Vector2 from, Vector2 to, Color color, uint seed)
    {
        Vector2[] pts = StarChartTrailMath.SampleBezier(from, to, seed);
        float pattern = DashLengthPx + GapLengthPx;
        float dist = 0f;
        int segIdx = 0;

        for (int i = 0; i < pts.Length - 1; i++)
        {
            dist = DrawFootstepSegment(canvas, pts[i], pts[i + 1], dist, pattern, (color, seed), ref segIdx);
        }
    }

    private static float DrawFootstepSegment(
        ICanvas canvas,
        Vector2 a,
        Vector2 b,
        float dist,
        float pattern,
        (Color Color, uint Seed) style,
        ref int segIdx)
    {
        float segLen = a.DistanceTo(b);
        if (segLen <= 0.01f)
        {
            return dist;
        }

        Vector2 perp = new Vector2(-(b.Y - a.Y), b.X - a.X) / segLen;
        float local = 0f;
        while (local < segLen)
        {
            float phase = (dist + local) % pattern;
            float step = phase < DashLengthPx ? Math.Min(DashLengthPx - phase, segLen - local) : Math.Min(pattern - phase, segLen - local);
            if (phase < DashLengthPx && step > 0.6f)
            {
                float jit = StarChartTrailMath.HashSigned(style.Seed, (uint)segIdx++) * 0.85f;
                Vector2 p0 = a.Lerp(b, local / segLen) + perp * jit;
                Vector2 p1 = a.Lerp(b, (local + step) / segLen) + perp * jit;
                if (segIdx % 3 == 0)
                {
                    canvas.DrawCircle(p0.Lerp(p1, 0.5f), 1.8f, style.Color, true, -1f, true);
                }
                else
                {
                    canvas.DrawLine(p0, p1, style.Color, 2.1f, true);
                }
            }

            local += Math.Max(0.5f, step);
        }

        return dist + segLen;
    }

    private static void DrawWarpMotes(ICanvas canvas, Vector2 from, Vector2 to, Color baseColor, uint seed, float pulseTime)
    {
        (Vector2 c1, Vector2 c2) = StarChartTrailMath.GetBezierControls(from, to, seed);
        for (int m = 0; m < 3; m++)
        {
            float t = (pulseTime * 0.42f + m * 0.333f) % 1.0f;
            Vector2 p = StarChartTrailMath.EvalBezier(from, c1, c2, to, t);
            float env = Mathf.Sin(t * Mathf.Pi);
            canvas.DrawCircle(p, 4.6f, StarChartTheme.WithAlpha(baseColor, 0.28f * env), true, -1f, true);
            canvas.DrawCircle(p, 2.3f, StarChartTheme.WithAlpha(baseColor, 0.94f * env), true, -1f, true);
        }
    }
}
