using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Which medallions stand out: while a node is hovered, those on its paths; otherwise, while the legend filters the
/// chart, those of the node type it picks or, for its hazard filter, those in a modified sector.
/// </summary>
internal sealed class ChartFocus
{
    private MapNodeType? _filterType;
    private bool _filterHazard;
    private IReadOnlySet<MapNodeId> _preview = new HashSet<MapNodeId>();

    /// <summary>Whether the legend is currently filtering the chart by type or hazard.</summary>
    public bool HasFilter => _filterType.HasValue || _filterHazard;

    /// <summary>Filters the chart by the legend's pick: a node type, modified sectors, both, or (null and false) neither.</summary>
    public void Filter(MapNodeType? type, bool hazard)
    {
        _filterType = type;
        _filterHazard = hazard;
    }

    /// <summary>Previews the paths of a hovered node, which reach <paramref name="nodes"/>.</summary>
    public void Preview(IReadOnlySet<MapNodeId> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        _preview = nodes;
    }

    /// <summary>Ends the hovered node's preview.</summary>
    public void EndPreview() => _preview = new HashSet<MapNodeId>();

    /// <summary>How the medallion of the node <paramref name="id"/>, of <paramref name="type"/> in a sector of <paramref name="modifier"/>, stands out.</summary>
    public MedallionFocus For(MapNodeId id, MapNodeType type, SectorModifier modifier)
    {
        bool hasHover = _preview.Count > 0;
        bool hasFilter = _filterType.HasValue || _filterHazard;
        bool matchesFilter = (_filterType.HasValue && type == _filterType.Value) || (_filterHazard && modifier != SectorModifier.None);
        bool dimmed = (hasHover && !_preview.Contains(id)) || (!hasHover && hasFilter && !matchesFilter);
        return new MedallionFocus(dimmed, Spotlighted: hasFilter && matchesFilter);
    }
}
