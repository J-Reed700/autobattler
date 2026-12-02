using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// TopologicalIntegrityRule: every message it reports on a <see cref="CraftedActMap"/> broken one way at a time, and the
/// order it reports several in.
/// </summary>
public sealed class TopologicalIntegrityRuleTests
{
    private const string RuleName = "TopologicalIntegrity";

    private static readonly MapNodeId OffTheMap = new(99);
    private static readonly MapNodeId Extra = new(40);

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("thirteen floors", static () => CraftedActMap.Standard().Build(13, CraftedActMap.BossId),
            ["Act map must have 12 floors, found 13."]),
        new("boss leads on", static () => CraftedActMap.Standard().WithNext(11, 2, Id(0, 0)).Build(),
        [
            $"Boss node {Boss} must not have outgoing edges.",
            $"Edge {Boss} (floor 11) -> {Id(0, 0)} (floor 0) must advance exactly one floor."
        ]),
        new("dead end before the pre-boss floor", static () => CraftedActMap.Standard().WithNext(9, 2).Build(),
        [
            $"Non-Boss node {Id(9, 2)} on floor 9 has no outgoing edges.",
            $"Non-Floor-0 node {Id(10, 2)} on floor 10 has no incoming parent edges."
        ]),
        new("link off the map", static () => CraftedActMap.Standard().WithNext(0, 0, OffTheMap).Build(),
        [
            $"Node {Id(0, 0)} on floor 0 references missing child {OffTheMap}.",
            $"Non-Floor-0 node {Id(1, 0)} on floor 1 has no incoming parent edges."
        ]),
        new("node no link reaches", static () => CraftedActMap.Standard().WithNext(0, 2, Id(1, 1)).Build(),
            [$"Non-Floor-0 node {Id(1, 2)} on floor 1 has no incoming parent edges."]),
        new("link that skips a floor", static () => CraftedActMap.Standard().WithNext(0, 0, Id(2, 0)).Build(),
        [
            $"Edge {Id(0, 0)} (floor 0) -> {Id(2, 0)} (floor 2) must advance exactly one floor.",
            $"Non-Floor-0 node {Id(1, 0)} on floor 1 has no incoming parent edges."
        ]),
        new("boss off its floor", static () => CraftedActMap.Standard().With(11, 2, static boss => boss with { Placement = boss.Placement with { Floor = 12 } }).Build(),
        [
            $"Edge {Id(10, 0)} (floor 10) -> {Boss} (floor 12) must advance exactly one floor.",
            $"Edge {Id(10, 1)} (floor 10) -> {Boss} (floor 12) must advance exactly one floor.",
            $"Edge {Id(10, 2)} (floor 10) -> {Boss} (floor 12) must advance exactly one floor.",
            $"Boss node {Boss} must reside on floor 11, found floor 12."
        ]),
        new("pre-boss node that misses the boss", static () => CraftedActMap.Standard().WithNext(10, 2).Build(),
        [
            $"Non-Boss node {Id(10, 2)} on floor 10 has no outgoing edges.",
            $"Floor 10 node {Id(10, 2)} does not connect to Boss node {Boss}."
        ]),
        new("pre-boss node that reaches the boss by its second link",
            static () => CraftedActMap.Standard().WithNext(10, 2, OffTheMap, Boss).Build(),
            [$"Node {Id(10, 2)} on floor 10 references missing child {OffTheMap}."]),
        new("two nodes in one lane", static () => CraftedActMap.Standard()
                .WithNext(4, 1, Id(5, 1), Extra)
                .Plus(CraftedActMap.Node(5, 1, MapNodeType.Skirmish, [Id(6, 1)]) with { Id = Extra })
                .Build(),
            [$"Duplicate lane 1 on floor 5 ({Id(5, 1)} and {Extra})."]),
        new("crossing links", static () => CraftedActMap.Standard().WithNext(0, 0, Id(1, 1)).WithNext(0, 1, Id(1, 0)).Build(),
            [$"Crossing edges on floor 0: lane 0 ({Id(0, 0)}) connects to lane 1 while lane 1 ({Id(0, 1)}) connects to lane 0."]),
        new("wide branch over the next lane", static () => CraftedActMap.Standard().WithNext(0, 0, Id(1, 0), Id(1, 2)).Build(),
            [$"Crossing edges on floor 0: lane 0 ({Id(0, 0)}) connects to lane 2 while lane 1 ({Id(0, 1)}) connects to lane 1."]),
        new("wide branch under the previous lane", static () => CraftedActMap.Standard().WithNext(0, 2, Id(1, 0), Id(1, 2)).Build(),
            [$"Crossing edges on floor 0: lane 1 ({Id(0, 1)}) connects to lane 1 while lane 2 ({Id(0, 2)}) connects to lane 0."]),
        new("several faults", static () => CraftedActMap.Standard()
                .WithNext(9, 2)
                .WithNext(10, 2)
                .With(11, 2, static boss => boss with { Placement = boss.Placement with { Floor = 12 } })
                .WithNext(0, 0, Id(1, 1))
                .WithNext(0, 1, Id(1, 0))
                .Build(13, CraftedActMap.BossId),
        [
            "Act map must have 12 floors, found 13.",
            $"Non-Boss node {Id(9, 2)} on floor 9 has no outgoing edges.",
            $"Edge {Id(10, 0)} (floor 10) -> {Boss} (floor 12) must advance exactly one floor.",
            $"Edge {Id(10, 1)} (floor 10) -> {Boss} (floor 12) must advance exactly one floor.",
            $"Non-Boss node {Id(10, 2)} on floor 10 has no outgoing edges.",
            $"Non-Floor-0 node {Id(10, 2)} on floor 10 has no incoming parent edges.",
            $"Boss node {Boss} must reside on floor 11, found floor 12.",
            $"Floor 10 node {Id(10, 2)} does not connect to Boss node {Boss}.",
            $"Crossing edges on floor 0: lane 0 ({Id(0, 0)}) connects to lane 1 while lane 1 ({Id(0, 1)}) connects to lane 0."
        ])
    ];

    private static MapNodeId Boss => CraftedActMap.BossId;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new TopologicalIntegrityRule(), RuleName);

    private static MapNodeId Id(int floor, int lane) => CraftedActMap.NodeId(floor, lane);
}
