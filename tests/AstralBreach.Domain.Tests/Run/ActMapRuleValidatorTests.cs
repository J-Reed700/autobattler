using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>ActMapRuleValidator.ForPlayableMaps: which rules a playable map keeps, and the order it reports them in.</summary>
public sealed class ActMapRuleValidatorTests
{
    /// <summary>The playable-map rules in the order the validator runs them.</summary>
    private static IReadOnlyList<IActMapRule> PlayableMapRules =>
    [
        new TopologicalIntegrityRule(),
        new MapNodePlacementRule(),
        new FloorRoleConstraintRule(),
        new NoConsecutiveSpecialNodesRule(),
        new SiblingBranchDiversityRule(),
        new ActDensityBudgetRule(),
        new PathPacingConstraintRule(),
        new MapContentAssignmentRule()
    ];

    [Fact]
    public void TheCraftedMapIsPlayable()
    {
        ActMapValidationResult result = ActMapRuleValidator.ForPlayableMaps().Validate(CraftedActMap.Standard().Build());

        Assert.True(result.IsValid);
        Assert.Empty(result.Violations);
    }

    [Fact]
    public void EachRuleReportsInTurn()
    {
        ActMap map = BrokenByEveryRule();
        IReadOnlyList<IReadOnlyList<string>> byRule = [.. PlayableMapRules.Select(rule => RuleViolations.Of(rule, map))];
        Assert.All(byRule, Assert.NotEmpty);

        ActMapValidationResult result = ActMapRuleValidator.ForPlayableMaps().Validate(map);

        Assert.False(result.IsValid);
        Assert.Equal(byRule.SelectMany(static lines => lines), RuleViolations.Lines(result.Violations));
    }

    /// <summary>
    /// A 13-floor map whose first node strays half a lane, whose second floor and its follower hold markets, whose
    /// floor-3 elite branches into two armories, whose apex elite lost its modifier, whose lane 0 holds three battles and
    /// one of whose battles has no encounter.
    /// </summary>
    private static ActMap BrokenByEveryRule() => CraftedActMap.Standard()
        .With(0, 0, static node => node with { Placement = node.Placement with { JitterX = 0.5f } })
        .WithType(1, 0, MapNodeType.VoidMarket)
        .WithType(3, 0, MapNodeType.ForgeCamp)
        .WithType(4, 1, MapNodeType.ArmoryRelay)
        .WithNext(3, 1, CraftedActMap.NodeId(4, 1), CraftedActMap.NodeId(4, 2))
        .WithType(5, 0, MapNodeType.ForgeCamp)
        .With(5, 1, static node => node with { EncounterId = null })
        .With(9, 0, static node => node with { Modifier = SectorModifier.None })
        .Build(13, CraftedActMap.BossId);
}
