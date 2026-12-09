using System.Collections.Frozen;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The current act's map: its nodes, Domain-owned floor layout, the route the run has taken through it, and the pact
/// that awakens its boss.
/// </summary>
public sealed record ActMapSnapshot(
    int ActNumber,
    ActMapLayoutSnapshot Layout,
    IReadOnlyList<MapNodeSnapshot> Nodes,
    MapNodeId BossNodeId,
    MapRouteSnapshot Route,
    BossPactSnapshot BossPact)
{
    private readonly FrozenDictionary<MapNodeId, MapNodeSnapshot> _nodesById = Nodes.ToFrozenDictionary(n => n.Id);

    public int TotalFloors => Layout.TotalFloors;

    public int LanesPerFloor => Layout.LanesPerFloor;

    public int BossFloor => Layout.BossFloor;

    public int? VaultFloor => Layout.VaultFloor;

    public int? ForgeFloor => Layout.ForgeFloor;

    public MapNodeSnapshot GetNode(MapNodeId id) =>
        _nodesById.TryGetValue(id, out MapNodeSnapshot? node)
            ? node
            : throw new KeyNotFoundException($"Map node '{id}' was not found in Act {ActNumber}.");

    public MapNodeSnapshot? TryGetNode(MapNodeId id) => _nodesById.GetValueOrDefault(id);
}
