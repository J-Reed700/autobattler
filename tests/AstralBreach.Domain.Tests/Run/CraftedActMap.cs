using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// A hand-built act map that keeps every map rule: lanes 0 to 2 on floors 0 to 10, each node leading straight down its
/// lane and floor 10 leading to the boss in lane 2 of floor 11. Each edit returns a copy, so a test breaks one rule at a
/// time. A node keeps the id of the place it was built at, whatever an edit moves it to.
/// </summary>
internal sealed class CraftedActMap
{
    public const int Lanes = 3;

    public static readonly EncounterDefId SkirmishEncounter = new("skirmish_1");
    public static readonly EncounterDefId EliteEncounter = new("elite_1");
    public static readonly EncounterDefId BossEncounter = new("boss_1");
    public static readonly AnomalyEventDefId ShrineEvent = new("anomaly_1");

    private const int BossLane = 2;
    private const int ApexFloor = 9;
    private const int ApexLane = 0;

    private static readonly ImmutableArray<ImmutableArray<MapNodeType>> Types =
    [
        [MapNodeType.Skirmish, MapNodeType.Skirmish, MapNodeType.Skirmish],  // 0
        [MapNodeType.Skirmish, MapNodeType.AnomalyShrine, MapNodeType.Skirmish],  // 1
        [MapNodeType.VoidMarket, MapNodeType.Skirmish, MapNodeType.ForgeCamp],  // 2
        [MapNodeType.Skirmish, MapNodeType.Elite, MapNodeType.Skirmish],  // 3
        [MapNodeType.ForgeCamp, MapNodeType.VoidMarket, MapNodeType.ArmoryRelay],  // 4
        [MapNodeType.Skirmish, MapNodeType.Skirmish, MapNodeType.AnomalyShrine],  // 5
        [MapNodeType.TreasureVault, MapNodeType.TreasureVault, MapNodeType.TreasureVault],  // 6
        [MapNodeType.ArmoryRelay, MapNodeType.Elite, MapNodeType.Skirmish],  // 7
        [MapNodeType.Skirmish, MapNodeType.AnomalyShrine, MapNodeType.Elite],  // 8
        [MapNodeType.Elite, MapNodeType.Skirmish, MapNodeType.Skirmish],  // 9
        [MapNodeType.ForgeCamp, MapNodeType.ForgeCamp, MapNodeType.ForgeCamp]  // 10
    ];

    private readonly ImmutableList<MapNode> _nodes;

    private CraftedActMap(ImmutableList<MapNode> nodes) => _nodes = nodes;

    public static MapNodeId BossId => NodeId(ActMapGenerator.BossFloor, BossLane);

    /// <summary>The map as built, every node in floor then lane order and the boss last.</summary>
    public static CraftedActMap Standard()
    {
        ImmutableList<MapNode>.Builder nodes = ImmutableList.CreateBuilder<MapNode>();
        for (int floor = 0; floor <= ActMapGenerator.PreBossForgeFloor; floor++)
        {
            for (int lane = 0; lane < Lanes; lane++)
            {
                MapNodeId next = floor < ActMapGenerator.PreBossForgeFloor ? NodeId(floor + 1, lane) : BossId;
                nodes.Add(Node(floor, lane, Types[floor][lane], [next]));
            }
        }

        nodes.Add(new MapNode(BossId, new MapNodePlacement(ActMapGenerator.BossFloor, BossLane), MapNodeType.Boss, BossEncounter, null, []));
        return new CraftedActMap(nodes.ToImmutable());
    }

    /// <summary>The boss is the one node of its floor, so any lane names it.</summary>
    public static MapNodeId NodeId(int floor, int lane) =>
        floor == ActMapGenerator.BossFloor ? new MapNodeId((ActMapGenerator.BossFloor * Lanes) + 1) : new MapNodeId((floor * Lanes) + lane + 1);

    /// <summary>The node built at a place, holding what a node of <paramref name="type"/> holds there.</summary>
    public static MapNode Node(int floor, int lane, MapNodeType type, IReadOnlyList<MapNodeId> next)
    {
        EncounterDefId? encounter = type switch
        {
            MapNodeType.Skirmish => SkirmishEncounter,
            MapNodeType.Elite => EliteEncounter,
            _ => null
        };
        AnomalyEventDefId? anomalyEvent = type == MapNodeType.AnomalyShrine ? ShrineEvent : null;
        SectorModifier modifier = (floor, lane, type) == (ApexFloor, ApexLane, MapNodeType.Elite) ? SectorModifier.Overclocked : SectorModifier.None;
        return new MapNode(NodeId(floor, lane), new MapNodePlacement(floor, lane), type, encounter, anomalyEvent, next, modifier);
    }

    /// <summary>The node at a place rebuilt as a <paramref name="type"/> node, keeping its links.</summary>
    public CraftedActMap WithType(int floor, int lane, MapNodeType type) =>
        With(floor, lane, node => Node(floor, lane, type, node.NextNodeIds));

    public CraftedActMap WithNext(int floor, int lane, params MapNodeId[] next) =>
        With(floor, lane, node => node with { NextNodeIds = next });

    public CraftedActMap With(int floor, int lane, Func<MapNode, MapNode> change)
    {
        MapNodeId id = NodeId(floor, lane);
        int index = _nodes.FindIndex(node => node.Id == id);
        return new CraftedActMap(_nodes.SetItem(index, change(_nodes[index])));
    }

    public CraftedActMap Without(int floor, int lane)
    {
        MapNodeId id = NodeId(floor, lane);
        return new CraftedActMap(_nodes.RemoveAll(node => node.Id == id));
    }

    /// <summary>The map with <paramref name="node"/> added after the others.</summary>
    public CraftedActMap Plus(MapNode node) => new(_nodes.Add(node));

    public ActMap Build() => Build(ActMapGenerator.DefaultTotalFloors, BossId);

    public ActMap Build(int totalFloors, MapNodeId bossId) =>
        new(RunActs.First, totalFloors, ActMapGenerator.DefaultLanesPerFloor, _nodes, bossId);
}
