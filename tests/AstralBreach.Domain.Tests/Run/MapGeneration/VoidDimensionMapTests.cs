using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>Verifies Act 5 (The Void Dimension) 6-floor star-chart generation, determinism, and map-rule enforcement.</summary>
public sealed class VoidDimensionMapTests
{
    private readonly ActMapRuleValidator _validator = ActMapRuleValidator.ForPlayableMaps();
    private readonly ActMapGenerator _generator;

    public VoidDimensionMapTests()
    {
        _generator = new ActMapGenerator(_validator);
    }

    [Fact]
    public void ActFiveGeneratesSixFloorVoidDimensionLayoutPassingAllPlayableRules()
    {
        ActMap map = _generator.Generate(
            RunActs.Total, 54321UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);

        Assert.Equal(RunActs.Total, map.ActNumber);
        Assert.Equal(ActMapLayout.VoidTotalFloors, map.TotalFloors);
        Assert.Equal(ActMapLayout.LanesPerFloor, map.LanesPerFloor);
        Assert.Equal(12, map.Nodes.Count);
        Assert.True(_validator.Validate(map).IsValid);

        IReadOnlyList<MapNode> prep = map.GetFloorNodes(ActMapLayout.VoidPrepFloor);
        Assert.Equal(2, prep.Count);
        Assert.Contains(prep, static n => n.NodeType == MapNodeType.ForgeCamp);
        Assert.Contains(prep, static n => n.NodeType == MapNodeType.VoidMarket);

        IReadOnlyList<MapNode> skirmishes = map.GetFloorNodes(ActMapLayout.VoidSkirmishFloor);
        Assert.Equal(2, skirmishes.Count);
        Assert.All(skirmishes, static n => Assert.Equal(MapNodeType.Skirmish, n.NodeType));
        Assert.NotEqual(skirmishes[0].EncounterId, skirmishes[1].EncounterId);

        IReadOnlyList<MapNode> rift = map.GetFloorNodes(ActMapLayout.VoidRiftFloor);
        Assert.Equal(3, rift.Count);
        Assert.Single(rift, static n => n.NodeType == MapNodeType.Skirmish);
        MapNode riftElite = Assert.Single(rift, static n => n.NodeType == MapNodeType.Elite);
        Assert.Equal(SectorModifier.Overclocked, riftElite.Modifier);
        Assert.Equal(GeneratorTestContent.VoidEvents[0].Id, Assert.Single(rift, static n => n.NodeType == MapNodeType.AnomalyShrine).EventId);

        IReadOnlyList<MapNode> sanctum = map.GetFloorNodes(ActMapLayout.VoidVaultFloor);
        Assert.Equal(3, sanctum.Count);
        Assert.Single(sanctum, static n => n.NodeType == MapNodeType.TreasureVault);
        Assert.Single(sanctum, static n => n.NodeType == MapNodeType.VoidMarket);
        Assert.Single(sanctum, static n => n.NodeType == MapNodeType.ForgeCamp);

        MapNode vanguard = Assert.Single(map.GetFloorNodes(ActMapLayout.VoidVanguardFloor));
        Assert.Equal(MapNodeType.Elite, vanguard.NodeType);
        Assert.Equal(SectorModifier.Overclocked, vanguard.Modifier);

        MapNode boss = Assert.Single(map.GetFloorNodes(ActMapLayout.VoidBossFloor));
        Assert.Equal(map.BossNodeId, boss.Id);
        Assert.Equal(MapNodeType.Boss, boss.NodeType);
        Assert.Empty(boss.NextNodeIds);
    }

    [Fact]
    public void ActFiveFloorThreeMarketIsReachableFromBothFloorTwoCombatNodes()
    {
        ActMap map = _generator.Generate(
            RunActs.Total, 54321UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);

        IReadOnlyList<MapNode> rift = map.GetFloorNodes(ActMapLayout.VoidRiftFloor);
        MapNode riftSkirmish = Assert.Single(rift, static n => n.NodeType == MapNodeType.Skirmish);
        MapNode riftElite = Assert.Single(rift, static n => n.NodeType == MapNodeType.Elite);
        IReadOnlyList<MapNode> sanctum = map.GetFloorNodes(ActMapLayout.VoidVaultFloor);
        MapNode sanctumVault = Assert.Single(sanctum, static n => n.NodeType == MapNodeType.TreasureVault);
        MapNode sanctumMarket = Assert.Single(sanctum, static n => n.NodeType == MapNodeType.VoidMarket);
        MapNode sanctumForge = Assert.Single(sanctum, static n => n.NodeType == MapNodeType.ForgeCamp);

        Assert.Equal([sanctumVault.Id, sanctumMarket.Id], riftSkirmish.NextNodeIds);
        Assert.Equal([sanctumMarket.Id, sanctumForge.Id], riftElite.NextNodeIds);
    }

    [Fact]
    public void ActFiveGenerationIsDeterministicForSameSeed()
    {
        ActMap first = _generator.Generate(
            RunActs.Total, 0xCAFE5555UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);
        ActMap second = _generator.Generate(
            RunActs.Total, 0xCAFE5555UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);

        Assert.Equal(first.Nodes.Count, second.Nodes.Count);
        for (int i = 0; i < first.Nodes.Count; i++)
        {
            Assert.Equal(first.Nodes[i].Id, second.Nodes[i].Id);
            Assert.Equal(first.Nodes[i].EncounterId, second.Nodes[i].EncounterId);
            Assert.Equal(first.Nodes[i].EventId, second.Nodes[i].EventId);
            Assert.Equal(first.Nodes[i].Modifier, second.Nodes[i].Modifier);
        }
    }

    [Theory]
    [InlineData(EncounterTier.Skirmish)]
    [InlineData(EncounterTier.Elite)]
    [InlineData(EncounterTier.Boss)]
    public void ActFiveGenerationFailsLoudlyWhenARequiredEncounterTierIsMissing(EncounterTier missing)
    {
        EncounterDefinition[] incomplete = [.. GeneratorTestContent.ActFiveEncounters.Where(e => e.Tier != missing)];

        InvalidOperationException failure = Assert.Throws<InvalidOperationException>(
            () => _generator.Generate(RunActs.Total, 1UL, incomplete, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits));

        Assert.Contains($"Act 5 has no {missing}", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TamperedActFiveMapsAreRejectedByPlayableMapRules()
    {
        ActMap valid = _generator.Generate(
            RunActs.Total, 88UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);
        MapNode vanguard = Assert.Single(valid.GetFloorNodes(ActMapLayout.VoidVanguardFloor));
        MapNode riftElite = valid.GetFloorNodes(ActMapLayout.VoidRiftFloor).Single(static n => n.NodeType == MapNodeType.Elite);

        // Removing Overclocked from both Elites violates ActDensityBudgetRule.
        ActMap noApex = ReplaceNode(
            ReplaceNode(valid, vanguard.Id, n => new MapNode(n.Id, n.Placement, n.NodeType, n.EncounterId, n.EventId, n.NextNodeIds, SectorModifier.None)),
            riftElite.Id,
            n => new MapNode(n.Id, n.Placement, n.NodeType, n.EncounterId, n.EventId, n.NextNodeIds, SectorModifier.None));
        Assert.False(_validator.Validate(noApex).IsValid);

        // Turning the Vanguard Elite into a ForgeCamp breaks the Void Dimension's floor roles.
        ActMap noVanguard = ReplaceNode(valid, vanguard.Id, n => new MapNode(n.Id, n.Placement, MapNodeType.ForgeCamp, null, null, n.NextNodeIds));
        Assert.False(_validator.Validate(noVanguard).IsValid);
    }

    public static TheoryData<int, MapNodeType, MapNodeType, string> BrokenVoidFloors() => new()
    {
        {
            ActMapLayout.VoidPrepFloor, MapNodeType.ForgeCamp, MapNodeType.TreasureVault,
            $"Floor {ActMapLayout.VoidPrepFloor} of the Void Dimension must hold one ForgeCamp and one VoidMarket."
        },
        {
            ActMapLayout.VoidPrepFloor, MapNodeType.VoidMarket, MapNodeType.ArmoryRelay,
            $"Floor {ActMapLayout.VoidPrepFloor} of the Void Dimension must hold one ForgeCamp and one VoidMarket."
        },
        {
            ActMapLayout.VoidSkirmishFloor, MapNodeType.Skirmish, MapNodeType.AnomalyShrine,
            $"Floor {ActMapLayout.VoidSkirmishFloor} of the Void Dimension must hold two Skirmish nodes."
        },
        {
            ActMapLayout.VoidRiftFloor, MapNodeType.Elite, MapNodeType.AnomalyShrine,
            $"Floor {ActMapLayout.VoidRiftFloor} of the Void Dimension must hold one Skirmish, one Elite, and one AnomalyShrine."
        },
        {
            ActMapLayout.VoidVaultFloor, MapNodeType.TreasureVault, MapNodeType.ForgeCamp,
            $"Floor {ActMapLayout.VoidVaultFloor} of the Void Dimension must hold one TreasureVault, one VoidMarket, and one ForgeCamp."
        },
        {
            ActMapLayout.VoidVaultFloor, MapNodeType.VoidMarket, MapNodeType.ArmoryRelay,
            $"Floor {ActMapLayout.VoidVaultFloor} of the Void Dimension must hold one TreasureVault, one VoidMarket, and one ForgeCamp."
        },
        {
            ActMapLayout.VoidVaultFloor, MapNodeType.ForgeCamp, MapNodeType.VoidMarket,
            $"Floor {ActMapLayout.VoidVaultFloor} of the Void Dimension must hold one TreasureVault, one VoidMarket, and one ForgeCamp."
        },
        {
            ActMapLayout.VoidVanguardFloor, MapNodeType.Elite, MapNodeType.ForgeCamp,
            $"Floor {ActMapLayout.VoidVanguardFloor} of the Void Dimension must hold a single Elite node."
        },
    };

    [Theory]
    [MemberData(nameof(BrokenVoidFloors))]
    public void FloorRolesNameTheVoidFloorThatLeavesItsLayout(int floor, MapNodeType from, MapNodeType to, string message)
    {
        var rule = new FloorRoleConstraintRule();
        ActMap valid = _generator.Generate(
            RunActs.Total, 88UL, GeneratorTestContent.ActFiveEncounters, GeneratorTestContent.VoidEvents, GeneratorTestContent.EmptyUnits);
        MapNode target = valid.GetFloorNodes(floor).First(n => n.NodeType == from);

        ActMap broken = ReplaceNode(valid, target.Id, n => n with { NodeType = to });

        Assert.Empty(RuleViolations.Of(rule, valid));
        Assert.Equal([$"[{rule.Name}] {message}"], RuleViolations.Of(rule, broken));
    }

    private static ActMap ReplaceNode(ActMap map, MapNodeId target, Func<MapNode, MapNode> replace) =>
        new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(n => n.Id == target ? replace(n) : n)], map.BossNodeId);
}
