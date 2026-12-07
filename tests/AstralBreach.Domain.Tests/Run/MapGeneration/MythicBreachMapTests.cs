using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>Verifies Act 4 (The Mythic Breach) 3-floor mini-chart generation, determinism, and map-rule enforcement.</summary>
public sealed class MythicBreachMapTests
{
    private readonly ActMapRuleValidator _validator = ActMapRuleValidator.ForPlayableMaps();
    private readonly ActMapGenerator _generator;

    private static readonly IReadOnlyList<EncounterDefinition> ActFourEncounters =
    [
        new(new EncounterDefId("enc_a4_elite_a"), "Vanguard A", [], EncounterTier.Elite, ActNumber: 4),
        new(new EncounterDefId("enc_a4_elite_b"), "Vanguard B", [], EncounterTier.Elite, ActNumber: 4),
        new(new EncounterDefId("enc_a4_boss_a"), "Mythic Boss A", [], EncounterTier.Boss, ActNumber: 4),
        new(new EncounterDefId("enc_a4_boss_b"), "Mythic Boss B", [], EncounterTier.Boss, ActNumber: 4)
    ];

    public MythicBreachMapTests()
    {
        _generator = new ActMapGenerator(_validator);
    }

    [Fact]
    public void ActFourGeneratesThreeFloorPrepForkVanguardBossLayoutWithoutSkirmishesOrEvents()
    {
        ActMap map = _generator.Generate(RunActs.MythicFinal, 12345UL, ActFourEncounters, []);

        Assert.Equal(RunActs.MythicFinal, map.ActNumber);
        Assert.Equal(ActMapLayout.MythicTotalFloors, map.TotalFloors);
        Assert.Equal(ActMapLayout.LanesPerFloor, map.LanesPerFloor);
        Assert.Equal(4, map.Nodes.Count);
        Assert.True(_validator.Validate(map).IsValid);

        IReadOnlyList<MapNode> starts = map.GetStartingNodes();
        Assert.Equal(2, starts.Count);
        Assert.Contains(starts, static node => node.NodeType == MapNodeType.ForgeCamp);
        Assert.Contains(starts, static node => node.NodeType == MapNodeType.VoidMarket);

        MapNode vanguard = Assert.Single(map.GetFloorNodes(ActMapLayout.MythicVanguardFloor));
        Assert.Equal(MapNodeType.Elite, vanguard.NodeType);
        Assert.Equal(SectorModifier.Overclocked, vanguard.Modifier);
        Assert.True(vanguard.IsApex);
        Assert.NotNull(vanguard.EncounterId);
        Assert.All(starts, start => Assert.Equal([vanguard.Id], start.NextNodeIds));

        MapNode boss = Assert.Single(map.GetFloorNodes(ActMapLayout.MythicBossFloor));
        Assert.Equal(map.BossNodeId, boss.Id);
        Assert.Equal(MapNodeType.Boss, boss.NodeType);
        Assert.NotNull(boss.EncounterId);
        Assert.Equal([boss.Id], vanguard.NextNodeIds);
        Assert.Empty(boss.NextNodeIds);
    }

    [Fact]
    public void ActFourGenerationIsDeterministicForSameSeed()
    {
        ActMap first = _generator.Generate(RunActs.MythicFinal, 0xABCD1234UL, ActFourEncounters, []);
        ActMap second = _generator.Generate(RunActs.MythicFinal, 0xABCD1234UL, ActFourEncounters, []);

        Assert.Equal(first.Nodes.Count, second.Nodes.Count);
        for (int i = 0; i < first.Nodes.Count; i++)
        {
            Assert.Equal(first.Nodes[i].Id, second.Nodes[i].Id);
            Assert.Equal(first.Nodes[i].Placement, second.Nodes[i].Placement);
            Assert.Equal(first.Nodes[i].NodeType, second.Nodes[i].NodeType);
            Assert.Equal(first.Nodes[i].EncounterId, second.Nodes[i].EncounterId);
            Assert.Equal(first.Nodes[i].Modifier, second.Nodes[i].Modifier);
            Assert.Equal(first.Nodes[i].NextNodeIds, second.Nodes[i].NextNodeIds);
        }
    }

    [Theory]
    [InlineData(EncounterTier.Elite)]
    [InlineData(EncounterTier.Boss)]
    public void ActFourGenerationFailsLoudlyWhenARequiredEncounterTierIsMissing(EncounterTier missing)
    {
        EncounterDefinition[] incomplete = [.. ActFourEncounters.Where(e => e.Tier != missing)];

        InvalidOperationException failure = Assert.Throws<InvalidOperationException>(
            () => _generator.Generate(RunActs.MythicFinal, 1UL, incomplete, []));

        Assert.Contains($"Act 4 has no {missing}", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TamperedActFourMapsAreRejectedByPlayableMapRules()
    {
        ActMap valid = _generator.Generate(RunActs.MythicFinal, 77UL, ActFourEncounters, []);
        MapNode vanguard = Assert.Single(valid.GetFloorNodes(ActMapLayout.MythicVanguardFloor));

        // Removing Overclocked from the Vanguard Elite violates ActDensityBudgetRule.
        ActMap unoverclocked = ReplaceNode(valid, vanguard.Id, node => new MapNode(
            node.Id, node.Placement, node.NodeType, node.EncounterId, node.EventId, node.NextNodeIds, SectorModifier.None));
        Assert.False(_validator.Validate(unoverclocked).IsValid);

        // Replacing the Prep Fork ForgeCamp with a Skirmish violates FloorRoleConstraintRule.
        MapNode forge = valid.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);
        ActMap wrongPrep = ReplaceNode(valid, forge.Id, node => new MapNode(
            node.Id, node.Placement, MapNodeType.Skirmish, new EncounterDefId("enc_a4_elite_a"), null, node.NextNodeIds));
        Assert.False(_validator.Validate(wrongPrep).IsValid);

        // Changing Vanguard from Elite to ForgeCamp violates both FloorRoleConstraintRule and PathPacingConstraintRule.
        ActMap noVanguardCombat = ReplaceNode(valid, vanguard.Id, node => new MapNode(
            node.Id, node.Placement, MapNodeType.ForgeCamp, null, null, node.NextNodeIds));
        Assert.False(_validator.Validate(noVanguardCombat).IsValid);
    }

    private static ActMap ReplaceNode(ActMap map, MapNodeId target, Func<MapNode, MapNode> replace) =>
        new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(n => n.Id == target ? replace(n) : n)], map.BossNodeId);
}
