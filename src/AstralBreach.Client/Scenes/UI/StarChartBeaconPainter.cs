using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Paints the Embarkation Compass Seal and Boss Sanctum Seal beacons on the star-chart lanes canvas,
/// plus shared compass arc-ring and cardinal-tick primitives.
/// </summary>
internal static class StarChartBeaconPainter
{
    public static void DrawEmbarkationGate(ICanvas canvas, Vector2 canvasSize, Color ink, Font font)
    {
        Vector2 origin = StarChartLayoutSolver.GetEmbarkationAnchor(canvasSize);
        canvas.DrawArc(new CanvasArc(origin, 22f, 0f, Mathf.Tau, 32), StarChartTheme.WithAlpha(ink, 0.42f), 1.4f, true);
        canvas.DrawArc(new CanvasArc(origin, 16f, 0f, Mathf.Tau, 28), StarChartPalette.EmbarkBrassRing, 1.3f, true);
        DrawCardinalTicks(canvas, origin, 22f, 28f, StarChartTheme.WithAlpha(ink, 0.48f));
        canvas.DrawString(font, origin + new Vector2(-36f, 34f), "EMBARK", HorizontalAlignment.Center, 72f, 9, StarChartTheme.WithAlpha(ink, 0.72f));
    }

    public static void DrawEmbarkationEdges(
        ICanvas canvas,
        Vector2 origin,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyDictionary<MapNodeId, Vector2> positions,
        MapNodeId? hoveredStartNode,
        float pulseTime)
    {
        bool hasHover = hoveredStartNode.HasValue;
        for (int i = 0; i < nodes.Count; i++)
        {
            StarChartNodeView node = nodes[i];
            if (node.Floor == 0 && node.IsReachable && positions.TryGetValue(node.Id, out Vector2 to))
            {
                bool focus = !hasHover || hoveredStartNode == node.Id;
                StarChartTrailPainter.DrawReachableEdge(canvas, origin, to, !focus, seed: (uint)node.Id.Value.GetHashCode(), pulseTime);
            }
        }
    }

    public static void DrawBossSanctum(
        ICanvas canvas,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyDictionary<MapNodeId, Vector2> positions,
        float pulseTime)
    {
        StarChartNodeView? boss = nodes.FirstOrDefault(static n => n.NodeType == MapNodeType.Boss);
        if (boss is null || !positions.TryGetValue(boss.Id, out Vector2 center))
        {
            return;
        }

        Color crimson = StarChartPalette.BossSanctumCrimson;
        for (int r = 0; r < 3; r++)
        {
            canvas.DrawCircle(center, 66f + r * 20f, StarChartTheme.WithAlpha(crimson, 0.08f - r * 0.02f), true, -1f, true);
        }

        float spin = pulseTime * 0.16f;
        DrawArcRing(canvas, center, 68f, spin, 8, StarChartPalette.BossSanctumBrassRing);
        DrawArcRing(canvas, center, 86f, -spin * 0.7f, 12, StarChartTheme.WithAlpha(crimson, 0.42f));
        DrawCardinalTicks(canvas, center, 66f, 92f, StarChartTheme.WithAlpha(crimson, 0.46f));
    }

    public static void DrawArcRing(ICanvas canvas, Vector2 center, float radius, float rot, int segments, Color color)
    {
        float step = Mathf.Tau / segments;
        for (int i = 0; i < segments; i += 2)
        {
            canvas.DrawArc(new CanvasArc(center, radius, rot + i * step + 0.06f, rot + (i + 1) * step - 0.06f, 14), color, 1.5f, true);
        }
    }

    public static void DrawCardinalTicks(ICanvas canvas, Vector2 center, float innerR, float outerR, Color col)
    {
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Pi * 0.5f;
            Vector2 dir = new(Mathf.Cos(a), Mathf.Sin(a));
            canvas.DrawLine(center + dir * innerR, center + dir * outerR, col, 1.4f, true);
        }
    }
}
