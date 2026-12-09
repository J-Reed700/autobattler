using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>The boss pact: awakening the act's boss before its fight, and the bounty an awakened boss pays when beaten.</summary>
public sealed class BossAwakeningTests
{
    private const ulong Seed = 0xBEEF1234UL;
    private static readonly RelicDefId CommonRelicId = new("relic_pool_1");
    private static readonly RelicDefId RareRelicId = new("relic_pool_2");

    [Fact]
    public void TheActsBossCanBeAwakenedOnceBeforeItsFight()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.First, VanguardWorld.CampaignRelicPool(), Seed);
        Assert.True(run.CanAwakenActBoss());
        Assert.False(BossPact.IsAwakened(Boss(run)));

        Assert.Equal(RunOperationError.None, run.AwakenActBoss());

        Assert.True(BossPact.IsAwakened(Boss(run)));
        Assert.Equal(BossPact.Sector.Modifier, Boss(run).Modifier);
        Assert.False(run.CanAwakenActBoss());
        Assert.Equal(RunOperationError.BossAlreadyAwakened, run.AwakenActBoss());
        Assert.True(BossPact.IsAwakened(Boss(run)));
    }

    [Fact]
    public void TheBossCannotBeAwakenedOnceItsFightHasBegun()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.First, VanguardWorld.CampaignRelicPool(), Seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));

        Assert.False(run.CanAwakenActBoss());
        Assert.Equal(RunOperationError.WrongPhase, run.AwakenActBoss());
        Assert.False(BossPact.IsAwakened(Boss(run)));
    }

    [Fact]
    public void OnlyABossNodeIsAskedWhetherItIsAwakened()
    {
        var skirmish = new MapNode(
            new MapNodeId(7), new MapNodePlacement(Floor: 0, Lane: 0), MapNodeType.Skirmish, new EncounterDefId("enc_any"), EventId: null, NextNodeIds: []);

        Assert.Throws<ArgumentException>(() => BossPact.IsAwakened(skirmish));
    }

    [Fact]
    public void ABossFightIsAwakenedOnlyInThePactsSector()
    {
        var boss = new EncounterDefinition(new EncounterDefId("enc_any_boss"), "Any Boss", Spawns: [], BattlefieldLayout.Standard7x6, EncounterTier.Boss);

        Assert.True(BossPact.IsAwakened(boss, BossPact.Sector.Modifier));
        Assert.False(BossPact.IsAwakened(boss, SectorModifier.None));
        Assert.False(BossPact.IsAwakened(boss, SectorModifier.IonStorm));
    }

    [Fact]
    public void OnlyABossFightIsAskedWhetherItIsAwakened()
    {
        var elite = new EncounterDefinition(new EncounterDefId("enc_any_elite"), "Any Elite", Spawns: [], BattlefieldLayout.Standard7x6, EncounterTier.Elite);

        Assert.Throws<ArgumentException>(() => BossPact.IsAwakened(elite, BossPact.Sector.Modifier));
    }

    [Fact]
    public void BeatingAnAwakenedBossPaysItsRaisedSalvageAndAnUnownedRelic()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.First, VanguardWorld.CampaignRelicPool(), Seed);
        int salvageBefore = run.Salvage;
        RelicDefId[] ownedBefore = [.. run.Relics];
        Assert.Equal(RunOperationError.None, run.AwakenActBoss());
        MapNode boss = Boss(run);

        WinTheBossFight(run);

        ActTransitionState transition = Assert.IsType<ActTransitionState>(run.PendingActTransition);
        int bossSalvage = BattleSalvage.ForBoss(boss, RunActs.First);
        Assert.True(bossSalvage > BattleSalvage.ForBoss(boss with { Modifier = SectorModifier.None }, RunActs.First));
        Assert.Equal(bossSalvage, transition.Awards.SalvageAwarded);
        AwakenedBossBounty bounty = Assert.IsType<AwakenedBossBounty>(transition.Awards.AwakenedBounty);
        RelicDefId relic = Assert.IsType<RelicDefId>(bounty.RelicId);
        Assert.DoesNotContain(relic, ownedBefore);
        Assert.Contains(relic, run.Relics);
        Assert.DoesNotContain(relic, transition.RelicChoices);
        Assert.Equal(0, bounty.Salvage);
        Assert.Equal(salvageBefore + bossSalvage, run.Salvage);
    }

    [Fact]
    public void OnceEveryRelicIsOwnedTheBountyPaysSalvageInTheRelicsPlace()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.First, OnlyTheStarterRelic(), Seed);
        int salvageBefore = run.Salvage;
        RelicDefId[] ownedBefore = [.. run.Relics];
        Assert.Equal(RunOperationError.None, run.AwakenActBoss());
        MapNode boss = Boss(run);

        WinTheBossFight(run);

        AwakenedBossBounty bounty = Assert.IsType<AwakenedBossBounty>(run.PendingActTransition?.Awards.AwakenedBounty);
        Assert.Null(bounty.RelicId);
        Assert.Equal(AwakenedBossBounty.SalvageInPlaceOfRelic, bounty.Salvage);
        Assert.True(bounty.Salvage > 0);
        Assert.Equal(salvageBefore + BattleSalvage.ForBoss(boss, RunActs.First) + bounty.Salvage, run.Salvage);
        Assert.Equal(ownedBefore, run.Relics);
    }

    [Fact]
    public void BeatingABossLeftAsleepPaysNoBounty()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.First, VanguardWorld.CampaignRelicPool(), Seed);
        int salvageBefore = run.Salvage;
        RelicDefId[] ownedBefore = [.. run.Relics];
        MapNode boss = Boss(run);

        WinTheBossFight(run);

        ActTransitionState transition = Assert.IsType<ActTransitionState>(run.PendingActTransition);
        Assert.Null(transition.Awards.AwakenedBounty);
        Assert.Equal(BattleSalvage.ForBoss(boss, RunActs.First), transition.Awards.SalvageAwarded);
        Assert.Equal(salvageBefore + transition.Awards.SalvageAwarded, run.Salvage);
        Assert.Equal(ownedBefore, run.Relics);
    }

    [Fact]
    public void AnAwakenedLastActBossPaysItsBountyAsItWinsTheRun()
    {
        RunAggregate run = StartOnTheBossMap(RunActs.Total, VanguardWorld.CampaignRelicPool(), Seed);
        int salvageBefore = run.Salvage;
        int relicsBefore = run.Relics.Count;
        Assert.Equal(RunOperationError.None, run.AwakenActBoss());
        MapNode boss = Boss(run);

        WinTheBossFight(run);

        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.Equal(RunVictoryTier.VoidAscendant, run.VictoryTier);
        Assert.Equal(salvageBefore + BattleSalvage.ForBoss(boss, RunActs.Total), run.Salvage);
        Assert.Equal(relicsBefore + 1, run.Relics.Count);
    }

    /// <summary>
    /// With one rare and one common relic left to grant, the bounty grants the rare one at least twice as often as the
    /// common one over many seeds; an even draw would grant each about as often.
    /// </summary>
    [Fact]
    public void TheBountyFavoursRareRelics()
    {
        IReadOnlyList<RelicDefinition> pool = [.. VanguardWorld.RelicPool().Where(relic => relic.Id == VanguardWorld.StartingRelicId || relic.Id == CommonRelicId || relic.Id == RareRelicId)];
        int rare = 0;
        int common = 0;
        for (ulong seed = 1; seed <= 64; seed++)
        {
            RunAggregate run = StartOnTheBossMap(RunActs.First, pool, seed);
            Assert.Equal(RunOperationError.None, run.AwakenActBoss());
            WinTheBossFight(run);
            RelicDefId? granted = run.PendingActTransition?.Awards.AwakenedBounty?.RelicId;
            if (granted == RareRelicId)
            {
                rare++;
            }
            else
            {
                Assert.Equal(CommonRelicId, granted);
                common++;
            }
        }

        Assert.True(rare >= 2 * common, $"The bounty granted the rare relic {rare} times and the common one {common} times.");
    }

    /// <summary>The boss's trophy is its last draw, so owning the trophy never changes the bounty or the relic offers drawn before it.</summary>
    [Fact]
    public void OwningTheBossesTrophyNeverShiftsTheBountyOrTheRelicOffers()
    {
        var crown = new CosmeticDefId("cos_boss_crown");
        Dictionary<CosmeticDefId, HeroCosmeticDefinition> trophies = new()
        {
            [crown] = TestCosmetics.InStyle(crown.Value, CosmeticStyle.HaloTorus).UnlockedBy(new BattleTrophyUnlock(TrophyTier.ActBoss))
        };
        (ActMap map, TestContent plain) = BossMap(RunActs.First, VanguardWorld.CampaignRelicPool());
        TestContent content = plain with { Cosmetics = trophies };
        for (ulong seed = 1; seed <= 16; seed++)
        {
            ActTransitionState unowned = BeatTheAwakenedBoss(map, content, seed, NoCosmetics);
            ActTransitionState owned = BeatTheAwakenedBoss(map, content, seed, new HashSet<CosmeticDefId> { crown });

            Assert.Equal(crown, unowned.CosmeticReward);
            Assert.Null(owned.CosmeticReward);
            Assert.Equal(unowned.Awards.AwakenedBounty, owned.Awards.AwakenedBounty);
            Assert.Equal(unowned.RelicChoices, owned.RelicChoices);
        }
    }

    private static ActTransitionState BeatTheAwakenedBoss(ActMap map, TestContent content, ulong seed, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        RunAggregate run = Start(VanguardWorld.Commander(), map, seed, content);
        Assert.Equal(RunOperationError.None, run.AwakenActBoss());
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, ownedCosmeticIds));
        return Assert.IsType<ActTransitionState>(run.PendingActTransition);
    }

    private static MapNode Boss(RunAggregate run) => run.Map.GetNode(run.Map.BossNodeId);

    private static void WinTheBossFight(RunAggregate run)
    {
        Assert.Equal(RunOperationError.None, run.SelectNode(run.Map.BossNodeId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
    }

    private static IReadOnlyList<RelicDefinition> OnlyTheStarterRelic() =>
        [.. VanguardWorld.RelicPool().Where(relic => relic.Id == VanguardWorld.StartingRelicId)];

    // A run whose map is the act's boss alone, ready to be entered.
    private static RunAggregate StartOnTheBossMap(int actNumber, IReadOnlyList<RelicDefinition> relicPool, ulong seed)
    {
        (ActMap map, TestContent content) = BossMap(actNumber, relicPool);
        return Start(VanguardWorld.Commander(), map, seed, content);
    }

    // The act's boss alone as a map, and the content a run on it plays from.
    private static (ActMap Map, TestContent Content) BossMap(int actNumber, IReadOnlyList<RelicDefinition> relicPool)
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        var bossId = new MapNodeId(1);
        var bossNode = new MapNode(
            bossId,
            new MapNodePlacement(Floor: 0, Lane: 0),
            MapNodeType.Boss,
            new EncounterDefId($"enc_act{actNumber}_boss"),
            EventId: null,
            NextNodeIds: []);
        var map = new ActMap(actNumber, totalFloors: 1, lanesPerFloor: 1, [bossNode], bossId);
        TestContent content = TestContent.ForRun(
            commander,
            VanguardWorld.CommanderUnit(VanguardWorld.StartingMaxHp),
            VanguardWorld.CardPool(),
            relicPool,
            map);
        return (map, content);
    }
}
