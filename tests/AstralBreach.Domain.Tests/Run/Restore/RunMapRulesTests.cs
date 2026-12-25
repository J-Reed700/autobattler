using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// RunMapRules: the saved map is held to the rules the generator keeps (<see cref="ActMapRuleValidator.ForPlayableMaps"/>),
/// one case per clause of the rules the restore relied on before it shared them and one per other rule; then one case per
/// clause of the run's route over the map.
/// </summary>
public sealed class RunMapRulesTests
{
    private static readonly MapNodeId OffTheMap = new(999);

    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        new("map with too few lanes", $"[MapNodePlacement] Act map must have {ActMapLayout.LanesPerFloor} lanes per floor, found {ActMapLayout.LanesPerFloor - 1}.",
            static () => (RestoreFixture.Started(), WithLanes(RestoreFixture.Map, ActMapLayout.LanesPerFloor - 1))),
        RestoreCase.OnMapWithNode("node before the first floor", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} is on floor -1; an Act's floors are 0 to {LastFloor}.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { Floor = -1 } }),
        RestoreCase.OnMapWithNode("node past the last floor", $"[MapNodePlacement] Node {NodeId(MapNodeType.Boss)} is on floor {LastFloor + 1}; an Act's floors are 0 to {LastFloor}.",
            RestoreFixture.Started, MapNodeType.Boss, static node => node with { Placement = node.Placement with { Floor = LastFloor + 1 } }),
        RestoreCase.OnMapWithNode("node before the first lane", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} is in lane -1; a floor's lanes are 0 to {LastLane}.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { Lane = -1 } }),
        RestoreCase.OnMapWithNode("node past the last lane", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} is in lane {LastLane + 1}; a floor's lanes are 0 to {LastLane}.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { Lane = LastLane + 1 } }),
        RestoreCase.OnMapWithNode("node strayed too far across", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} strays {-0.5f} from its lane; a node strays at most ",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { JitterX = -0.5f } }),
        RestoreCase.OnMapWithNode("node strayed too far along", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} strays {0.5f} from its floor; a node strays at most ",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { JitterY = 0.5f } }),
        RestoreCase.OnMapWithNode("node with non-finite jitter", $"[MapNodePlacement] Node {NodeId(MapNodeType.Skirmish)} strays {float.NaN} from its lane; a node strays at most ",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Placement = node.Placement with { JitterX = float.NaN } }),
        RestoreCase.OnMapWithNode("node with undefined sector modifier", $"[MapContentAssignment] Node {NodeId(MapNodeType.Skirmish)} has undefined sector modifier 99.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { Modifier = (SectorModifier)99 }),
        RestoreCase.OnMapWithNode("node listing same child twice", $"[TopologicalIntegrity] Node {NodeId(MapNodeType.Skirmish)} on floor 0 lists child ",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { NextNodeIds = [.. node.NextNodeIds, node.NextNodeIds[0]] }),
        RestoreCase.OnMapWithNode("battle node with no encounter", $"[MapContentAssignment] Skirmish node {NodeId(MapNodeType.Skirmish)} has no encounter.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { EncounterId = null }),
        RestoreCase.OnMapWithNode("shrine with no event", $"[MapContentAssignment] AnomalyShrine node {NodeId(MapNodeType.AnomalyShrine)} has no event.",
            RestoreFixture.Started, MapNodeType.AnomalyShrine, static node => node with { EventId = null }),
        RestoreCase.OnMapWithNode("node of a type that leads to no room", $"[MapContentAssignment] Node {NodeId(MapNodeType.ForgeCamp)} has node type 99, which leads to no room.",
            RestoreFixture.Started, MapNodeType.ForgeCamp, static node => node with { NodeType = (MapNodeType)99 }),
        RestoreCase.OnMapWithNode("node linking off the map", $"[TopologicalIntegrity] Node {NodeId(MapNodeType.Skirmish)} on floor 0 references missing child {OffTheMap}.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { NextNodeIds = [.. node.NextNodeIds, OffTheMap] }),
        RestoreCase.OnMapWithNode("first floor holding a room", $"[FloorRoleConstraint] Floor 0 node {NodeId(MapNodeType.Skirmish)} must be Skirmish, found ForgeCamp.",
            RestoreFixture.Started, MapNodeType.Skirmish, static node => node with { NodeType = MapNodeType.ForgeCamp, EncounterId = null }),
        new("map with no apex", "[ActDensityBudget] Act must contain at least 1 Overclocked Apex Elite.",
            static () => (RestoreFixture.Started(), WithoutApex(RestoreFixture.Map))),
        new("room leading to a room of its type", $"[NoConsecutiveSpecialNodes] Consecutive {RoomMidAct.NodeType} nodes along edge {RoomMidAct.Id} ",
            static () => (RestoreFixture.Started(), RestoreFixture.MapWith(static node => node.Id == RoomMidAct.NextNodeIds[0] ? CopyOfRoomMidAct(node) : node))),
        new("branch into identical rooms", $"[SiblingBranchDiversity] Node {BranchMidAct.Id} on floor {BranchMidAct.Placement.Floor} branches into {BranchMidAct.NextNodeIds.Count} identical ArmoryRelay nodes.",
            static () => (RestoreFixture.Started(), RestoreFixture.MapWith(static node => BranchMidAct.NextNodeIds.Contains(node.Id) ? AsArmory(node) : node))),
        new("boss out of reach", $"[PathPacingConstraint] Boss node {RestoreFixture.Map.BossNodeId} is not reachable from Floor 0.",
            static () => (RestoreFixture.Started(), RestoreFixture.MapWith(static node => node with { NextNodeIds = [.. node.NextNodeIds.Where(static id => id != RestoreFixture.Map.BossNodeId)] }))),
        RestoreCase.OnMap("visited node off the map", $"Saved visited node {OffTheMap} is not on the saved map.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { VisitedNodeIds = [OffTheMap] })),
        RestoreCase.OnMap("node visited twice", $"Saved run has visited node {NodeId(MapNodeType.Skirmish)} twice.",
            static () => RestoreFixture.InBattle().WithPosition(static position => position with { VisitedNodeIds = [NodeId(MapNodeType.Skirmish), NodeId(MapNodeType.Skirmish)] })),
        RestoreCase.OnMap("route not from the first floor", "but none on floor 0; a run visits one node a floor, from floor 0.",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { VisitedNodeIds = [.. RestoreFixture.BackOnTheMap().Position.VisitedNodeIds.Skip(1)] })),
        RestoreCase.OnMap("route skipping a floor", "but none on floor 1; a run visits one node a floor, from floor 0.",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { VisitedNodeIds = [.. RestoreFixture.BackOnTheMap().Position.VisitedNodeIds.Where(static (_, i) => i != 1)] })),
        RestoreCase.OnMap("route between nodes not linked", "is not linked from visited node",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { VisitedNodeIds = UnlinkedSecondStep(RestoreFixture.BackOnTheMap().Position.VisitedNodeIds) })),
        RestoreCase.OnMap("visited nodes but no current node", "Saved run has visited nodes but has no current node.",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { CurrentNodeId = null })),
        RestoreCase.OnMap("current node off the map", $"Saved current node {OffTheMap} is not on the saved map.",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { CurrentNodeId = OffTheMap })),
        RestoreCase.OnMap("on a node but visited none", $"Saved run is on node {NodeId(MapNodeType.Skirmish)} but has visited none.",
            static () => RestoreFixture.InBattle().WithPosition(static position => position with { VisitedNodeIds = [] })),
        RestoreCase.OnMap("current node not the last visited", "is not the last node the run visited",
            static () => RestoreFixture.BackOnTheMap().WithPosition(static position => position with { CurrentNodeId = RestoreFixture.BackOnTheMap().Position.VisitedNodeIds[0] }))
    ];

    private static int LastFloor => ActMapLayout.TotalFloors - 1;

    /// <summary>The first room, by floor then lane, short of the floors before the boss, so it leads to an ordinary node.</summary>
    private static MapNode RoomMidAct => MidAct(static node => node.NodeType is MapNodeType.ForgeCamp or MapNodeType.VoidMarket or MapNodeType.AnomalyShrine or MapNodeType.ArmoryRelay);

    /// <summary>The first node, by floor then lane, that branches where the sibling-diversity rule judges its branches.</summary>
    private static MapNode BranchMidAct => MidAct(static node => node.NextNodeIds.Count >= 2);

    private static int LastLane => ActMapLayout.LanesPerFloor - 1;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    private static MapNodeId NodeId(MapNodeType type) => RestoreFixture.NodeOf(type).Id;

    private static ActMap WithLanes(ActMap map, int lanesPerFloor) =>
        new(map.ActNumber, map.TotalFloors, lanesPerFloor, map.Nodes, map.BossNodeId);

    private static MapNode MidAct(Func<MapNode, bool> match) => RestoreFixture.Map.Nodes
        .OrderBy(static node => (node.Placement.Floor, node.Placement.Lane))
        .First(node => node.Placement.Floor < ActMapLayout.PreBossForgeFloor - 1 && match(node));

    private static MapNode CopyOfRoomMidAct(MapNode node) =>
        node with { NodeType = RoomMidAct.NodeType, EncounterId = null, EventId = RoomMidAct.EventId };

    private static MapNode AsArmory(MapNode node) => node with { NodeType = MapNodeType.ArmoryRelay, EncounterId = null, EventId = null };

    private static ActMap WithoutApex(ActMap map) =>
        new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(static node => node with { Modifier = SectorModifier.None })], map.BossNodeId);

    /// <summary>The route with its second node swapped for a node on the same floor that the first doesn't link to.</summary>
    private static IReadOnlyList<MapNodeId> UnlinkedSecondStep(IReadOnlyList<MapNodeId> route)
    {
        ActMap map = RestoreFixture.Map;
        MapNode first = map.GetNode(route[0]);
        MapNode unlinked = map.GetFloorNodes(1).First(node => !first.NextNodeIds.Contains(node.Id));
        return [route[0], unlinked.Id, .. route.Skip(2)];
    }
}
