using System.Collections.Frozen;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>The current act's map: its nodes, laid out on floors and lanes, and the route the run has taken through it.</summary>
public sealed record ActMapSnapshot(
    int ActNumber,
    int TotalFloors,
    int LanesPerFloor,
    IReadOnlyList<MapNodeSnapshot> Nodes,
    MapNodeId BossNodeId,
    MapRouteSnapshot Route)
{
    private readonly FrozenDictionary<MapNodeId, MapNodeSnapshot> _nodesById = Nodes.ToFrozenDictionary(n => n.Id);

    public MapNodeSnapshot GetNode(MapNodeId id) =>
        _nodesById.TryGetValue(id, out MapNodeSnapshot? node)
            ? node
            : throw new KeyNotFoundException($"Map node '{id}' was not found in Act {ActNumber}.");

    public MapNodeSnapshot? TryGetNode(MapNodeId id) => _nodesById.GetValueOrDefault(id);
}
