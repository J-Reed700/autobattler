using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The star chart under the header bar: the folio, the lanes between the sectors, the sector medallions and the
/// commander's pin, the sketch layer over them, and the legend and dossier docked at its foot. It lays them out afresh
/// whenever it is shown a chart or resized, and previews the paths of the medallion the pointer is on.
/// </summary>
internal sealed class ChartView
{
    // The area is too small to lay a chart out in below this, in either direction.
    private const float SmallestLayoutSide = 20f;

    // Where the commander's pin hangs above its sector, and above the embarkation point before the first jump.
    private static readonly Vector2 PinAboveSector = new(0f, 34f);
    private static readonly Vector2 PinAboveEmbarkation = new(0f, 16f);

    private readonly Control _area;
    private readonly StarChartFolioSurface _folio;
    private readonly StarChartLanesCanvas _lanes;
    private readonly StarChartCommanderPin _pin;
    private readonly StarChartSketchCanvas _sketch;
    private readonly StarChartDossierPanel _dossier;
    private readonly ChartMedallions _medallions;
    private readonly ChartFocus _focus = new();
    private ChartModel? _model;
    private IReadOnlyList<StarChartNodeView> _nodes = [];
    private Dictionary<MapNodeId, Vector2> _positions = [];
    private MapNodeId? _pinnedBossNodeId;

    /// <summary>Builds the chart, empty, under the header bar in <paramref name="column"/>; a click on a medallion calls <paramref name="select"/>.</summary>
    public ChartView(ArtLibrary art, VBoxContainer column, Action<MapNodeId> select, Action awakenActBoss)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(awakenActBoss);
        _area = new Control
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        _area.Resized += Relayout;
        _area.GuiInput += OnAreaInput;
        column.AddChild(_area);

        _folio = new StarChartFolioSurface();
        _area.AddChild(_folio);

        _lanes = new StarChartLanesCanvas();
        _lanes.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _area.AddChild(_lanes);

        var nodeLayer = new Control { MouseFilter = Control.MouseFilterEnum.Pass };
        nodeLayer.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _area.AddChild(nodeLayer);

        _pin = new StarChartCommanderPin(art);
        nodeLayer.AddChild(_pin);
        _medallions = new ChartMedallions(art, nodeLayer, select, PinBossDossier, Hover);

        _sketch = new StarChartSketchCanvas();
        _area.AddChild(_sketch);

        ChartDock.AttachLegend(art, _area, _sketch, Filter);
        _dossier = ChartDock.AttachDossier(art, _area, awakenActBoss);
    }

    /// <summary>The area the chart fills, which the toast banner is laid over.</summary>
    public Control Area => _area;

    /// <summary>Wipes the strokes the player sketched over the chart.</summary>
    public void ClearSketch() => _sketch.ClearStrokes();

    /// <summary>Shows <paramref name="chart"/>.</summary>
    public void Show(ChartModel chart)
    {
        ArgumentNullException.ThrowIfNull(chart);
        _model = chart;
        _nodes = [.. chart.Nodes.Select(ChartNodeViews.From)];
        _focus.EndPreview();
        _lanes.SetHoverPreview(null, [], []);
        _medallions.Show(_nodes);
        if (_focus.HasFilter)
        {
            _medallions.Refocus(_focus);
        }

        Relayout();
        StarChartNodeView? pinned = _pinnedBossNodeId is { } pinnedId
            ? _nodes.FirstOrDefault(node => node.Id == pinnedId)
            : null;
        if (pinned is null)
        {
            _pinnedBossNodeId = null;
        }

        _dossier.ShowNode(pinned);
    }

    private void Relayout()
    {
        if (_model is null)
        {
            return;
        }

        Vector2 size = _area.Size;
        if (size.X <= SmallestLayoutSide || size.Y <= SmallestLayoutSide)
        {
            return;
        }

        Place(_model, size);
    }

    private void Place(ChartModel chart, Vector2 size)
    {
        _positions = StarChartLayoutSolver.ComputePositions(_nodes, chart.Map.TotalFloors, chart.Map.LanesPerFloor, size);
        _medallions.Place(_positions);
        _folio.SetChartState(chart.ActNumber, chart.Map, chart.Floors.Current, chart.Floors.Reachable, chart.SeedHash);
        _sketch.SetBounds(StarChartLayoutSolver.GetFolioRect(size));
        _lanes.SetGraph(chart.ActNumber, chart.Floors.Current, _nodes, chart.Edges, _positions);
        _pin.UpdatePin(chart.Pin.Commander, PinAnchor(chart.Pin, size), chart.Pin.Cosmetics);
    }

    private Vector2 PinAnchor(ChartPin pin, Vector2 size) =>
        pin.Node is { } sector
            ? _positions[sector] - PinAboveSector
            : StarChartLayoutSolver.GetEmbarkationAnchor(size) - PinAboveEmbarkation;

    // The legend's pick: the lanes and the medallions stand the chosen sectors out.
    private void Filter(MapNodeType? type, bool hazard)
    {
        _focus.Filter(type, hazard);
        _lanes.SetFilterState(type, hazard);
        _medallions.Refocus(_focus);
    }

    // Clicking the Boss sanctum pins its dossier open so the player can reach the Awaken Boss button.
    private void PinBossDossier(MapNodeId bossNodeId)
    {
        _pinnedBossNodeId = bossNodeId;
        StarChartNodeView? boss = _nodes.FirstOrDefault(node => node.Id == bossNodeId);
        _dossier.ShowNode(boss);
    }

    // Clicking empty chart space unpins a pinned Boss dossier.
    private void OnAreaInput(InputEvent @event)
    {
        if (_pinnedBossNodeId.HasValue && @event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
        {
            _pinnedBossNodeId = null;
            _dossier.ShowNode(null);
        }
    }

    // The pointer entering a medallion previews the paths ahead of it; leaving ends the preview (keeping a pinned boss dossier open).
    private void Hover(StarChartNodeView? node)
    {
        if (node is null)
        {
            StarChartNodeView? pinned = _pinnedBossNodeId is { } pinnedId
                ? _nodes.FirstOrDefault(each => each.Id == pinnedId)
                : null;
            _dossier.ShowNode(pinned);
            _focus.EndPreview();
            _lanes.SetHoverPreview(null, [], []);
        }
        else
        {
            _dossier.ShowNode(node);
            ChartModel chart = _model ?? throw new InvalidOperationException("A medallion was hovered before the chart was shown.");
            ChartTrajectory paths = HoverTrajectory.From(chart.Map, node.Id, node.IsReachable);
            _focus.Preview(paths.Nodes);
            _lanes.SetHoverPreview(node.Id, paths.Nodes, paths.Lanes);
        }

        _medallions.Refocus(_focus);
    }
}
