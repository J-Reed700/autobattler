using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// NoConsecutiveSpecialNodesRule: every message it reports on a <see cref="CraftedActMap"/> with a special node of each
/// type made to follow its like, which links it judges, and the order it reports several in.
/// </summary>
public sealed class NoConsecutiveSpecialNodesRuleTests
{
    private const string RuleName = "NoConsecutiveSpecialNodes";

    private static readonly MapNodeId OffTheMap = new(99);

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("two markets in a row", static () => CraftedActMap.Standard().WithType(3, 0, MapNodeType.VoidMarket).Build(),
            [$"Consecutive VoidMarket nodes along edge {Id(2, 0)} (floor 2) -> {Id(3, 0)} (floor 3)."]),
        new("forge before a pre-boss forge", static () => CraftedActMap.Standard().WithType(9, 0, MapNodeType.ForgeCamp).Build(),
            [$"Consecutive ForgeCamp nodes along edge {Id(9, 0)} (floor 9) -> {Id(10, 0)} (floor 10)."]),
        new("two elites in a row", static () => CraftedActMap.Standard().WithType(2, 1, MapNodeType.Elite).Build(),
            [$"Consecutive Elite nodes along edge {Id(2, 1)} (floor 2) -> {Id(3, 1)} (floor 3)."]),
        new("elite after the third floor's elite", static () => CraftedActMap.Standard().WithType(4, 1, MapNodeType.Elite).Build(),
            [$"Consecutive Elite nodes along edge {Id(3, 1)} (floor 3) -> {Id(4, 1)} (floor 4)."]),
        new("forge after the fifth floor's forge", static () => CraftedActMap.Standard().WithType(5, 0, MapNodeType.ForgeCamp).Build(),
            [$"Consecutive ForgeCamp nodes along edge {Id(4, 0)} (floor 4) -> {Id(5, 0)} (floor 5)."]),
        new("armory after the eighth floor's armory", static () => CraftedActMap.Standard().WithType(8, 0, MapNodeType.ArmoryRelay).Build(),
            [$"Consecutive ArmoryRelay nodes along edge {Id(7, 0)} (floor 7) -> {Id(8, 0)} (floor 8)."]),
        new("two shrines in a row", static () => CraftedActMap.Standard().WithType(2, 1, MapNodeType.AnomalyShrine).Build(),
            [$"Consecutive AnomalyShrine nodes along edge {Id(1, 1)} (floor 1) -> {Id(2, 1)} (floor 2)."]),
        new("two armories in a row", static () => CraftedActMap.Standard().WithType(3, 2, MapNodeType.ArmoryRelay).Build(),
            [$"Consecutive ArmoryRelay nodes along edge {Id(3, 2)} (floor 3) -> {Id(4, 2)} (floor 4)."]),
        new("two vaults in a row", static () => CraftedActMap.Standard().WithType(5, 0, MapNodeType.TreasureVault).Build(), []),
        new("link off the map", static () => CraftedActMap.Standard()
                .WithType(3, 0, MapNodeType.VoidMarket)
                .WithNext(2, 0, OffTheMap, Id(3, 0)).Build(),
            [$"Consecutive VoidMarket nodes along edge {Id(2, 0)} (floor 2) -> {Id(3, 0)} (floor 3)."]),
        new("several faults", static () => CraftedActMap.Standard()
                .WithType(3, 0, MapNodeType.VoidMarket)
                .WithType(3, 1, MapNodeType.VoidMarket)
                .WithNext(2, 0, Id(3, 0), Id(3, 1)).Build(),
        [
            $"Consecutive VoidMarket nodes along edge {Id(2, 0)} (floor 2) -> {Id(3, 0)} (floor 3).",
            $"Consecutive VoidMarket nodes along edge {Id(2, 0)} (floor 2) -> {Id(3, 1)} (floor 3).",
            $"Consecutive VoidMarket nodes along edge {Id(3, 1)} (floor 3) -> {Id(4, 1)} (floor 4)."
        ])
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new NoConsecutiveSpecialNodesRule(), RuleName);

    private static MapNodeId Id(int floor, int lane) => CraftedActMap.NodeId(floor, lane);
}
