using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;
using AstralBreach.TestSupport;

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
        TestCosmetics.InStyle(EliteCosmetic.Value, CosmeticStyle.HaloTorus).UnlockedBy(new BattleTrophyUnlock(TrophyTier.EliteAndBoss)),
        TestCosmetics.InStyle(ApexCosmetic.Value, CosmeticStyle.HexShards).UnlockedBy(new BattleTrophyUnlock(TrophyTier.ApexOrBoss)),
        TestCosmetics.InStyle(BossCosmetic.Value, CosmeticStyle.MoonArcs).UnlockedBy(new BattleTrophyUnlock(TrophyTier.ActBoss)),
        TestCosmetics.InStyle(DepthMastery.Value, CosmeticStyle.PrismFoil).UnlockedBy(new BreachDepthVictoryUnlock(3)),
        TestCosmetics.InStyle(GradeMastery.Value, CosmeticStyle.KineticBands).UnlockedBy(new RunGradeUnlock(RunGrade.S)),
    ];

    [Fact]
    public void NormalEliteOnlyDrawsEliteAndBossDropsAndNeverFallsBackToHigherSources()
    {
        ActMap map = EdgeCaseRun.MapOf(1, MapNodeType.Elite, SectorModifier.None);
        TestContent content = ContentWithCosmetics(map);

        for (ulong seed = 1; seed <= 40; seed++)
        {
            CosmeticDefId? reward = CompleteFirstBattle(map, content, seed, FrozenSet<CosmeticDefId>.Empty).PendingReward!.CosmeticReward;
            if (reward is not null)
            {
                Assert.Equal(EliteCosmetic, reward.Value);
            }
        }

        // Seed 4's trophy roll drops, so with the elite trophy owned the pools above elite are all that is left to draw from.
        const ulong dropping = 4UL;
        Assert.Equal(EliteCosmetic, CompleteFirstBattle(map, content, dropping, FrozenSet<CosmeticDefId>.Empty).PendingReward!.CosmeticReward);
        RunAggregate exhausted = CompleteFirstBattle(map, content, dropping, new HashSet<CosmeticDefId> { EliteCosmetic });
        Assert.Null(exhausted.PendingReward!.CosmeticReward);
    }

    [Fact]
    public void ApexEliteDrawsApexOrBossAndExcludesActBossAndPrestigeDrops()
    {
        ActMap map = EdgeCaseRun.MapOf(1, MapNodeType.Elite, SectorModifier.Overclocked);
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
        ActMap map = TestMaps.Linear(1, (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));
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
        ActMap eliteMap = EdgeCaseRun.MapOf(1, MapNodeType.Elite, SectorModifier.Overclocked);
        TestContent eliteWithCosmetics = ContentWithCosmetics(eliteMap);
        TestContent eliteWithoutCosmetics = eliteWithCosmetics with { Cosmetics = new Dictionary<CosmeticDefId, HeroCosmeticDefinition>() };

        BattleRewardState withDrops = CompleteFirstBattle(eliteMap, eliteWithCosmetics, 2UL, FrozenSet<CosmeticDefId>.Empty).PendingReward!;
        BattleRewardState withoutDrops = CompleteFirstBattle(eliteMap, eliteWithoutCosmetics, 2UL, FrozenSet<CosmeticDefId>.Empty).PendingReward!;
        Assert.Equal(withoutDrops.CardDraft.Choices, withDrops.CardDraft.Choices);
        Assert.Equal<int>(withoutDrops.CardDraft.UpgradeLevels, withDrops.CardDraft.UpgradeLevels);
        Assert.Equal(withoutDrops.MajorSpoils, withDrops.MajorSpoils);

        ActMap bossMap = TestMaps.Linear(1, (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));
        TestContent bossContent = ContentWithCosmetics(bossMap);
        ActTransitionState bossUnowned = CompleteFirstBattle(bossMap, bossContent, 77UL, FrozenSet<CosmeticDefId>.Empty).PendingActTransition!;
        ActTransitionState bossAllOwned = CompleteFirstBattle(bossMap, bossContent, 77UL, new HashSet<CosmeticDefId> { EliteCosmetic, ApexCosmetic, BossCosmetic }).PendingActTransition!;
        Assert.Equal(bossUnowned.RelicChoices, bossAllOwned.RelicChoices);
    }

    [Fact]
    public void AnEliteLeansTowardsMythicTrophiesWhereDropsLeanRarerAndAnApexEliteInEveryAct()
    {
        int[] acts = [.. Enumerable.Range(RunActs.First, RunActs.Total)];
        int plainAct = acts.Last(static act => !RarerDrops.LeanIn(act));
        int rarerAct = acts.First(static act => RarerDrops.LeanIn(act));

        double plainActElite = MythicShareOfEliteDrops(plainAct, SectorModifier.None);
        double rarerActElite = MythicShareOfEliteDrops(rarerAct, SectorModifier.None);
        double plainActApex = MythicShareOfEliteDrops(plainAct, SectorModifier.Overclocked);

        Assert.True(plainActElite < 0.5, $"A plain-act elite drops mythic trophies {plainActElite:P0} of the time.");
        Assert.True(rarerActElite > 0.5, $"A rarer-act elite drops mythic trophies {rarerActElite:P0} of the time.");
        Assert.True(plainActApex > 0.5, $"A plain-act apex elite drops mythic trophies {plainActApex:P0} of the time.");
    }

    private static double MythicShareOfEliteDrops(int actNumber, SectorModifier modifier)
    {
        var mythic = new CosmeticDefId("cos_mythic");
        IReadOnlyList<HeroCosmeticDefinition> pool =
        [
            TestCosmetics.InStyle(mythic.Value, CosmeticStyle.HaloTorus).OfRarity(CosmeticRarity.Mythic),
            TestCosmetics.InStyle("cos_uncommon", CosmeticStyle.HexShards).OfRarity(CosmeticRarity.Uncommon),
        ];
        ActMap map = EdgeCaseRun.MapOf(actNumber, MapNodeType.Elite, modifier);
        TestContent content = ContentWithCosmetics(map, pool);
        int drops = 0;
        int mythicDrops = 0;
        for (ulong seed = 1; seed <= 400; seed++)
        {
            CosmeticDefId? reward = CompleteFirstBattle(map, content, seed, FrozenSet<CosmeticDefId>.Empty).PendingReward!.CosmeticReward;
            drops += reward is null ? 0 : 1;
            mythicDrops += reward == mythic ? 1 : 0;
        }

        Assert.True(drops > 20, $"Only {drops} of 400 elites dropped a trophy.");
        return (double)mythicDrops / drops;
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

    private static TestContent ContentWithCosmetics(ActMap map) => ContentWithCosmetics(map, MixedPool);

    private static TestContent ContentWithCosmetics(ActMap map, IReadOnlyList<HeroCosmeticDefinition> pool)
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
            Cosmetics = pool.ToDictionary(static c => c.Id),
        };
    }
}
