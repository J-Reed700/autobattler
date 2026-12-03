using System.Collections.Frozen;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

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

    /// <summary>The floor of the mid-act vault, whose role every act map fixes.</summary>
    public static int VaultFloor => ActMapLayout.MidActVaultFloor;

    /// <summary>The floor of the forge before the boss, whose role every act map fixes.</summary>
    public static int ForgeFloor => ActMapLayout.PreBossForgeFloor;

    /// <summary>The floor of the act's boss: the last of the act's floors.</summary>
    public static int BossFloor => ActMapLayout.BossFloor;

    public MapNodeSnapshot GetNode(MapNodeId id) =>
        _nodesById.TryGetValue(id, out MapNodeSnapshot? node)
            ? node
            : throw new KeyNotFoundException($"Map node '{id}' was not found in Act {ActNumber}.");

    public MapNodeSnapshot? TryGetNode(MapNodeId id) => _nodesById.GetValueOrDefault(id);
}
