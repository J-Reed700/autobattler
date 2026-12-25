using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Deterministic canvas layout solver placing expedition nodes inside the physical parchment folio
/// with organic constellation drift, Act-wide wave curvature, Embarkation/Boss reserves, and
/// multi-pass 2D separation so enlarged medallions never overlap.
/// </summary>
internal static class StarChartLayoutSolver
{
    public const int SectorSpanCount = 6;

    public static Rect2 GetFolioRect(Vector2 canvasSize)
    {
        float marginX = Math.Clamp(canvasSize.X * 0.022f, 20f, 34f);
        const float topM = 12f;
        const float bottomM = 14f;
        float w = Math.Max(80f, canvasSize.X - marginX * 2f);
        float h = Math.Max(80f, canvasSize.Y - topM - bottomM);
        return new Rect2(marginX, topM, w, h);
    }

    public static (float TopY, float UsableH) GetVerticalSpan(Vector2 canvasSize)
    {
        Rect2 folio = GetFolioRect(canvasSize);
        float topY = folio.Position.Y + 74f;
        float bottomY = folio.End.Y - 90f;
        return (topY, Math.Max(40f, bottomY - topY));
    }

    public static (float LeftPad, float UsableW) GetHorizontalSpan(Vector2 canvasSize)
    {
        Rect2 folio = GetFolioRect(canvasSize);
        float leftPad = folio.Position.X + Math.Clamp(folio.Size.X * 0.088f, 92f, 128f);
        float rightPad = Math.Clamp(folio.Size.X * 0.115f, 134f, 174f);
        float rightLimit = folio.End.X - rightPad;
        return (leftPad, Math.Max(120f, rightLimit - leftPad));
    }

    public static Vector2 GetEmbarkationAnchor(Vector2 canvasSize)
    {
        Rect2 folio = GetFolioRect(canvasSize);
        (float leftPad, _) = GetHorizontalSpan(canvasSize);
        float x = Math.Max(folio.Position.X + 46f, leftPad - 58f);
        return new Vector2(x, folio.Position.Y + folio.Size.Y * 0.50f);
    }

    public static float GetFloorX(int floor, int totalFloors, Vector2 canvasSize)
    {
        if (totalFloors <= 1)
        {
            return canvasSize.X * 0.5f;
        }

        (float leftPad, float usableW) = GetHorizontalSpan(canvasSize);
        return leftPad + (floor / (float)(totalFloors - 1)) * usableW;
    }

    public static Dictionary<MapNodeId, Vector2> ComputePositions(
        IReadOnlyList<StarChartNodeView> nodes,
        int totalFloors,
        int lanesPerFloor,
        Vector2 canvasSize)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentOutOfRangeException.ThrowIfNegative(totalFloors);
        ArgumentOutOfRangeException.ThrowIfNegative(lanesPerFloor);
        var result = new Dictionary<MapNodeId, Vector2>(nodes.Count);
        if (canvasSize.X <= 20f || canvasSize.Y <= 20f || nodes.Count == 0)
        {
            return result;
        }

        int safeFloors = Math.Max(1, totalFloors);
        int safeLanes = Math.Max(1, lanesPerFloor);
        (float leftPad, float usableW) = GetHorizontalSpan(canvasSize);
        (float topY, float usableH) = GetVerticalSpan(canvasSize);
        var bounds = new Rect2(leftPad, topY, usableW, usableH);

        Dictionary<int, List<StarChartNodeView>> byFloor = PopulateInitialPositions(nodes, safeFloors, safeLanes, bounds, result);
        RelaxAllPasses(nodes, byFloor, result, bounds);
        return result;
    }

    private static Dictionary<int, List<StarChartNodeView>> PopulateInitialPositions(
        IReadOnlyList<StarChartNodeView> nodes,
        int safeFloors,
        int safeLanes,
        Rect2 bounds,
        Dictionary<MapNodeId, Vector2> result)
    {
        var byFloor = new Dictionary<int, List<StarChartNodeView>>();
        for (int i = 0; i < nodes.Count; i++)
        {
            StarChartNodeView node = nodes[i];
            result[node.Id] = PlaceInitialNode(node, safeFloors, safeLanes, bounds);
            if (!byFloor.TryGetValue(node.Floor, out List<StarChartNodeView>? floorList))
            {
                floorList = [];
                byFloor[node.Floor] = floorList;
            }

            floorList.Add(node);
        }

        return byFloor;
    }

    private static Vector2 PlaceInitialNode(StarChartNodeView node, int totalFloors, int lanesPerFloor, Rect2 bounds)
    {
        float floorT = totalFloors <= 1 ? 0.5f : node.Floor / (float)(totalFloors - 1);
        float x = bounds.Position.X + floorT * bounds.Size.X;
        if (node.NodeType == MapNodeType.Boss || node.Floor == totalFloors - 1)
        {
            return new Vector2(x, bounds.Position.Y + bounds.Size.Y * 0.50f);
        }

        float floorStep = bounds.Size.X / Math.Max(1, totalFloors - 1);
        float laneStep = bounds.Size.Y / Math.Max(1, lanesPerFloor - 1);
        float wave = MathF.Sin(floorT * MathF.PI * 1.75f + 0.6f) * 14f;
        float driftX = Math.Clamp(node.JitterX * 0.65f + StarChartTrailMath.HashSigned((uint)node.Id.Value, 17u, shift: 15) * 0.45f, -1.0f, 1.0f);
        float driftY = Math.Clamp(node.JitterY * 0.65f + StarChartTrailMath.HashSigned((uint)node.Id.Value, 53u, shift: 15) * 0.45f, -1.0f, 1.0f);

        float laneT = lanesPerFloor <= 1 ? 0.5f : node.Lane / (float)(lanesPerFloor - 1);
        float baseY = bounds.Position.Y + laneT * bounds.Size.Y + wave;
        x = Math.Clamp(x + driftX * floorStep * 0.42f, bounds.Position.X - 6f, bounds.End.X - 18f);
        float y = Math.Clamp(baseY + driftY * laneStep * 0.44f, bounds.Position.Y, bounds.End.Y);
        return new Vector2(x, y);
    }

    private static void RelaxAllPasses(
        IReadOnlyList<StarChartNodeView> nodes,
        Dictionary<int, List<StarChartNodeView>> byFloor,
        Dictionary<MapNodeId, Vector2> positions,
        Rect2 bounds)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            RelaxFloorsVertically(byFloor, positions, bounds);
            RelaxPairwise2D(nodes, positions, bounds);
        }
    }

    private static void RelaxFloorsVertically(
        Dictionary<int, List<StarChartNodeView>> byFloor,
        Dictionary<MapNodeId, Vector2> positions,
        Rect2 bounds)
    {
        foreach (List<StarChartNodeView> floorNodes in byFloor.Values)
        {
            if (floorNodes.Count <= 1)
            {
                continue;
            }

            floorNodes.Sort((a, b) => positions[a.Id].Y.CompareTo(positions[b.Id].Y));
            float minGap = Math.Min(74f, bounds.Size.Y / Math.Max(1, floorNodes.Count - 1) * 0.90f);
            for (int i = 1; i < floorNodes.Count; i++)
            {
                Vector2 prev = positions[floorNodes[i - 1].Id];
                Vector2 curr = positions[floorNodes[i].Id];
                float gap = curr.Y - prev.Y;
                if (gap >= minGap)
                {
                    continue;
                }

                float push = (minGap - gap) * 0.5f;
                prev.Y = Math.Clamp(prev.Y - push, bounds.Position.Y, bounds.End.Y);
                curr.Y = Math.Clamp(curr.Y + push, bounds.Position.Y, bounds.End.Y);
                positions[floorNodes[i - 1].Id] = prev;
                positions[floorNodes[i].Id] = curr;
            }
        }
    }

    private static void RelaxPairwise2D(IReadOnlyList<StarChartNodeView> nodes, Dictionary<MapNodeId, Vector2> positions, Rect2 bounds)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            for (int j = i + 1; j < nodes.Count; j++)
            {
                ApplyPairSeparation(nodes[i], nodes[j], positions, bounds);
            }
        }
    }

    private static void ApplyPairSeparation(
        StarChartNodeView a,
        StarChartNodeView b,
        Dictionary<MapNodeId, Vector2> positions,
        Rect2 bounds)
    {
        Vector2 pa = positions[a.Id];
        Vector2 pb = positions[b.Id];
        Vector2 delta = pb - pa;
        float dist = delta.Length();
        bool hasBoss = a.NodeType == MapNodeType.Boss || b.NodeType == MapNodeType.Boss;
        float minDist = hasBoss ? 104f : 66f;
        if (dist >= minDist)
        {
            return;
        }

        Vector2 dir = dist > 0.01f ? delta / dist : new Vector2(0f, 1f);
        float push = (minDist - dist) * 0.5f;
        if (a.NodeType != MapNodeType.Boss)
        {
            positions[a.Id] = ClampInside(pa - dir * push, bounds);
        }

        if (b.NodeType != MapNodeType.Boss)
        {
            positions[b.Id] = ClampInside(pb + dir * push, bounds);
        }
    }

    private static Vector2 ClampInside(Vector2 pos, Rect2 bounds) =>
        new(Math.Clamp(pos.X, bounds.Position.X - 6f, bounds.End.X - 8f), Math.Clamp(pos.Y, bounds.Position.Y, bounds.End.Y));
}
