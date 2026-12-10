using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>
/// Act 4's three-floor map: what it generates, that the same seed generates it again, and each fault of a generated
/// map broken one way at a time, reported by the rule that pins what is broken.
/// </summary>
public sealed class MythicBreachMapTests
{
    private const string FloorRole = "FloorRoleConstraint";
    private const string DensityBudget = "ActDensityBudget";

    private readonly ActMapRuleValidator _validator = ActMapRuleValidator.ForPlayableMaps();
    private readonly ActMapGenerator _generator;

    public MythicBreachMapTests()
    {
        _generator = new ActMapGenerator(_validator);
    }

    [Fact]
    public void ActFourGeneratesThreeFloorPrepForkVanguardBossLayoutWithoutSkirmishesOrEvents()
    {
        ActMap map = _generator.Generate(RunActs.MythicFinal, 12345UL, GeneratorTestContent.ActFourEncounters, [], GeneratorTestContent.EmptyUnits);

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
        ActMap first = _generator.Generate(RunActs.MythicFinal, 0xABCD1234UL, GeneratorTestContent.ActFourEncounters, [], GeneratorTestContent.EmptyUnits);
        ActMap second = _generator.Generate(RunActs.MythicFinal, 0xABCD1234UL, GeneratorTestContent.ActFourEncounters, [], GeneratorTestContent.EmptyUnits);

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
        EncounterDefinition[] incomplete = [.. GeneratorTestContent.ActFourEncounters.Where(e => e.Tier != missing)];

        InvalidOperationException failure = Assert.Throws<InvalidOperationException>(
            () => _generator.Generate(RunActs.MythicFinal, 1UL, incomplete, [], GeneratorTestContent.EmptyUnits));

        Assert.Contains($"Act 4 has no {missing}", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AVanguardNotOverclockedLeavesTheActWithoutItsApexElite()
    {
        ActMap map = Generated();

        Assert.Equal(
            [$"[{DensityBudget}] Act must contain at least 1 Overclocked Apex Elite."],
            RuleViolations.Of(new ActDensityBudgetRule(), Replaced(map, Vanguard(map) with { Modifier = SectorModifier.None })));
    }

    /// <summary>The boss floor's node is no budgeted room, so an overclocked Elite there stands in for no apex Elite.</summary>
    [Fact]
    public void AnOverclockedEliteInTheBossesPlaceIsNoApexEliteOfTheAct()
    {
        ActMap map = Generated();
        ActMap broken = Replaced(
            Replaced(map, Vanguard(map) with { Modifier = SectorModifier.None }),
            map.GetNode(map.BossNodeId) with { NodeType = MapNodeType.Elite, Modifier = SectorModifier.Overclocked });

        Assert.Equal(
            [$"[{DensityBudget}] Act must contain at least 1 Overclocked Apex Elite."],
            RuleViolations.Of(new ActDensityBudgetRule(), broken));
    }

    [Fact]
    public void APrepFloorWithABattleInTheForgesPlaceIsReported()
    {
        ActMap map = Generated();
        MapNode forge = map.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.ForgeCamp);

        Assert.Equal(
            [$"[{FloorRole}] Floor 0 of the Mythic Breach must hold one ForgeCamp and one VoidMarket."],
            RuleViolations.Of(new FloorRoleConstraintRule(), Replaced(map, forge with { NodeType = MapNodeType.Skirmish })));
    }

    [Fact]
    public void APrepFloorWithAThirdRoomIsReported()
    {
        ActMap map = Generated();

        Assert.Equal(
            [$"[{FloorRole}] Floor 0 of the Mythic Breach must hold one ForgeCamp and one VoidMarket."],
            RuleViolations.Of(new FloorRoleConstraintRule(), WithExtra(map, ActMapLayout.MythicPrepFloor, MapNodeType.ArmoryRelay, Vanguard(map).Id)));
    }

    [Fact]
    public void AVanguardFloorWithARestInTheElitesPlaceIsReported()
    {
        ActMap map = Generated();

        Assert.Equal(
            [$"[{FloorRole}] Floor 1 of the Mythic Breach must hold a single Elite node."],
            RuleViolations.Of(new FloorRoleConstraintRule(), Replaced(map, Vanguard(map) with { NodeType = MapNodeType.ForgeCamp })));
    }

    [Fact]
    public void AVanguardFloorWithASecondEliteIsReported()
    {
        ActMap map = Generated();

        Assert.Equal(
            [$"[{FloorRole}] Floor 1 of the Mythic Breach must hold a single Elite node."],
            RuleViolations.Of(new FloorRoleConstraintRule(), WithExtra(map, ActMapLayout.MythicVanguardFloor, MapNodeType.Elite, map.BossNodeId)));
    }

    [Fact]
    public void ABossOnThePrepFloorIsReportedBeforeThePrepFloorItSpoils()
    {
        ActMap map = Generated();
        MapNode market = map.GetFloorNodes(ActMapLayout.MythicPrepFloor).Single(static n => n.NodeType == MapNodeType.VoidMarket);

        Assert.Equal(
            [
                $"[{FloorRole}] Boss node {market.Id} cannot appear on floor 0.",
                $"[{FloorRole}] Floor 0 of the Mythic Breach must hold one ForgeCamp and one VoidMarket."
            ],
            RuleViolations.Of(new FloorRoleConstraintRule(), Replaced(map, market with { NodeType = MapNodeType.Boss })));
    }

    [Fact]
    public void ABossFloorHoldingAnEliteInTheBossesPlaceIsReported()
    {
        ActMap map = Generated();
        MapNode boss = map.GetNode(map.BossNodeId);

        Assert.Equal(
            [$"[{FloorRole}] Floor 2 node {boss.Id} must be the Boss node ({boss.Id}), found Elite."],
            RuleViolations.Of(new FloorRoleConstraintRule(), Replaced(map, boss with { NodeType = MapNodeType.Elite })));
    }

    private ActMap Generated() => _generator.Generate(
        RunActs.MythicFinal, 77UL, GeneratorTestContent.ActFourEncounters, [], GeneratorTestContent.EmptyUnits);

    private static MapNode Vanguard(ActMap map) => Assert.Single(map.GetFloorNodes(ActMapLayout.MythicVanguardFloor));

    private static ActMap Replaced(ActMap map, MapNode replacement) =>
        new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(n => n.Id == replacement.Id ? replacement : n)], map.BossNodeId);

    // The map with one more node of the type on the floor, in a lane the floor leaves free, leading on to the node named.
    private static ActMap WithExtra(ActMap map, int floor, MapNodeType type, MapNodeId next)
    {
        int lane = Enumerable.Range(0, map.LanesPerFloor).First(free => map.GetFloorNodes(floor).All(n => n.Placement.Lane != free));
        var extra = new MapNode(new MapNodeId(map.Nodes.Max(static n => n.Id.Value) + 1), new MapNodePlacement(floor, lane), type, null, null, [next]);
        return new(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes, extra], map.BossNodeId);
    }
}
