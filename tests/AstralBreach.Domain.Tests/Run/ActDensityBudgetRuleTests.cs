using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// ActDensityBudgetRule: every message it reports on a <see cref="CraftedActMap"/>, which holds the fewest markets,
/// forges besides the pre-boss forges, elites, shrines and armories the act allows and one apex elite; and the order it
/// reports several in.
/// </summary>
public sealed class ActDensityBudgetRuleTests
{
    private const string RuleName = "ActDensityBudget";

    private static readonly ImmutableArray<RuleCase> Cases =
    [
        new("crafted map", static () => CraftedActMap.Standard().Build(), []),
        new("one market", static () => Rebuilt(MapNodeType.Skirmish, (2, 0)).Build(), ["VoidMarket count must be in [2..4], found 1."]),
        new("four markets", static () => Rebuilt(MapNodeType.VoidMarket, (0, 0), (0, 1)).Build(), []),
        new("five markets", static () => Rebuilt(MapNodeType.VoidMarket, (0, 0), (0, 1), (0, 2)).Build(),
            ["VoidMarket count must be in [2..4], found 5."]),
        new("one forge besides the pre-boss forges", static () => Rebuilt(MapNodeType.Skirmish, (2, 2)).Build(),
            ["Non-PreBoss ForgeCamp count must be in [2..4], found 1."]),
        new("five forges besides the pre-boss forges", static () => Rebuilt(MapNodeType.ForgeCamp, (0, 0), (0, 1), (0, 2)).Build(),
            ["Non-PreBoss ForgeCamp count must be in [2..4], found 5."]),
        new("three elites", static () => Rebuilt(MapNodeType.Skirmish, (3, 1)).Build(), ["Elite count must be in [4..8], found 3."]),
        new("nine elites", static () => Rebuilt(MapNodeType.Elite, (0, 0), (0, 1), (0, 2), (1, 0), (1, 2)).Build(),
            ["Elite count must be in [4..8], found 9."]),
        new("two shrines", static () => Rebuilt(MapNodeType.Skirmish, (1, 1)).Build(), ["AnomalyShrine count must be in [3..6], found 2."]),
        new("seven shrines", static () => Rebuilt(MapNodeType.AnomalyShrine, (0, 0), (0, 1), (0, 2), (1, 0)).Build(),
            ["AnomalyShrine count must be in [3..6], found 7."]),
        new("one armory", static () => Rebuilt(MapNodeType.Skirmish, (4, 2)).Build(), ["ArmoryRelay count must be in [2..4], found 1."]),
        new("five armories", static () => Rebuilt(MapNodeType.ArmoryRelay, (0, 0), (0, 1), (0, 2)).Build(),
            ["ArmoryRelay count must be in [2..4], found 5."]),
        new("no apex elite", static () => CraftedActMap.Standard().With(9, 0, static node => node with { Modifier = SectorModifier.None }).Build(),
            ["Act must contain at least 1 Overclocked Apex Elite."]),
        new("overclocked battle", static () => CraftedActMap.Standard().With(9, 0, static node => node with { NodeType = MapNodeType.Skirmish }).Build(),
            ["Elite count must be in [4..8], found 3.", "Act must contain at least 1 Overclocked Apex Elite."]),
        new("boss floor not counted", static () => Rebuilt(MapNodeType.VoidMarket, (0, 0), (0, 1))
                .With(11, 2, static boss => boss with { NodeType = MapNodeType.VoidMarket }).Build(),
            []),
        new("several faults", static () => Rebuilt(MapNodeType.Skirmish, (1, 1), (2, 0), (2, 2), (3, 1), (4, 2), (9, 0)).Build(),
        [
            "VoidMarket count must be in [2..4], found 1.",
            "Non-PreBoss ForgeCamp count must be in [2..4], found 1.",
            "Elite count must be in [4..8], found 2.",
            "AnomalyShrine count must be in [3..6], found 2.",
            "ArmoryRelay count must be in [2..4], found 1.",
            "Act must contain at least 1 Overclocked Apex Elite."
        ])
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRuleReportsEachFaultOfTheMap(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertReported(new ActDensityBudgetRule(), RuleName);

    /// <summary>The crafted map with the nodes at <paramref name="places"/> rebuilt as <paramref name="type"/> nodes.</summary>
    private static CraftedActMap Rebuilt(MapNodeType type, params (int Floor, int Lane)[] places) =>
        places.Aggregate(CraftedActMap.Standard(), (map, place) => map.WithType(place.Floor, place.Lane, type));
}
