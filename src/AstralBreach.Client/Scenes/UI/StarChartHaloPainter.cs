using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Paints grounded medallion drop-shadows and animated compass, focus, apex, and legend-spotlight halos.
/// </summary>
internal static class StarChartHaloPainter
{
    public static void DrawNodeShadows(
        ICanvas canvas,
        Color ink,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyDictionary<MapNodeId, Vector2> positions)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            StarChartNodeView node = nodes[i];
            if (!positions.TryGetValue(node.Id, out Vector2 pos))
            {
                continue;
            }

            float r = StarChartTheme.GetNodeRadius(node.NodeType);
            Vector2 off = pos + new Vector2(2.0f, 4.0f);
            canvas.DrawCircle(off, r + 3.5f, StarChartTheme.WithAlpha(ink, 0.22f), true, -1f, true);
            canvas.DrawCircle(off, r + 1.0f, StarChartTheme.WithAlpha(ink, 0.30f), true, -1f, true);
        }
    }

    public static void DrawNodeHalos(
        ICanvas canvas,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyDictionary<MapNodeId, Vector2> positions,
        MapNodeId? hoveredNodeId,
        (MapNodeType? Type, bool Hazard) filter,
        float pulseTime)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            StarChartNodeView node = nodes[i];
            if (!positions.TryGetValue(node.Id, out Vector2 pos))
            {
                continue;
            }

            bool isFocused = node.IsCurrent || hoveredNodeId == node.Id;
            bool matchesFilter = (filter.Type.HasValue && node.NodeType == filter.Type.Value)
                || (filter.Hazard && node.Modifier != SectorModifier.None);
            DrawSingleNodeHalo(canvas, node, pos, isFocused, matchesFilter, pulseTime);
        }
    }

    private static void DrawSingleNodeHalo(
        ICanvas canvas,
        StarChartNodeView node,
        Vector2 pos,
        bool isFocused,
        bool matchesFilter,
        float pulseTime)
    {
        float baseRadius = StarChartTheme.GetNodeRadius(node.NodeType);
        if (node.Sector.IsApex && !node.IsVisited)
        {
            DrawApexHalo(canvas, pos, baseRadius, pulseTime);
        }

        if (node.IsReachable)
        {
            DrawReachableHalo(canvas, pos, baseRadius, pulseTime);
        }

        if (isFocused)
        {
            Color focus = node.IsCurrent ? StarChartPalette.HaloCurrentFocus : StarChartPalette.HaloHoveredFocus;
            canvas.DrawArc(new CanvasArc(pos, baseRadius + 5f, 0f, Mathf.Tau, 40), focus, 2.0f, true);
            StarChartBeaconPainter.DrawCardinalTicks(canvas, pos, baseRadius + 2f, baseRadius + 9f, focus);
        }

        if (matchesFilter)
        {
            DrawFilterHalo(canvas, pos, baseRadius, pulseTime);
        }
    }

    private static void DrawApexHalo(ICanvas canvas, Vector2 pos, float baseRadius, float pulseTime)
    {
        float p = 0.5f + 0.5f * Mathf.Sin(pulseTime * 3.2f);
        canvas.DrawArc(
            new CanvasArc(pos, baseRadius + 6f + p * 3f, 0f, Mathf.Tau, 32),
            StarChartTheme.WithAlpha(StarChartPalette.HaloApexCrimson, 0.55f + 0.28f * p),
            2.1f,
            true);
    }

    private static void DrawReachableHalo(ICanvas canvas, Vector2 pos, float baseRadius, float pulseTime)
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(pulseTime * 2.8f);
        StarChartBeaconPainter.DrawArcRing(canvas, pos, baseRadius + 6.5f, pulseTime * 0.45f, 10, StarChartPalette.HaloReachableRing);
        canvas.DrawArc(
            new CanvasArc(pos, baseRadius + 8f + pulse * 4f, 0f, Mathf.Tau, 40),
            StarChartTheme.WithAlpha(StarChartPalette.HaloReachablePulse, 0.34f + 0.36f * (1f - pulse)),
            1.8f,
            true);
    }

    private static void DrawFilterHalo(ICanvas canvas, Vector2 pos, float baseRadius, float pulseTime)
    {
        float glow = 0.55f + 0.45f * Mathf.Sin(pulseTime * 4.0f);
        canvas.DrawArc(
            new CanvasArc(pos, baseRadius + 9.5f, 0f, Mathf.Tau, 40),
            StarChartTheme.WithAlpha(StarChartPalette.HaloFilterInner, 0.72f * glow),
            2.4f,
            true);
        canvas.DrawArc(
            new CanvasArc(pos, baseRadius + 13f, 0f, Mathf.Tau, 40),
            StarChartTheme.WithAlpha(StarChartPalette.HaloFilterOuter, 0.54f * glow),
            1.6f,
            true);
    }
}
