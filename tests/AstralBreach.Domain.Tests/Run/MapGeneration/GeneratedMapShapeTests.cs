using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>The shape every generated act 1 map takes, on each of seeds 1 to 25: its fixed floors, its links and its content.</summary>
public sealed class GeneratedMapShapeTests
{
    public static TheoryData<ulong> Seeds()
    {
        var seeds = new TheoryData<ulong>();
        for (ulong seed = 1; seed <= 25; seed++)
        {
            seeds.Add(seed);
        }

        return seeds;
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheMapIsLaidOutOnTheActGrid(ulong seed)
    {
        ActMap map = Generate(seed);

        Assert.Equal(ActMapGenerator.DefaultTotalFloors, map.TotalFloors);
        Assert.Equal(ActMapGenerator.DefaultLanesPerFloor, map.LanesPerFloor);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheFirstFloorHoldsThreeOrFourSkirmishes(ulong seed)
    {
        IReadOnlyList<MapNode> floor0 = Generate(seed).GetFloorNodes(0);

        Assert.InRange(floor0.Count, 3, 4);
        Assert.All(floor0, static n => Assert.Equal(MapNodeType.Skirmish, n.NodeType));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheSecondFloorHoldsNoElite(ulong seed)
    {
        IReadOnlyList<MapNode> floor1 = Generate(seed).GetFloorNodes(1);

        Assert.All(floor1, static n => Assert.NotEqual(MapNodeType.Elite, n.NodeType));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheVaultFloorHoldsOnlyVaults(ulong seed)
    {
        IReadOnlyList<MapNode> floor6 = Generate(seed).GetFloorNodes(ActMapGenerator.MidActVaultFloor);

        Assert.NotEmpty(floor6);
        Assert.All(floor6, static n => Assert.Equal(MapNodeType.TreasureVault, n.NodeType));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void ThePreBossFloorHoldsOnlyForges(ulong seed)
    {
        IReadOnlyList<MapNode> floor10 = Generate(seed).GetFloorNodes(ActMapGenerator.PreBossForgeFloor);

        Assert.NotEmpty(floor10);
        Assert.All(floor10, static n => Assert.Equal(MapNodeType.ForgeCamp, n.NodeType));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheBossStandsAloneOnTheLastFloor(ulong seed)
    {
        ActMap map = Generate(seed);

        MapNode boss = Assert.Single(map.GetFloorNodes(ActMapGenerator.BossFloor));
        Assert.Equal(MapNodeType.Boss, boss.NodeType);
        Assert.Equal(map.BossNodeId, boss.Id);
        Assert.Empty(boss.NextNodeIds);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void TheActHoldsAnApexEliteAndItsArmories(ulong seed)
    {
        ActMap map = Generate(seed);

        Assert.Contains(map.Nodes, static n => n.NodeType == MapNodeType.Elite && n.Modifier == SectorModifier.Overclocked);
        Assert.True(map.Nodes.Count(static n => n.NodeType == MapNodeType.ArmoryRelay) >= ActDensityBudgetRule.MinArmoryRelays);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EveryNodeBelowTheBossLeadsOneFloorUp(ulong seed)
    {
        ActMap map = Generate(seed);

        foreach (MapNode node in map.Nodes)
        {
            if (node.Placement.Floor < ActMapGenerator.BossFloor)
            {
                Assert.True(node.NextNodeIds.Count >= 1, $"Seed {seed}: Node {node.Id} on floor {node.Placement.Floor} has no outgoing edges.");
            }

            foreach (MapNodeId childId in node.NextNodeIds)
            {
                Assert.Equal(node.Placement.Floor + 1, map.GetNode(childId).Placement.Floor);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void NoEliteLeadsToAnElite(ulong seed)
    {
        ActMap map = Generate(seed);

        foreach (MapNode elite in map.Nodes.Where(static n => n.NodeType == MapNodeType.Elite))
        {
            foreach (MapNodeId childId in elite.NextNodeIds)
            {
                Assert.NotEqual(MapNodeType.Elite, map.GetNode(childId).NodeType);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EachNodeHoldsTheContentOfItsType(ulong seed)
    {
        foreach (MapNode node in Generate(seed).Nodes)
        {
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
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EveryNodeAboveTheFirstFloorHasAParent(ulong seed)
    {
        ActMap map = Generate(seed);
        Dictionary<MapNodeId, int> parentCounts = map.Nodes.SelectMany(static n => n.NextNodeIds).CountBy(static id => id).ToDictionary();

        for (int f = 1; f <= ActMapGenerator.BossFloor; f++)
        {
            foreach (MapNode node in map.GetFloorNodes(f))
            {
                Assert.True(parentCounts.GetValueOrDefault(node.Id) >= 1, $"Seed {seed}: Node {node.Id} on floor {f} has no incoming parent.");
            }
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void NoTwoLinksCross(ulong seed)
    {
        ActMap map = Generate(seed);

        for (int f = 0; f < ActMapGenerator.BossFloor; f++)
        {
            IReadOnlyList<MapNode> floorNodes = map.GetFloorNodes(f);
            for (int i = 0; i < floorNodes.Count; i++)
            {
                for (int j = i + 1; j < floorNodes.Count; j++)
                {
                    MapNode a = floorNodes[i];
                    MapNode b = floorNodes[j];
                    Assert.True(a.Placement.Lane < b.Placement.Lane);

                    int maxChildLaneA = a.NextNodeIds.Max(id => map.GetNode(id).Placement.Lane);
                    int minChildLaneB = b.NextNodeIds.Min(id => map.GetNode(id).Placement.Lane);

                    Assert.True(
                        maxChildLaneA <= minChildLaneB,
                        $"Seed {seed} floor {f}: crossing edge between lane {a.Placement.Lane} (max child {maxChildLaneA}) and lane {b.Placement.Lane} (min child {minChildLaneB}).");
                }
            }
        }
    }

    private static ActMap Generate(ulong seed) =>
        new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps())
            .Generate(1, seed, GeneratorTestContent.Encounters, GeneratorTestContent.Events);
}
