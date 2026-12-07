using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The chart's node medallions, on the layer they share with the commander's pin: one per node, built afresh each time
/// the chart is shown, clicked to select its node and hovered to preview it.
/// </summary>
internal sealed class ChartMedallions
{
    private readonly ArtLibrary _art;
    private readonly Control _layer;
    private readonly Action<MapNodeId> _select;
    private readonly Action<MapNodeId> _pinBossDossier;
    private readonly Action<StarChartNodeView?> _hover;
    private readonly List<StarChartNodeWidget> _medallions = [];

    /// <summary>
    /// Keeps the medallions on <paramref name="layer"/>: a click selects a medallion's node through
    /// <paramref name="select"/>, clicking the Boss sanctum pins its dossier through <paramref name="pinBossDossier"/>,
    /// and <paramref name="hover"/> hears of the node the pointer enters, or (with null) leaves.
    /// </summary>
    public ChartMedallions(
        ArtLibrary art,
        Control layer,
        Action<MapNodeId> select,
        Action<MapNodeId> pinBossDossier,
        Action<StarChartNodeView?> hover)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(pinBossDossier);
        ArgumentNullException.ThrowIfNull(hover);
        _layer = layer;
        _select = select;
        _pinBossDossier = pinBossDossier;
        _hover = hover;
    }

    /// <summary>Replaces the medallions with one per node of <paramref name="nodes"/>, after the pin.</summary>
    public void Show(IReadOnlyList<StarChartNodeView> nodes)
    {
        // A hovered medallion taken out of the tree reports the pointer leaving it, while the old medallions are still kept.
        for (int i = 0; i < _medallions.Count; i++)
        {
            StarChartNodeWidget existing = _medallions[i];
            existing.Clicked -= _select;
            existing.BossDossierPinned -= _pinBossDossier;
            existing.HoveredChanged -= _hover;
            _layer.RemoveChild(existing);
            existing.QueueFree();
        }

        _medallions.Clear();
        foreach (StarChartNodeView node in nodes)
        {
            var medallion = new StarChartNodeWidget(_art, node);
            medallion.Clicked += _select;
            medallion.BossDossierPinned += _pinBossDossier;
            medallion.HoveredChanged += _hover;
            _layer.AddChild(medallion);
            _medallions.Add(medallion);
        }
    }

    /// <summary>Centers each medallion on its node's place in <paramref name="positions"/>.</summary>
    public void Place(IReadOnlyDictionary<MapNodeId, Vector2> positions)
    {
        foreach (StarChartNodeWidget medallion in _medallions)
        {
            medallion.SetCenterPosition(positions[medallion.NodeId]);
        }
    }

    /// <summary>Dims or spotlights each medallion as <paramref name="focus"/> says.</summary>
    public void Refocus(ChartFocus focus)
    {
        foreach (StarChartNodeWidget medallion in _medallions)
        {
            StarChartNodeView node = medallion.NodeView;
            MedallionFocus standout = focus.For(node.Id, node.NodeType, node.Modifier);
            medallion.SetVisualFocus(standout.Dimmed, standout.Spotlighted);
        }
    }
}
