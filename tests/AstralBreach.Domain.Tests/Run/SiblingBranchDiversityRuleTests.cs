using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// SiblingBranchDiversityRule: every message it reports on a <see cref="CraftedActMap"/> whose floor-3 elite or floor-8
/// shrine is made to branch, and which branches it judges.
/// </summary>
public sealed class SiblingBranchDiversityRuleTests
{
    private const string RuleName = "SiblingBranchDiversity";

    private static readonly MapNodeId OffTheMap = new(99);

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("two identical rooms", static () => Floor4(MapNodeType.ForgeCamp, MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, Id(4, 1), Id(4, 2)).Build(),
            [$"Node {Id(3, 1)} on floor 3 branches into 2 identical ArmoryRelay nodes."]),
        new("two different rooms", static () => CraftedActMap.Standard().WithNext(3, 1, Id(4, 1), Id(4, 2)).Build(), []),
        new("three identical rooms", static () => Floor4(MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, Id(4, 0), Id(4, 1), Id(4, 2)).Build(),
            [$"Node {Id(3, 1)} on floor 3 branches into 3 identical ArmoryRelay nodes."]),
        new("battle before identical rooms", static () => Floor4(MapNodeType.Skirmish, MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, Id(4, 0), Id(4, 1), Id(4, 2)).Build(),
            []),
        new("battle between identical rooms", static () => Floor4(MapNodeType.ArmoryRelay, MapNodeType.Skirmish, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, Id(4, 0), Id(4, 1), Id(4, 2)).Build(),
            []),
        new("identical rooms after a missing child", static () => Floor4(MapNodeType.ForgeCamp, MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, OffTheMap, Id(4, 1), Id(4, 2)).Build(),
            [$"Node {Id(3, 1)} on floor 3 branches into 2 identical ArmoryRelay nodes."]),
        new("one room and a missing child", static () => CraftedActMap.Standard().WithNext(3, 1, Id(4, 2), OffTheMap).Build(), []),
        new("identical vaults", static () => CraftedActMap.Standard().WithNext(5, 1, Id(6, 0), Id(6, 1)).Build(), []),
        new("identical elites from the last floor judged", static () => CraftedActMap.Standard()
                .WithType(9, 1, MapNodeType.Elite)
                .WithNext(8, 1, Id(9, 0), Id(9, 1)).Build(),
            [$"Node {Id(8, 1)} on floor 8 branches into 2 identical Elite nodes."]),
        new("identical forges from the floor before the pre-boss forges",
            static () => CraftedActMap.Standard().WithNext(9, 0, Id(10, 0), Id(10, 1)).Build(), []),
        new("several faults", static () => Floor4(MapNodeType.ForgeCamp, MapNodeType.ArmoryRelay, MapNodeType.ArmoryRelay)
                .WithNext(3, 1, Id(4, 1), Id(4, 2))
                .WithType(9, 1, MapNodeType.Elite)
                .WithNext(8, 1, Id(9, 0), Id(9, 1)).Build(),
        [
            $"Node {Id(3, 1)} on floor 3 branches into 2 identical ArmoryRelay nodes.",
            $"Node {Id(8, 1)} on floor 8 branches into 2 identical Elite nodes."
        ])
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new SiblingBranchDiversityRule(), RuleName);

    /// <summary>The crafted map with floor 4's nodes rebuilt as the given types, lane by lane.</summary>
    private static CraftedActMap Floor4(MapNodeType lane0, MapNodeType lane1, MapNodeType lane2) =>
        CraftedActMap.Standard().WithType(4, 0, lane0).WithType(4, 1, lane1).WithType(4, 2, lane2);

    private static MapNodeId Id(int floor, int lane) => CraftedActMap.NodeId(floor, lane);
}
