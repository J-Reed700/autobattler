using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Hand-inked trail &amp; beacon canvas over the parchment folio: coordinates beacon, trail, shadow, and halo painters.
/// </summary>
internal sealed partial class StarChartLanesCanvas : Control
{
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
        int currentFloor,
        IReadOnlyList<StarChartNodeView> nodes,
        IReadOnlyList<StarChartEdgeView> edges,
        Dictionary<MapNodeId, Vector2> positions)
    {
        _actNumber = actNumber;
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
        if (_hoveredNodeId is null && _previewNodes.Count == 0 && _previewEdges.Count == 0
            && hoveredNodeId is null && previewNodes.Count == 0 && previewEdges.Count == 0)
        {
            return;
        }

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

        Color ink = StarChartTheme.GetFolioInkColor(_actNumber);
        bool hasHover = _hoveredNodeId.HasValue && _previewNodes.Count > 0;

        StarChartBeaconPainter.DrawEmbarkationGate(_canvas, Size, ink, ClientFonts.MonoBoldFont);
        if (_currentFloor < 0)
        {
            MapNodeId? focusedStart = hasHover ? _hoveredNodeId : null;
            StarChartBeaconPainter.DrawEmbarkationEdges(
                _canvas,
                StarChartLayoutSolver.GetEmbarkationAnchor(Size),
                _nodes,
                _positions,
                focusedStart,
                _pulseTime);
        }

        StarChartBeaconPainter.DrawBossSanctum(_canvas, _nodes, _positions, _pulseTime);
        StarChartTrailPainter.DrawAllEdges(_canvas, ink, _edges, _positions, hasHover ? _previewEdges : null, _pulseTime);
        StarChartHaloPainter.DrawNodeShadows(_canvas, ink, _nodes, _positions);
        StarChartHaloPainter.DrawNodeHalos(_canvas, _nodes, _positions, _hoveredNodeId, (_filterType, _filterHazard), _pulseTime);
    }
}
