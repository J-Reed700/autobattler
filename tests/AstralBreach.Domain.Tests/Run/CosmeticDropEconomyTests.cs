using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class CosmeticDropEconomyTests
{
    private static readonly CosmeticDefId EliteCosmetic = new("cos_elite");
    private static readonly CosmeticDefId ApexCosmetic = new("cos_apex");
    private static readonly CosmeticDefId BossCosmetic = new("cos_boss");
    private static readonly CosmeticDefId DepthMastery = new("cos_depth");
    private static readonly CosmeticDefId GradeMastery = new("cos_grade");

    private static readonly IReadOnlyList<HeroCosmeticDefinition> MixedPool =
    [
        Make(EliteCosmetic, CosmeticSlot.Crown, CosmeticStyle.HaloTorus, CosmeticUnlockRule.EliteAndBoss),
        Make(ApexCosmetic, CosmeticSlot.Aura, CosmeticStyle.HexShards, CosmeticUnlockRule.ApexOrBoss),
        Make(BossCosmetic, CosmeticSlot.Mantle, CosmeticStyle.MoonArcs, CosmeticUnlockRule.ActBoss),
        Make(DepthMastery, CosmeticSlot.Frame, CosmeticStyle.PrismFoil, CosmeticUnlockRule.ForBreachDepthVictory(3)),
        Make(GradeMastery, CosmeticSlot.Aura, CosmeticStyle.KineticBands, CosmeticUnlockRule.ForRunGrade(RunGrade.S)),
    ];

    [Fact]
    public void NormalEliteOnlyDrawsEliteAndBossDropsAndNeverFallsBackToHigherSources()
    {
        ActMap map = MapOf(MapNodeType.Elite, SectorModifier.None);
        TestContent content = ContentWithCosmetics(map);

        for (ulong seed = 1; seed <= 40; seed++)
        {
            CosmeticDefId? reward = CompleteFirstBattle(map, content, seed, FrozenSet<CosmeticDefId>.Empty).PendingReward!.CosmeticReward;
            if (reward is not null)
            {
                Assert.Equal(EliteCosmetic, reward.Value);
            }
        }

        // Seed 2 rolls a drop on Elite; with EliteCosmetic owned, higher-tier sources must not drop.
        RunAggregate exhausted = CompleteFirstBattle(map, content, 2UL, new HashSet<CosmeticDefId> { EliteCosmetic });
        Assert.Null(exhausted.PendingReward!.CosmeticReward);
    }

    [Fact]
    public void ApexEliteDrawsApexOrBossAndExcludesActBossAndPrestigeDrops()
    {
        ActMap map = MapOf(MapNodeType.Elite, SectorModifier.Overclocked);
        TestContent content = ContentWithCosmetics(map);
        var ownedElite = new HashSet<CosmeticDefId> { EliteCosmetic };

        CosmeticDefId? picked = CompleteFirstBattle(map, content, 2UL, ownedElite).PendingReward!.CosmeticReward;
        Assert.Equal(ApexCosmetic, picked);

        var ownedEliteAndApex = new HashSet<CosmeticDefId> { EliteCosmetic, ApexCosmetic };
        Assert.Null(CompleteFirstBattle(map, content, 2UL, ownedEliteAndApex).PendingReward!.CosmeticReward);
    }

    [Fact]
    public void BossDrawsActBossDropsButNeverPrestigeMasteryUnlocks()
    {
        ActMap map = MapOf(MapNodeType.Boss, SectorModifier.None);
        TestContent content = ContentWithCosmetics(map);
        var ownedEliteAndApex = new HashSet<CosmeticDefId> { EliteCosmetic, ApexCosmetic };

        RunAggregate wonBoss = CompleteFirstBattle(map, content, 77UL, ownedEliteAndApex);
        Assert.Equal(BossCosmetic, wonBoss.PendingActTransition!.CosmeticReward);

        var allBattleDropsOwned = new HashSet<CosmeticDefId> { EliteCosmetic, ApexCosmetic, BossCosmetic };
        RunAggregate exhausted = CompleteFirstBattle(map, content, 77UL, allBattleDropsOwned);
        Assert.Null(exhausted.PendingActTransition!.CosmeticReward);
    }

    [Fact]
    public void CosmeticOwnershipDoesNotShiftCardRelicItemOrBossRelicRng()
    {
        ActMap eliteMap = MapOf(MapNodeType.Elite, SectorModifier.Overclocked);
        TestContent eliteWithCosmetics = ContentWithCosmetics(eliteMap);
        TestContent eliteWithoutCosmetics = eliteWithCosmetics with { Cosmetics = new Dictionary<CosmeticDefId, HeroCosmeticDefinition>() };

        BattleRewardState withDrops = CompleteFirstBattle(eliteMap, eliteWithCosmetics, 2UL, FrozenSet<CosmeticDefId>.Empty).PendingReward!;
        BattleRewardState withoutDrops = CompleteFirstBattle(eliteMap, eliteWithoutCosmetics, 2UL, FrozenSet<CosmeticDefId>.Empty).PendingReward!;
        Assert.Equal(withoutDrops.CardDraft.Choices, withDrops.CardDraft.Choices);
        Assert.Equal<int>(withoutDrops.CardDraft.UpgradeLevels, withDrops.CardDraft.UpgradeLevels);
        Assert.Equal(withoutDrops.MajorSpoils, withDrops.MajorSpoils);

        ActMap bossMap = MapOf(MapNodeType.Boss, SectorModifier.None);
        TestContent bossContent = ContentWithCosmetics(bossMap);
        ActTransitionState bossUnowned = CompleteFirstBattle(bossMap, bossContent, 77UL, FrozenSet<CosmeticDefId>.Empty).PendingActTransition!;
        ActTransitionState bossAllOwned = CompleteFirstBattle(bossMap, bossContent, 77UL, new HashSet<CosmeticDefId> { EliteCosmetic, ApexCosmetic, BossCosmetic }).PendingActTransition!;
        Assert.Equal(bossUnowned.RelicChoices, bossAllOwned.RelicChoices);
    }

    private static RunAggregate CompleteFirstBattle(
        ActMap map,
        TestContent content,
        ulong seed,
        IReadOnlySet<CosmeticDefId> owned)
    {
        RunAggregate run = EdgeCaseRun.Start(map, content, seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(EdgeCaseRun.FirstRoomId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, owned));
        return run;
    }

    private static ActMap MapOf(MapNodeType firstType, SectorModifier modifier)
    {
        var first = new MapNode(
            EdgeCaseRun.FirstRoomId,
            new MapNodePlacement(0, 0),
            firstType,
            new EncounterDefId(firstType == MapNodeType.Boss ? "enc_boss" : "enc_elite"),
            EventId: null,
            NextNodeIds: firstType == MapNodeType.Boss ? [] : [new MapNodeId(2)],
            Modifier: modifier);
        if (firstType == MapNodeType.Boss)
        {
            return new ActMap(1, 1, 1, [first], EdgeCaseRun.FirstRoomId);
        }

        var boss = new MapNode(
            new MapNodeId(2),
            new MapNodePlacement(1, 0),
            MapNodeType.Boss,
            new EncounterDefId("enc_boss"),
            EventId: null,
            NextNodeIds: []);
        return new ActMap(1, 2, 1, [first, boss], boss.Id);
    }

    private static TestContent ContentWithCosmetics(ActMap map)
    {
        RelicDefinition[] relics =
        [
            .. EdgeCaseRun.Relics,
            new(new RelicDefId("relic_boss_a"), "Boss A", "Desc", FactionTags.Neutral, Trigger: null, RelicRarity.Boss),
            new(new RelicDefId("relic_boss_b"), "Boss B", "Desc", FactionTags.Neutral, Trigger: null, RelicRarity.Boss),
            new(new RelicDefId("relic_boss_c"), "Boss C", "Desc", FactionTags.Neutral, Trigger: null, RelicRarity.Boss),
        ];
        CardDefinition[] cards =
        [
            .. EdgeCaseRun.Cards,
            EdgeCaseRun.OrderCard("card_common", CardRarity.Common),
            EdgeCaseRun.OrderCard("card_rare", CardRarity.Rare),
            EdgeCaseRun.OrderCard("card_heroic", CardRarity.Heroic),
        ];
        return TestContent.ForRun(EdgeCaseRun.Commander, EdgeCaseRun.CommanderUnit, cards, relics, map) with
        {
            Cosmetics = MixedPool.ToDictionary(static c => c.Id),
        };
    }

    private static HeroCosmeticDefinition Make(
        CosmeticDefId id,
        CosmeticSlot slot,
        CosmeticStyle style,
        CosmeticUnlockRule unlock) => new(
            id,
            id.Value,
            "Test.",
            slot,
            CosmeticRarity.Rare,
            new CosmeticLook(style, HexColor.Parse("#FFFFFF"), HexColor.Parse("#000000")),
            new CosmeticAcquisition(CosmeticSetId.CitadelCommand, unlock));
}
