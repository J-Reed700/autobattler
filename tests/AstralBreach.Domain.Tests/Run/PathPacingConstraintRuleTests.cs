using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// PathPacingConstraintRule: every message it reports on a <see cref="CraftedActMap"/>, whose paths run straight down
/// lanes 0 to 2, each with six battles, at most one market and at most two shrines; and which paths it judges.
/// </summary>
public sealed class PathPacingConstraintRuleTests
{
    private const string RuleName = "PathPacingConstraint";

    private static readonly MapNodeId OffTheMap = new(99);

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("boss nothing reaches", static () => CraftedActMap.Standard().WithNext(10, 0).WithNext(10, 1).WithNext(10, 2).Build(),
            [$"Boss node {CraftedActMap.BossId} is not reachable from Floor 0."]),
        new("path with three battles", static () => Lane0(MapNodeType.ForgeCamp, 1, 3, 5).Build(),
            ["Path to Boss exists with only 3 combat encounters (Skirmish/Elite); minimum required is 4."]),
        new("path with four battles, the first on floor 0", static () => Lane0(MapNodeType.ForgeCamp, 1, 3).Build(), []),
        new("path with four markets", static () => Lane0(MapNodeType.VoidMarket, 4, 7, 10).Build(),
            ["Path to Boss exists with 4 VoidMarkets; maximum allowed is 3."]),
        new("path with three markets", static () => Lane0(MapNodeType.VoidMarket, 4, 7).Build(), []),
        new("path with four markets, the first on floor 0", static () => Lane0(MapNodeType.VoidMarket, 0, 4, 7).Build(),
            ["Path to Boss exists with 4 VoidMarkets; maximum allowed is 3."]),
        new("path with four shrines", static () => CraftedActMap.Standard()
                .WithType(4, 1, MapNodeType.AnomalyShrine)
                .WithType(7, 1, MapNodeType.AnomalyShrine)
                .Build(),
            ["Path to Boss exists with 4 AnomalyShrines; maximum allowed is 3."]),
        new("path with three shrines", static () => CraftedActMap.Standard().WithType(4, 1, MapNodeType.AnomalyShrine).Build(), []),
        new("path with four shrines, the first on floor 0", static () => Lane0(MapNodeType.AnomalyShrine, 0, 1, 2, 7).Build(),
            ["Path to Boss exists with 4 AnomalyShrines; maximum allowed is 3."]),
        new("path breaking every limit", static () => Lane0(MapNodeType.AnomalyShrine, 1, 3, 5, 8)
                .WithType(4, 0, MapNodeType.VoidMarket)
                .WithType(7, 0, MapNodeType.VoidMarket)
                .WithType(10, 0, MapNodeType.VoidMarket)
                .Build(),
        [
            "Path to Boss exists with only 2 combat encounters (Skirmish/Elite); minimum required is 4.",
            "Path to Boss exists with 4 VoidMarkets; maximum allowed is 3.",
            "Path to Boss exists with 4 AnomalyShrines; maximum allowed is 3."
        ]),
        new("worse of two paths into a node", static () => Lane0(MapNodeType.ForgeCamp, 1, 3, 5).WithNext(5, 0, Id(6, 1)).Build(),
            ["Path to Boss exists with only 3 combat encounters (Skirmish/Elite); minimum required is 4."]),
        new("link along a floor", static () => Lane0(MapNodeType.ForgeCamp, 1, 3, 5)
                .WithType(7, 0, MapNodeType.Skirmish)
                .WithType(9, 1, MapNodeType.ForgeCamp)
                .WithNext(5, 0, Id(5, 1), Id(6, 0))
                .Build(),
            []),
        new("link off the map", static () => CraftedActMap.Standard().WithNext(0, 0, OffTheMap, Id(1, 0)).Build(), [])
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new PathPacingConstraintRule(), RuleName);

    /// <summary>The crafted map with lane 0's nodes on <paramref name="floors"/> rebuilt as <paramref name="type"/> nodes.</summary>
    private static CraftedActMap Lane0(MapNodeType type, params int[] floors) =>
        floors.Aggregate(CraftedActMap.Standard(), (map, floor) => map.WithType(floor, 0, type));

    private static MapNodeId Id(int floor, int lane) => CraftedActMap.NodeId(floor, lane);
}
