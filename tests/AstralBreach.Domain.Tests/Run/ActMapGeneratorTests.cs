using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class ActMapGeneratorTests
{
    private static readonly IReadOnlyList<EncounterDefinition> TestEncounters =
    [
        new EncounterDefinition(new EncounterDefId("skirmish_1"), "Skirmish 1", false, [], EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("skirmish_2"), "Skirmish 2", false, [], EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("skirmish_3"), "Skirmish 3", false, [], EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("elite_1"), "Elite 1", false, [], EncounterTier.Elite),
        new EncounterDefinition(new EncounterDefId("elite_2"), "Elite 2", false, [], EncounterTier.Elite),
        new EncounterDefinition(new EncounterDefId("boss_1"), "Boss 1", true, [], EncounterTier.Boss)
    ];

    private static readonly IReadOnlyList<AnomalyEventDefinition> TestEvents =
    [
        new AnomalyEventDefinition(
            new AnomalyEventDefId("anomaly_1"),
            "Void Altar",
            "An eerie altar.",
            [new AnomalyChoiceDefinition("Leave", "You move on.")]),
        new AnomalyEventDefinition(
            new AnomalyEventDefId("anomaly_2"),
            "Fractured Obelisk",
            "An ancient obelisk.",
            [new AnomalyChoiceDefinition("Study", "You learn nothing.")])
    ];

    [Fact]
    public void GenerateIsDeterministicForSameActAndSeed()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        ActMap mapA = generator.Generate(1, 0xCAFEBABE_12345678UL, TestEncounters, TestEvents);
        ActMap mapB = generator.Generate(1, 0xCAFEBABE_12345678UL, TestEncounters, TestEvents);

        Assert.Equal(mapA.ActNumber, mapB.ActNumber);
        Assert.Equal(mapA.TotalFloors, mapB.TotalFloors);
        Assert.Equal(mapA.LanesPerFloor, mapB.LanesPerFloor);
        Assert.Equal(mapA.BossNodeId, mapB.BossNodeId);
        Assert.Equal(mapA.Nodes.Count, mapB.Nodes.Count);

        for (int i = 0; i < mapA.Nodes.Count; i++)
        {
            MapNode a = mapA.Nodes[i];
            MapNode b = mapB.Nodes[i];

            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.Floor, b.Floor);
            Assert.Equal(a.Lane, b.Lane);
            Assert.Equal(a.NodeType, b.NodeType);
            Assert.Equal(a.Modifier, b.Modifier);
            Assert.Equal(a.JitterX, b.JitterX);
            Assert.Equal(a.JitterY, b.JitterY);
            Assert.Equal(a.EncounterId, b.EncounterId);
            Assert.Equal(a.EventId, b.EventId);
            Assert.Equal(a.NextNodeIds, b.NextNodeIds);
        }
    }

    [Fact]
    public void GenerateProducesDifferentMapsForDifferentSeedsOrActs()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        ActMap seed1Act1 = generator.Generate(1, 1001UL, TestEncounters, TestEvents);
        ActMap seed2Act1 = generator.Generate(1, 2002UL, TestEncounters, TestEvents);
        ActMap seed1Act2 = generator.Generate(2, 1001UL, TestEncounters, TestEvents);

        Assert.NotEqual(SerializeSignature(seed1Act1), SerializeSignature(seed2Act1));
        Assert.NotEqual(SerializeSignature(seed1Act1), SerializeSignature(seed1Act2));
    }

    [Fact]
    public void StructuralInvariantsHoldAcrossTwentyFiveSeeds()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        for (ulong seed = 1; seed <= 25; seed++)
        {
            ActMap map = generator.Generate(1, seed, TestEncounters, TestEvents);

            Assert.Equal(ActMapGenerator.DefaultTotalFloors, map.TotalFloors);
            Assert.Equal(ActMapGenerator.DefaultLanesPerFloor, map.LanesPerFloor);

            // Floor 0: 3 or 4 Skirmish nodes.
            IReadOnlyList<MapNode> floor0 = map.GetFloorNodes(0);
            Assert.InRange(floor0.Count, 3, 4);
            Assert.All(floor0, static n => Assert.Equal(MapNodeType.Skirmish, n.NodeType));

            // Floor 1: no Elite nodes.
            IReadOnlyList<MapNode> floor1 = map.GetFloorNodes(1);
            Assert.All(floor1, static n => Assert.NotEqual(MapNodeType.Elite, n.NodeType));

            // Floor 6: all mid-act TreasureVault nodes.
            IReadOnlyList<MapNode> floor6 = map.GetFloorNodes(ActMapGenerator.MidActVaultFloor);
            Assert.NotEmpty(floor6);
            Assert.All(floor6, static n => Assert.Equal(MapNodeType.TreasureVault, n.NodeType));

            // Floor 10: all pre-boss ForgeCamp nodes.
            IReadOnlyList<MapNode> floor10 = map.GetFloorNodes(ActMapGenerator.PreBossForgeFloor);
            Assert.NotEmpty(floor10);
            Assert.All(floor10, static n => Assert.Equal(MapNodeType.ForgeCamp, n.NodeType));

            // Floor 11: 1 Boss node matching BossNodeId.
            IReadOnlyList<MapNode> floor11 = map.GetFloorNodes(ActMapGenerator.BossFloor);
            MapNode boss = Assert.Single(floor11);
            Assert.Equal(MapNodeType.Boss, boss.NodeType);
            Assert.Equal(map.BossNodeId, boss.Id);
            Assert.Empty(boss.NextNodeIds);

            // At least 1 Overclocked Apex Elite and at least 2 ArmoryRelays.
            Assert.Contains(map.Nodes, static n => n.NodeType == MapNodeType.Elite && n.Modifier == SectorModifier.Overclocked);
            Assert.True(map.Nodes.Count(static n => n.NodeType == MapNodeType.ArmoryRelay) >= ActDensityBudgetRule.MinArmoryRelays);

            // Track incoming parent counts for every node.
            var parentCounts = new Dictionary<MapNodeId, int>(map.Nodes.Count);
            foreach (MapNode node in map.Nodes)
            {
                parentCounts[node.Id] = 0;
            }

            foreach (MapNode node in map.Nodes)
            {
                if (node.Floor < ActMapGenerator.BossFloor)
                {
                    Assert.True(node.NextNodeIds.Count >= 1, $"Seed {seed}: Node {node.Id} on floor {node.Floor} has no outgoing edges.");
                }

                foreach (MapNodeId childId in node.NextNodeIds)
                {
                    MapNode child = map.GetNode(childId);
                    Assert.Equal(node.Floor + 1, child.Floor);
                    parentCounts[childId]++;

                    if (node.NodeType == MapNodeType.Elite)
                    {
                        Assert.NotEqual(MapNodeType.Elite, child.NodeType);
                    }
                }

                switch (node.NodeType)
                {
                    case MapNodeType.Skirmish:
                    case MapNodeType.Elite:
                    case MapNodeType.Boss:
                        Assert.NotNull(node.EncounterId);
                        Assert.Null(node.EventId);
                        break;

                    case MapNodeType.AnomalyShrine:
                        Assert.NotNull(node.EventId);
                        Assert.Null(node.EncounterId);
                        break;

                    case MapNodeType.ForgeCamp:
                    case MapNodeType.VoidMarket:
                    case MapNodeType.TreasureVault:
                    case MapNodeType.ArmoryRelay:
                        Assert.Null(node.EncounterId);
                        Assert.Null(node.EventId);
                        break;

                    default:
                        Assert.Fail($"Unexpected MapNodeType '{node.NodeType}'.");
                        break;
                }
            }

            // Every node on floors 1..BossFloor has at least 1 parent.
            for (int f = 1; f <= ActMapGenerator.BossFloor; f++)
            {
                foreach (MapNode node in map.GetFloorNodes(f))
                {
                    Assert.True(parentCounts[node.Id] >= 1, $"Seed {seed}: Node {node.Id} on floor {f} has no incoming parent.");
                }
            }

            // Zero crossing edges.
            for (int f = 0; f < ActMapGenerator.BossFloor; f++)
            {
                IReadOnlyList<MapNode> floorNodes = map.GetFloorNodes(f);
                for (int i = 0; i < floorNodes.Count; i++)
                {
                    for (int j = i + 1; j < floorNodes.Count; j++)
                    {
                        MapNode a = floorNodes[i];
                        MapNode b = floorNodes[j];
                        Assert.True(a.Lane < b.Lane);

                        int maxChildLaneA = a.NextNodeIds.Max(id => map.GetNode(id).Lane);
                        int minChildLaneB = b.NextNodeIds.Min(id => map.GetNode(id).Lane);

                        Assert.True(
                            maxChildLaneA <= minChildLaneB,
                            $"Seed {seed} floor {f}: crossing edge between lane {a.Lane} (max child {maxChildLaneA}) and lane {b.Lane} (min child {minChildLaneB}).");
                    }
                }
            }
        }
    }

    [Fact]
    public void AllRulesHoldAcrossTwoHundredSeeds()
    {
        ActMapRuleValidator validator = ActMapRuleValidator.ForPlayableMaps();
        var generator = new ActMapGenerator(validator);

        for (ulong seed = 1; seed <= 200; seed++)
        {
            ActMap map = generator.Generate(1, seed, TestEncounters, TestEvents);
            ActMapValidationResult result = validator.Validate(map);

            Assert.True(
                result.IsValid,
                $"Seed {seed} failed validation: {string.Join("; ", result.Violations.Select(static v => $"{v.RuleName}: {v.Message}"))}");
            Assert.Empty(result.Violations);
        }
    }

    [Fact]
    public void BaselineCraftedMapPassesAllRules()
    {
        ActMapRuleValidator validator = ActMapRuleValidator.ForPlayableMaps();
        ActMap map = BuildCraftedMap();

        ActMapValidationResult result = validator.Validate(map);

        Assert.True(result.IsValid, string.Join("; ", result.Violations.Select(static v => $"{v.RuleName}: {v.Message}")));
        Assert.Empty(result.Violations);
    }

    [Fact]
    public void TopologicalIntegrityRuleRejectsCrossingEdgesOrphansDeadEndsAndDisconnectedPreBoss()
    {
        var rule = new TopologicalIntegrityRule();

        ActMap crossingMap = BuildCraftedMap(overrideNext: (floor, lane) => (floor, lane) switch
        {
            (0, 0) => [NodeId(1, 1)],
            (0, 1) => [NodeId(1, 0)],
            _ => null
        });
        AssertRuleFails(rule, crossingMap, "Crossing");

        ActMap orphanMap = BuildCraftedMap(overrideNext: (floor, lane) => (floor, lane) switch
        {
            (0, 2) => [NodeId(1, 1)],
            _ => null
        });
        AssertRuleFails(rule, orphanMap, "no incoming parent");

        ActMap deadEndMap = BuildCraftedMap(overrideNext: (floor, lane) => (floor, lane) switch
        {
            (9, 2) => [],
            _ => null
        });
        AssertRuleFails(rule, deadEndMap, "no outgoing edges");

        ActMap disconnectedPreBoss = BuildCraftedMap(overrideNext: (floor, lane) => (floor, lane) switch
        {
            (10, 2) => [],
            _ => null
        });
        AssertRuleFails(rule, disconnectedPreBoss, "does not connect to Boss");
    }

    [Fact]
    public void FloorRoleConstraintRuleRejectsViolatingFloorAssignments()
    {
        var rule = new FloorRoleConstraintRule();

        ActMap badFloor0 = BuildCraftedMap(overrideType: (f, l) => (f, l) == (0, 0) ? MapNodeType.AnomalyShrine : null);
        AssertRuleFails(rule, badFloor0, "Floor 0");

        ActMap badFloor1 = BuildCraftedMap(overrideType: (f, l) => (f, l) == (1, 0) ? MapNodeType.VoidMarket : null);
        AssertRuleFails(rule, badFloor1, "Floor 1");

        ActMap badFloor2 = BuildCraftedMap(overrideType: (f, l) => (f, l) == (2, 1) ? MapNodeType.Elite : null);
        AssertRuleFails(rule, badFloor2, "Floor 2");

        ActMap badVaultFloor = BuildCraftedMap(overrideType: (f, l) => (f, l) == (6, 1) ? MapNodeType.Skirmish : null);
        AssertRuleFails(rule, badVaultFloor, "Floor 6");

        ActMap forgeOnFloor9 = BuildCraftedMap(overrideType: (f, l) => (f, l) == (9, 1) ? MapNodeType.ForgeCamp : null);
        AssertRuleFails(rule, forgeOnFloor9, "Floor 9");

        ActMap badFloor10 = BuildCraftedMap(overrideType: (f, l) => (f, l) == (10, 0) ? MapNodeType.Skirmish : null);
        AssertRuleFails(rule, badFloor10, "Floor 10");
    }

    [Fact]
    public void NoConsecutiveSpecialNodesRuleRejectsAdjacentIdenticalSpecialNodes()
    {
        var rule = new NoConsecutiveSpecialNodesRule();

        ActMap consecutiveMarkets = BuildCraftedMap(overrideType: (f, l) => (f, l) == (3, 0) ? MapNodeType.VoidMarket : null);
        AssertRuleFails(rule, consecutiveMarkets, "Consecutive VoidMarket");

        ActMap consecutiveElites = BuildCraftedMap(overrideType: (f, l) => (f, l) == (4, 1) ? MapNodeType.Elite : null);
        AssertRuleFails(rule, consecutiveElites, "Consecutive Elite");

        ActMap consecutiveForges = BuildCraftedMap(overrideType: (f, l) => (f, l) == (5, 0) ? MapNodeType.ForgeCamp : null);
        AssertRuleFails(rule, consecutiveForges, "Consecutive ForgeCamp");

        ActMap consecutiveArmories = BuildCraftedMap(overrideType: (f, l) => (f, l) == (8, 0) ? MapNodeType.ArmoryRelay : null);
        AssertRuleFails(rule, consecutiveArmories, "Consecutive ArmoryRelay");
    }

    [Fact]
    public void GenerateThrowsInvalidOperationExceptionWhenValidatorCannotBeSatisfied()
    {
        var impossibleValidator = new ActMapRuleValidator([new AlwaysFailRule()]);
        var generator = new ActMapGenerator(impossibleValidator);

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
            () => generator.Generate(1, 42UL, TestEncounters, TestEvents));

        Assert.Contains("AlwaysFail", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GenerateIsolatesEncountersByActNumberAndSatisfiesAllRulesAcrossActs()
    {
        ActMapRuleValidator validator = ActMapRuleValidator.ForPlayableMaps();
        var generator = new ActMapGenerator(validator);

        IReadOnlyList<EncounterDefinition> multiActEncounters =
        [
            new EncounterDefinition(new EncounterDefId("a1_skirmish_1"), "A1 Skirmish 1", false, [], EncounterTier.Skirmish, ActNumber: 1),
            new EncounterDefinition(new EncounterDefId("a1_skirmish_2"), "A1 Skirmish 2", false, [], EncounterTier.Skirmish, ActNumber: 1),
            new EncounterDefinition(new EncounterDefId("a1_elite_1"), "A1 Elite 1", false, [], EncounterTier.Elite, ActNumber: 1),
            new EncounterDefinition(new EncounterDefId("a1_boss_1"), "A1 Boss", true, [], EncounterTier.Boss, ActNumber: 1),

            new EncounterDefinition(new EncounterDefId("a2_skirmish_1"), "A2 Skirmish 1", false, [], EncounterTier.Skirmish, ActNumber: 2),
            new EncounterDefinition(new EncounterDefId("a2_skirmish_2"), "A2 Skirmish 2", false, [], EncounterTier.Skirmish, ActNumber: 2),
            new EncounterDefinition(new EncounterDefId("a2_elite_1"), "A2 Elite 1", false, [], EncounterTier.Elite, ActNumber: 2),
            new EncounterDefinition(new EncounterDefId("a2_boss_1"), "A2 Boss", true, [], EncounterTier.Boss, ActNumber: 2),

            new EncounterDefinition(new EncounterDefId("a3_skirmish_1"), "A3 Skirmish 1", false, [], EncounterTier.Skirmish, ActNumber: 3),
            new EncounterDefinition(new EncounterDefId("a3_skirmish_2"), "A3 Skirmish 2", false, [], EncounterTier.Skirmish, ActNumber: 3),
            new EncounterDefinition(new EncounterDefId("a3_elite_1"), "A3 Elite 1", false, [], EncounterTier.Elite, ActNumber: 3),
            new EncounterDefinition(new EncounterDefId("a3_boss_1"), "A3 Boss", true, [], EncounterTier.Boss, ActNumber: 3)
        ];

        var byId = multiActEncounters.ToDictionary(static e => e.Id);

        for (int act = 1; act <= 3; act++)
        {
            for (ulong seed = 1; seed <= 10; seed++)
            {
                ActMap map = generator.Generate(act, seed, multiActEncounters, TestEvents);
                Assert.Equal(act, map.ActNumber);

                ActMapValidationResult validation = validator.Validate(map);
                Assert.True(
                    validation.IsValid,
                    $"Act {act} seed {seed} failed validation: {string.Join("; ", validation.Violations.Select(static v => $"{v.RuleName}: {v.Message}"))}");

                foreach (MapNode node in map.Nodes)
                {
                    if (node.EncounterId.HasValue)
                    {
                        EncounterDefinition encounter = byId[node.EncounterId.Value];
                        Assert.Equal(act, encounter.ActNumber);
                    }
                }
            }
        }
    }

    private sealed class AlwaysFailRule : IActMapRule
    {
        public string Name => "AlwaysFail";

        public void Validate(ActMap map, List<ActMapRuleViolation> violations)
        {
            violations.Add(new ActMapRuleViolation(Name, "Forced failure for orchestrator test."));
        }
    }

    private static void AssertRuleFails(IActMapRule rule, ActMap map, string expectedSubstring)
    {
        var violations = new List<ActMapRuleViolation>();
        rule.Validate(map, violations);

        Assert.NotEmpty(violations);
        Assert.Contains(violations, v => v.Message.Contains(expectedSubstring, StringComparison.Ordinal));
    }

    private static MapNodeId NodeId(int floor, int lane) =>
        floor == ActMapGenerator.BossFloor ? new MapNodeId(34) : new MapNodeId((floor * 3) + lane + 1);

    private static ActMap BuildCraftedMap(
        Func<int, int, MapNodeType?>? overrideType = null,
        Func<int, int, IReadOnlyList<MapNodeId>?>? overrideNext = null)
    {
        MapNodeType[,] defaults =
        {
            { MapNodeType.Skirmish, MapNodeType.Skirmish, MapNodeType.Skirmish },           // 0
            { MapNodeType.Skirmish, MapNodeType.AnomalyShrine, MapNodeType.Skirmish },      // 1
            { MapNodeType.VoidMarket, MapNodeType.Skirmish, MapNodeType.ForgeCamp },        // 2
            { MapNodeType.Skirmish, MapNodeType.Elite, MapNodeType.Skirmish },              // 3
            { MapNodeType.ForgeCamp, MapNodeType.VoidMarket, MapNodeType.ArmoryRelay },     // 4
            { MapNodeType.Skirmish, MapNodeType.Skirmish, MapNodeType.AnomalyShrine },      // 5
            { MapNodeType.TreasureVault, MapNodeType.TreasureVault, MapNodeType.TreasureVault }, // 6
            { MapNodeType.ArmoryRelay, MapNodeType.Elite, MapNodeType.Skirmish },           // 7
            { MapNodeType.Skirmish, MapNodeType.AnomalyShrine, MapNodeType.Elite },         // 8
            { MapNodeType.Elite, MapNodeType.Skirmish, MapNodeType.Skirmish },              // 9
            { MapNodeType.ForgeCamp, MapNodeType.ForgeCamp, MapNodeType.ForgeCamp }         // 10
        };

        var nodes = new List<MapNode>(34);
        for (int f = 0; f <= 10; f++)
        {
            for (int l = 0; l < 3; l++)
            {
                MapNodeType type = overrideType?.Invoke(f, l) ?? defaults[f, l];
                IReadOnlyList<MapNodeId> next = overrideNext?.Invoke(f, l)
                    ?? (f < 10 ? [NodeId(f + 1, l)] : [NodeId(11, 2)]);

                EncounterDefId? encounterId = type switch
                {
                    MapNodeType.Skirmish => TestEncounters[0].Id,
                    MapNodeType.Elite => TestEncounters[3].Id,
                    _ => null
                };
                AnomalyEventDefId? eventId = type == MapNodeType.AnomalyShrine ? TestEvents[0].Id : null;
                SectorModifier modifier = f == 9 && l == 0 && type == MapNodeType.Elite
                    ? SectorModifier.Overclocked
                    : SectorModifier.None;

                nodes.Add(new MapNode(NodeId(f, l), f, l, type, encounterId, eventId, next, modifier));
            }
        }

        MapNodeId bossId = NodeId(11, 2);
        MapNodeType bossType = overrideType?.Invoke(11, 2) ?? MapNodeType.Boss;
        IReadOnlyList<MapNodeId> bossNext = overrideNext?.Invoke(11, 2) ?? [];
        nodes.Add(new MapNode(bossId, 11, 2, bossType, TestEncounters[5].Id, null, bossNext));

        return new ActMap(1, ActMapGenerator.DefaultTotalFloors, ActMapGenerator.DefaultLanesPerFloor, nodes, bossId);
    }

    private static string SerializeSignature(ActMap map)
    {
        return string.Join(
            "|",
            map.Nodes.Select(static n =>
                $"{n.Id.Value}:{n.Floor}:{n.Lane}:{n.NodeType}:{n.Modifier}:{n.EncounterId?.Value}:{n.EventId?.Value}:[{string.Join(",", n.NextNodeIds.Select(static id => id.Value))}]"));
    }
}
