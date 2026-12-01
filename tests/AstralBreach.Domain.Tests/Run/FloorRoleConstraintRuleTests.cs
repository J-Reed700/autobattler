using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// FloorRoleConstraintRule: every message it reports on a <see cref="CraftedActMap"/> broken one way at a time, and the
/// order it reports several in.
/// </summary>
public sealed class FloorRoleConstraintRuleTests
{
    private const string RuleName = "FloorRoleConstraint";

    private static readonly MapNodeId Extra = new(40);

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("boss mid act", static () => CraftedActMap.Standard().WithType(5, 0, MapNodeType.Boss).Build(),
            [$"Boss node {Id(5, 0)} cannot appear on floor 5."]),
        new("two first-floor nodes", static () => CraftedActMap.Standard().Without(0, 2).Build(),
            ["Floor 0 must contain at least 3 Skirmish nodes, found 2."]),
        new("first-floor room", static () => CraftedActMap.Standard().WithType(0, 1, MapNodeType.ForgeCamp).Build(),
            [$"Floor 0 node {Id(0, 1)} must be Skirmish, found ForgeCamp."]),
        new("first-floor shrine", static () => CraftedActMap.Standard().WithType(0, 0, MapNodeType.AnomalyShrine).Build(),
            [$"Floor 0 node {Id(0, 0)} must be Skirmish, found AnomalyShrine."]),
        new("second-floor market", static () => CraftedActMap.Standard().WithType(1, 0, MapNodeType.VoidMarket).Build(),
            [$"Floor 1 node {Id(1, 0)} must be Skirmish or AnomalyShrine, found VoidMarket."]),
        new("third-floor elite", static () => CraftedActMap.Standard().WithType(2, 1, MapNodeType.Elite).Build(),
            [$"Floor 2 node {Id(2, 1)} cannot be Elite."]),
        new("empty vault floor", static () => CraftedActMap.Standard().Without(6, 0).Without(6, 1).Without(6, 2).Build(),
            ["Floor 6 must contain at least one TreasureVault node."]),
        new("battle on the vault floor", static () => CraftedActMap.Standard().WithType(6, 2, MapNodeType.Skirmish).Build(),
            [$"Floor 6 node {Id(6, 2)} must be TreasureVault, found Skirmish."]),
        new("battle in the vault floor's middle lane", static () => CraftedActMap.Standard().WithType(6, 1, MapNodeType.Skirmish).Build(),
            [$"Floor 6 node {Id(6, 1)} must be TreasureVault, found Skirmish."]),
        new("forge before the pre-boss forges", static () => CraftedActMap.Standard().WithType(9, 1, MapNodeType.ForgeCamp).Build(),
            [$"Floor 9 node {Id(9, 1)} cannot be ForgeCamp before Floor 10 pre-boss ForgeCamps."]),
        new("empty pre-boss floor", static () => CraftedActMap.Standard().Without(10, 0).Without(10, 1).Without(10, 2).Build(),
            ["Floor 10 must contain at least one ForgeCamp node."]),
        new("market on the pre-boss floor", static () => CraftedActMap.Standard().WithType(10, 0, MapNodeType.VoidMarket).Build(),
            [$"Floor 10 node {Id(10, 0)} must be ForgeCamp, found VoidMarket."]),
        new("battle on the pre-boss floor", static () => CraftedActMap.Standard().WithType(10, 0, MapNodeType.Skirmish).Build(),
            [$"Floor 10 node {Id(10, 0)} must be ForgeCamp, found Skirmish."]),
        new("second node on the boss floor", static () => CraftedActMap.Standard()
                .Plus(CraftedActMap.Node(11, 0, MapNodeType.Boss, []) with { Id = Extra })
                .Build(),
            ["Floor 11 must contain a single Boss node, found 2 nodes."]),
        new("empty boss floor", static () => CraftedActMap.Standard().With(11, 2, static boss => boss with { Placement = boss.Placement with { Floor = 12 } }).Build(),
            ["Floor 11 must contain a single Boss node, found 0 nodes."]),
        new("battle on the boss floor", static () => CraftedActMap.Standard()
                .With(11, 2, static boss => boss with { NodeType = MapNodeType.Skirmish })
                .Build(),
            [$"Floor 11 node {Boss} must be the Boss node ({Boss}), found Skirmish."]),
        new("boss floor holding a boss that is not the map's", static () => CraftedActMap.Standard()
                .With(11, 2, static boss => boss with { Placement = boss.Placement with { Floor = 12 } })
                .Plus(CraftedActMap.Node(11, 2, MapNodeType.Boss, []) with { Id = Extra })
                .Build(),
            [$"Floor 11 node {Extra} must be the Boss node ({Boss}), found Boss."]),
        new("several faults", static () => CraftedActMap.Standard()
                .WithType(0, 0, MapNodeType.ArmoryRelay)
                .WithType(0, 1, MapNodeType.ForgeCamp)
                .Without(0, 2)
                .WithType(1, 0, MapNodeType.VoidMarket)
                .WithType(2, 1, MapNodeType.Elite)
                .WithType(3, 0, MapNodeType.Boss)
                .WithType(5, 0, MapNodeType.Boss)
                .WithType(6, 2, MapNodeType.Skirmish)
                .WithType(9, 1, MapNodeType.ForgeCamp)
                .WithType(10, 0, MapNodeType.VoidMarket)
                .With(11, 2, static boss => boss with { NodeType = MapNodeType.Skirmish })
                .Build(),
        [
            $"Boss node {Id(3, 0)} cannot appear on floor 3.",
            $"Boss node {Id(5, 0)} cannot appear on floor 5.",
            "Floor 0 must contain at least 3 Skirmish nodes, found 2.",
            $"Floor 0 node {Id(0, 0)} must be Skirmish, found ArmoryRelay.",
            $"Floor 0 node {Id(0, 1)} must be Skirmish, found ForgeCamp.",
            $"Floor 1 node {Id(1, 0)} must be Skirmish or AnomalyShrine, found VoidMarket.",
            $"Floor 2 node {Id(2, 1)} cannot be Elite.",
            $"Floor 6 node {Id(6, 2)} must be TreasureVault, found Skirmish.",
            $"Floor 9 node {Id(9, 1)} cannot be ForgeCamp before Floor 10 pre-boss ForgeCamps.",
            $"Floor 10 node {Id(10, 0)} must be ForgeCamp, found VoidMarket.",
            $"Floor 11 node {Boss} must be the Boss node ({Boss}), found Skirmish."
        ])
    ];

    private static MapNodeId Boss => CraftedActMap.BossId;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new FloorRoleConstraintRule(), RuleName);

    private static MapNodeId Id(int floor, int lane) => CraftedActMap.NodeId(floor, lane);
}
