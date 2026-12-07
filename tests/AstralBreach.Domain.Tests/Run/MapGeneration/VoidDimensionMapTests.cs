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

    private static readonly IReadOnlyList<EncounterDefinition> ActFiveEncounters =
    [
        new(new EncounterDefId("enc_a5_skirmish_a"), "Nether Skirmish A", [], EncounterTier.Skirmish, ActNumber: 5),
        new(new EncounterDefId("enc_a5_skirmish_b"), "Nether Skirmish B", [], EncounterTier.Skirmish, ActNumber: 5),
        new(new EncounterDefId("enc_a5_skirmish_c"), "Nether Skirmish C", [], EncounterTier.Skirmish, ActNumber: 5),
        new(new EncounterDefId("enc_a5_elite_a"), "Void Elite A", [], EncounterTier.Elite, ActNumber: 5),
        new(new EncounterDefId("enc_a5_elite_b"), "Void Elite B", [], EncounterTier.Elite, ActNumber: 5),
        new(new EncounterDefId("enc_a5_boss_a"), "Leviathan A", [], EncounterTier.Boss, ActNumber: 5),
        new(new EncounterDefId("enc_a5_boss_b"), "Leviathan B", [], EncounterTier.Boss, ActNumber: 5)
    ];

    private static readonly IReadOnlyList<AnomalyEventDefinition> Events =
    [
        new(new AnomalyEventDefId("evt_void_rift"), "Void Rift", "A tear in space.", [])
    ];

    public VoidDimensionMapTests()
    {
        _generator = new ActMapGenerator(_validator);
    }

    [Fact]
    public void ActFiveGeneratesSixFloorVoidDimensionLayoutPassingAllPlayableRules()
    {
        ActMap map = _generator.Generate(RunActs.Total, 54321UL, ActFiveEncounters, Events);

        Assert.Equal(RunActs.Total, map.ActNumber);
        Assert.Equal(ActMapLayout.VoidTotalFloors, map.TotalFloors);
        Assert.Equal(ActMapLayout.LanesPerFloor, map.LanesPerFloor);
        Assert.Equal(11, map.Nodes.Count);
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
        Assert.Contains(rift, static n => n.NodeType == MapNodeType.Skirmish);
        MapNode riftElite = Assert.Single(rift, static n => n.NodeType == MapNodeType.Elite);
        Assert.Equal(SectorModifier.Overclocked, riftElite.Modifier);
        MapNode shrine = Assert.Single(rift, static n => n.NodeType == MapNodeType.AnomalyShrine);
        Assert.Equal(Events[0].Id, shrine.EventId);

        IReadOnlyList<MapNode> sanctum = map.GetFloorNodes(ActMapLayout.VoidVaultFloor);
        Assert.Equal(2, sanctum.Count);
        Assert.Contains(sanctum, static n => n.NodeType == MapNodeType.TreasureVault);
        Assert.Contains(sanctum, static n => n.NodeType == MapNodeType.ForgeCamp);

        MapNode vanguard = Assert.Single(map.GetFloorNodes(ActMapLayout.VoidVanguardFloor));
        Assert.Equal(MapNodeType.Elite, vanguard.NodeType);
        Assert.Equal(SectorModifier.Overclocked, vanguard.Modifier);

        MapNode boss = Assert.Single(map.GetFloorNodes(ActMapLayout.VoidBossFloor));
        Assert.Equal(map.BossNodeId, boss.Id);
        Assert.Equal(MapNodeType.Boss, boss.NodeType);
        Assert.Empty(boss.NextNodeIds);
    }

    [Fact]
    public void ActFiveGenerationIsDeterministicForSameSeed()
    {
        ActMap first = _generator.Generate(RunActs.Total, 0xCAFE5555UL, ActFiveEncounters, Events);
        ActMap second = _generator.Generate(RunActs.Total, 0xCAFE5555UL, ActFiveEncounters, Events);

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
        EncounterDefinition[] incomplete = [.. ActFiveEncounters.Where(e => e.Tier != missing)];

        InvalidOperationException failure = Assert.Throws<InvalidOperationException>(
            () => _generator.Generate(RunActs.Total, 1UL, incomplete, Events));

        Assert.Contains($"Act 5 has no {missing}", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TamperedActFiveMapsAreRejectedByPlayableMapRules()
    {
        ActMap valid = _generator.Generate(RunActs.Total, 88UL, ActFiveEncounters, Events);
        MapNode vanguard = Assert.Single(valid.GetFloorNodes(ActMapLayout.VoidVanguardFloor));
        MapNode riftElite = valid.GetFloorNodes(ActMapLayout.VoidRiftFloor).Single(static n => n.NodeType == MapNodeType.Elite);

        // Removing Overclocked from both Elites violates ActDensityBudgetRule.
        ActMap noApex = ReplaceNode(
            ReplaceNode(valid, vanguard.Id, n => new MapNode(n.Id, n.Placement, n.NodeType, n.EncounterId, n.EventId, n.NextNodeIds, SectorModifier.None)),
            riftElite.Id,
            n => new MapNode(n.Id, n.Placement, n.NodeType, n.EncounterId, n.EventId, n.NextNodeIds, SectorModifier.None));
        Assert.False(_validator.Validate(noApex).IsValid);

        // Turning the Vanguard Elite into a ForgeCamp violates FloorRoleConstraintRule and PathPacingConstraintRule.
        ActMap noVanguard = ReplaceNode(valid, vanguard.Id, n => new MapNode(n.Id, n.Placement, MapNodeType.ForgeCamp, null, null, n.NextNodeIds));
        Assert.False(_validator.Validate(noVanguard).IsValid);
    }

    private static ActMap ReplaceNode(ActMap map, MapNodeId target, Func<MapNode, MapNode> replace) =>
        new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(n => n.Id == target ? replace(n) : n)], map.BossNodeId);
}
