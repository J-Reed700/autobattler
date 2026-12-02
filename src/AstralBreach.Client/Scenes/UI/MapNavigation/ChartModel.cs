using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What the star chart shows of the run's act map.</summary>
/// <param name="Map">The act map, whose lanes a hovered node's paths follow.</param>
/// <param name="ActNumber">The act, which themes the folio and the lanes.</param>
/// <param name="Nodes">A node of the chart per node of the map, in the map's order.</param>
/// <param name="Edges">A lane per link from a node to one it leads to, in the map's order.</param>
/// <param name="Floors">The floors the folio and the lanes mark.</param>
/// <param name="SeedHash">The run's seed, cut to a non-negative int, which places the folio's scattered marks.</param>
/// <param name="Pin">The commander's pin.</param>
internal sealed record ChartModel(
    ActMapSnapshot Map,
    int ActNumber,
    IReadOnlyList<ChartNodeModel> Nodes,
    IReadOnlyList<StarChartEdgeView> Edges,
    ChartFloors Floors,
    int SeedHash,
    ChartPin Pin);
