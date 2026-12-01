using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Hand-inked trail &amp; beacon canvas over the parchment folio: draws the Embarkation Compass Seal,
/// Boss Sanctum Seal rings, bowed Cubic Bezier cartographer trails with footsteps &amp; ink dots,
/// grounded medallion drop-shadows, and animated compass/spotlight halos.
/// </summary>
internal sealed partial class StarChartLanesCanvas : Control
{
    private const float DashLengthPx = 7.5f;
    private const float GapLengthPx = 7.0f;

    private ICanvas _canvas;

    private IReadOnlyList<StarChartNodeView> _nodes = [];
    private IReadOnlyList<StarChartEdgeView> _edges = [];
    private Dictionary<MapNodeId, Vector2> _positions = [];
    private HashSet<MapNodeId> _previewNodes = [];
    private HashSet<(MapNodeId From, MapNodeId To)> _previewEdges = [];
    private MapNodeId? _hoveredNodeId;
    private MapNodeType? _filterType;
    private bool _filterHazard;
    private int _actNumber = 1;
    private int _totalFloors = 12;
    private int _currentFloor = -1;
    private float _pulseTime;

    public StarChartLanesCanvas()
    {
        _canvas = new ItemCanvas(this);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>
    /// Makes the lanes draw through <paramref name="canvas"/> instead of straight onto itself: the act map golden's,
    /// which records each call before passing it on.
    /// </summary>
    internal void DrawOn(ICanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _canvas = canvas;
    }

    public void SetGraph(
        int actNumber,
        int totalFloors,
        int currentFloor,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyList<StarChartEdgeView> edges,
        Dictionary<MapNodeId, Vector2> positions,
        HashSet<int> reachableFloors)
    {
        _ = reachableFloors;
        _actNumber = actNumber;
        _totalFloors = Math.Max(1, totalFloors);
        _currentFloor = currentFloor;
        _nodes = nodes;
        _edges = edges;
        _positions = positions;
        QueueRedraw();
    }

    public void SetHoverPreview(
        MapNodeId? hoveredNodeId,
        HashSet<MapNodeId> previewNodes,
        HashSet<(MapNodeId From, MapNodeId To)> previewEdges)
    {
        _hoveredNodeId = hoveredNodeId;
        _previewNodes = previewNodes;
        _previewEdges = previewEdges;
        QueueRedraw();
    }

    public void SetFilterState(MapNodeType? filterType, bool filterHazard)
    {
        _filterType = filterType;
        _filterHazard = filterHazard;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || _nodes.Count == 0)
        {
            return;
        }

        _pulseTime += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_nodes.Count == 0 || Size.X <= 20f || Size.Y <= 20f)
        {
            return;
        }

        Font font = ClientFonts.MonoBoldFont ?? GetThemeDefaultFont();
        DrawEmbarkationGate(font);
        DrawBossSanctum();
        DrawAllEdges();
        DrawNodeShadows();
        DrawNodeHalos();
    }

    private void DrawEmbarkationGate(Font font)
    {
        Vector2 origin = StarChartLayoutSolver.GetEmbarkationAnchor(Size);
        Color ink = StarChartTheme.GetFolioInkColor(_actNumber);
        Color brass = new(0.76f, 0.54f, 0.14f, 0.85f);

        _canvas.DrawArc(new CanvasArc(origin, 22f, 0f, Mathf.Tau, 32), new Color(ink.R, ink.G, ink.B, 0.42f), 1.4f, true);
        _canvas.DrawArc(new CanvasArc(origin, 16f, 0f, Mathf.Tau, 28), brass, 1.3f, true);
        DrawCardinalTicks(origin, 22f, 28f, new Color(ink.R, ink.G, ink.B, 0.48f));
        _canvas.DrawString(font, origin + new Vector2(-36f, 34f), "EMBARK", HorizontalAlignment.Center, 72f, 9, new Color(ink.R, ink.G, ink.B, 0.72f));

        if (_currentFloor >= 0)
        {
            return;
        }

        bool hasHover = _hoveredNodeId.HasValue && _previewNodes.Count > 0;
        for (int i = 0; i < _nodes.Count; i++)
        {
            StarChartNodeView node = _nodes[i];
            if (node.Floor == 0 && node.IsReachable && _positions.TryGetValue(node.Id, out Vector2 to))
            {
                bool focus = !hasHover || _hoveredNodeId == node.Id;
                DrawReachableEdge(origin, to, !focus, seed: (uint)node.Id.Value.GetHashCode());
            }
        }
    }

    private void DrawBossSanctum()
    {
        StarChartNodeView? boss = _nodes.FirstOrDefault(static n => n.NodeType == MapNodeType.Boss);
        if (boss is null || !_positions.TryGetValue(boss.Id, out Vector2 center))
        {
            return;
        }

        Color crimson = new(0.66f, 0.14f, 0.16f, 1.0f);
        for (int r = 0; r < 3; r++)
        {
            _canvas.DrawCircle(center, 66f + r * 20f, new Color(crimson.R, crimson.G, crimson.B, 0.08f - r * 0.02f), true, -1f, true);
        }

        float spin = _pulseTime * 0.16f;
        DrawArcRing(center, 68f, spin, 8, new Color(0.76f, 0.54f, 0.16f, 0.52f));
        DrawArcRing(center, 86f, -spin * 0.7f, 12, new Color(crimson.R, crimson.G, crimson.B, 0.42f));
        DrawCardinalTicks(center, 66f, 92f, new Color(crimson.R, crimson.G, crimson.B, 0.46f));
    }

    private void DrawArcRing(Vector2 center, float radius, float rot, int segments, Color color)
    {
        float step = Mathf.Tau / segments;
        for (int i = 0; i < segments; i += 2)
        {
            _canvas.DrawArc(new CanvasArc(center, radius, rot + i * step + 0.06f, rot + (i + 1) * step - 0.06f, 14), color, 1.5f, true);
        }
    }

    private void DrawCardinalTicks(Vector2 center, float innerR, float outerR, Color col)
    {
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Pi * 0.5f;
            Vector2 dir = new(Mathf.Cos(a), Mathf.Sin(a));
            _canvas.DrawLine(center + dir * innerR, center + dir * outerR, col, 1.4f, true);
        }
    }

    private void DrawAllEdges()
    {
        bool hasHover = _hoveredNodeId.HasValue && _previewNodes.Count > 0;
        Color ink = StarChartTheme.GetFolioInkColor(_actNumber);
        for (int i = 0; i < _edges.Count; i++)
        {
            StarChartEdgeView edge = _edges[i];
            if (!_positions.TryGetValue(edge.FromId, out Vector2 from) ||
                !_positions.TryGetValue(edge.ToId, out Vector2 to))
            {
                continue;
            }

            uint seed = unchecked((uint)edge.FromId.Value.GetHashCode() * 397u ^ (uint)edge.ToId.Value.GetHashCode());
            DrawSingleEdge(edge, from, to, hasHover, ink, seed);
        }
    }

    private void DrawSingleEdge(StarChartEdgeView edge, Vector2 from, Vector2 to, bool hasHover, Color ink, uint seed)
    {
        if (hasHover && _previewEdges.Contains((edge.FromId, edge.ToId)))
        {
            DrawPreviewEdge(edge, from, to, seed);
            return;
        }

        if (edge.IsTraversed)
        {
            DrawTraversedEdge(from, to, hasHover, seed);
            return;
        }

        if (edge.IsImmediateReachable)
        {
            DrawReachableEdge(from, to, hasHover, seed);
            return;
        }

        if (edge.IsInLiveSubgraph)
        {
            float alpha = hasHover ? 0.25f : 0.78f;
            DrawHandInkedFootsteps(from, to, new Color(ink.R, ink.G, ink.B, alpha), seed);
            return;
        }

        DrawSolidCurve(from, to, new Color(ink.R, ink.G, ink.B, hasHover ? 0.10f : 0.20f), 1.2f, seed);
    }

    private void DrawTraversedEdge(Vector2 from, Vector2 to, bool hasHover, uint seed)
    {
        float a = hasHover ? 0.45f : 0.92f;
        DrawSolidCurve(from, to, new Color(0.54f, 0.12f, 0.12f, 0.24f * a), 5.0f, seed);
        DrawSolidCurve(from, to, new Color(0.56f, 0.11f, 0.11f, a), 2.5f, seed);
        (Vector2 c1, Vector2 c2) = StarChartTrailMath.GetBezierControls(from, to, seed);
        Color brass = new(0.84f, 0.62f, 0.20f, a);
        _canvas.DrawCircle(StarChartTrailMath.EvalBezier(from, c1, c2, to, 0.34f), 2.4f, brass, true, -1f, true);
        _canvas.DrawCircle(StarChartTrailMath.EvalBezier(from, c1, c2, to, 0.66f), 2.4f, brass, true, -1f, true);
    }

    private void DrawPreviewEdge(StarChartEdgeView edge, Vector2 from, Vector2 to, uint seed)
    {
        Color gold = new(0.88f, 0.60f, 0.14f, 0.38f);
        Color crimsonGold = new(0.76f, 0.20f, 0.12f, 0.96f);
        DrawSolidCurve(from, to, gold, 5.8f, seed);
        DrawSolidCurve(from, to, crimsonGold, 2.6f, seed);
        if (edge.IsImmediateReachable)
        {
            DrawWarpMotes(from, to, new Color(1.0f, 0.88f, 0.56f, 1.0f), seed);
        }
    }

    private void DrawReachableEdge(Vector2 from, Vector2 to, bool dimmed, uint seed)
    {
        float alpha = dimmed ? 0.42f : 1.0f;
        DrawSolidCurve(from, to, new Color(0.86f, 0.60f, 0.14f, 0.36f * alpha), 6.2f, seed);
        DrawSolidCurve(from, to, new Color(0.74f, 0.46f, 0.08f, 0.96f * alpha), 2.5f, seed);
        if (!dimmed)
        {
            DrawWarpMotes(from, to, new Color(1.0f, 0.85f, 0.42f, 1.0f), seed);
        }
    }

    private void DrawNodeShadows()
    {
        Color ink = StarChartTheme.GetFolioInkColor(_actNumber);
        for (int i = 0; i < _nodes.Count; i++)
        {
            StarChartNodeView node = _nodes[i];
            if (!_positions.TryGetValue(node.Id, out Vector2 pos))
            {
                continue;
            }

            float r = GetNodeBaseRadius(node.NodeType);
            Vector2 off = pos + new Vector2(2.0f, 4.0f);
            _canvas.DrawCircle(off, r + 3.5f, new Color(ink.R, ink.G, ink.B, 0.22f), true, -1f, true);
            _canvas.DrawCircle(off, r + 1.0f, new Color(ink.R, ink.G, ink.B, 0.30f), true, -1f, true);
        }
    }

    private void DrawNodeHalos()
    {
        for (int i = 0; i < _nodes.Count; i++)
        {
            StarChartNodeView node = _nodes[i];
            if (!_positions.TryGetValue(node.Id, out Vector2 pos))
            {
                continue;
            }

            DrawSingleNodeHalo(node, pos, GetNodeBaseRadius(node.NodeType));
        }
    }

    private void DrawSingleNodeHalo(StarChartNodeView node, Vector2 pos, float baseRadius)
    {
        if (node.Modifier == SectorModifier.Overclocked && !node.IsVisited)
        {
            float p = 0.5f + 0.5f * Mathf.Sin(_pulseTime * 3.2f);
            _canvas.DrawArc(new CanvasArc(pos, baseRadius + 6f + p * 3f, 0f, Mathf.Tau, 32), new Color(0.76f, 0.16f, 0.16f, 0.55f + 0.28f * p), 2.1f, true);
        }

        if (node.IsReachable)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(_pulseTime * 2.8f);
            DrawArcRing(pos, baseRadius + 6.5f, _pulseTime * 0.45f, 10, new Color(0.78f, 0.22f, 0.12f, 0.85f));
            _canvas.DrawArc(new CanvasArc(pos, baseRadius + 8f + pulse * 4f, 0f, Mathf.Tau, 40), new Color(0.86f, 0.62f, 0.16f, 0.34f + 0.36f * (1f - pulse)), 1.8f, true);
        }

        if (node.IsCurrent || _hoveredNodeId == node.Id)
        {
            Color focus = node.IsCurrent ? new Color(0.68f, 0.14f, 0.14f, 0.90f) : new Color(0.24f, 0.18f, 0.12f, 0.85f);
            _canvas.DrawArc(new CanvasArc(pos, baseRadius + 5f, 0f, Mathf.Tau, 40), focus, 2.0f, true);
            DrawCardinalTicks(pos, baseRadius + 2f, baseRadius + 9f, focus);
        }

        if (MatchesFilter(node))
        {
            float glow = 0.55f + 0.45f * Mathf.Sin(_pulseTime * 4.0f);
            _canvas.DrawArc(new CanvasArc(pos, baseRadius + 9.5f, 0f, Mathf.Tau, 40), new Color(0.92f, 0.68f, 0.18f, 0.72f * glow), 2.4f, true);
            _canvas.DrawArc(new CanvasArc(pos, baseRadius + 13f, 0f, Mathf.Tau, 40), new Color(0.74f, 0.22f, 0.14f, 0.54f * glow), 1.6f, true);
        }
    }

    private bool MatchesFilter(StarChartNodeView node) =>
        (_filterType.HasValue && node.NodeType == _filterType.Value)
        || (_filterHazard && node.Modifier != SectorModifier.None);

    private static float GetNodeBaseRadius(MapNodeType type) => type switch
    {
        MapNodeType.Boss => 57f,
        MapNodeType.Elite => 32f,
        _ => 27f
    };

    private void DrawSolidCurve(Vector2 from, Vector2 to, Color color, float width, uint seed)
    {
        _canvas.DrawPolyline(StarChartTrailMath.SampleBezier(from, to, seed), color, width, true);
    }

    private void DrawHandInkedFootsteps(Vector2 from, Vector2 to, Color color, uint seed)
    {
        Vector2[] pts = StarChartTrailMath.SampleBezier(from, to, seed);
        float pattern = DashLengthPx + GapLengthPx;
        float dist = 0f;
        int segIdx = 0;

        for (int i = 0; i < pts.Length - 1; i++)
        {
            dist = DrawFootstepSegment(pts[i], pts[i + 1], dist, pattern, color, seed, ref segIdx);
        }
    }

    private float DrawFootstepSegment(Vector2 a, Vector2 b, float dist, float pattern, Color color, uint seed, ref int segIdx)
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
                float jit = StarChartTrailMath.HashSigned(seed, (uint)segIdx++) * 0.85f;
                Vector2 p0 = a.Lerp(b, local / segLen) + perp * jit;
                Vector2 p1 = a.Lerp(b, (local + step) / segLen) + perp * jit;
                if (segIdx % 3 == 0)
                {
                    _canvas.DrawCircle(p0.Lerp(p1, 0.5f), 1.8f, color, true, -1f, true);
                }
                else
                {
                    _canvas.DrawLine(p0, p1, color, 2.1f, true);
                }
            }

            local += Math.Max(0.5f, step);
        }

        return dist + segLen;
    }

    private void DrawWarpMotes(Vector2 from, Vector2 to, Color baseColor, uint seed)
    {
        (Vector2 c1, Vector2 c2) = StarChartTrailMath.GetBezierControls(from, to, seed);
        for (int m = 0; m < 3; m++)
        {
            float t = (_pulseTime * 0.42f + m * 0.333f) % 1.0f;
            Vector2 p = StarChartTrailMath.EvalBezier(from, c1, c2, to, t);
            float env = Mathf.Sin(t * Mathf.Pi);
            _canvas.DrawCircle(p, 4.6f, new Color(baseColor.R, baseColor.G, baseColor.B, 0.28f * env), true, -1f, true);
            _canvas.DrawCircle(p, 2.3f, new Color(baseColor.R, baseColor.G, baseColor.B, 0.94f * env), true, -1f, true);
        }
    }
}
