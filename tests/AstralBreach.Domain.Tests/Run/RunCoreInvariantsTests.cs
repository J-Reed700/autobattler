using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Domain.Run.Picking;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Run;

public sealed class RunCoreInvariantsTests
{
    [Fact]
    public void RunLoadoutLosingRelicProtectsStarterAndRejectsUnowned()
    {
        var starter = new RelicDefId("relic_starter");
        var gained = new RelicDefId("relic_gained");
        var unowned = new RelicDefId("relic_unowned");
        RunLoadout loadout = RunLoadout.Starting(starter, []).Gaining(gained);

        Assert.Throws<InvalidOperationException>(() => loadout.LosingRelic(starter));
        Assert.Throws<InvalidOperationException>(() => loadout.LosingRelic(unowned));
        Assert.Equal<RelicDefId>([starter], loadout.LosingRelic(gained).Relics);
    }

    [Fact]
    public void RunStartRejectsUndefinedModeAndNonFirstActMap()
    {
        ActMap act1 = RestoreFixture.MapFor(1);
        ActMap act2 = RestoreFixture.MapFor(2);
        TestContent content = RestoreContent.For(act1, act2);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RunAggregate.StartNew(RestoreContent.Commander, (BattleModeKind)99, seed: 1, breachDepth: 0, act1, content, Guid.NewGuid()));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RunAggregate.StartNew(RestoreContent.Commander, BattleModeKind.TacticalClash, seed: 1, breachDepth: 0, act2, content, Guid.NewGuid()));
    }

    [Fact]
    public void BattleCompletionRejectsNegativeHpAndUndefinedOutcome()
    {
        RunAggregate run = RestoreFixture.Restore(RestoreFixture.InBattle(), RestoreFixture.Map);

        Assert.Throws<ArgumentOutOfRangeException>(() => run.CompleteBattle(BattleOutcome.Victory, remainingCommanderHp: -1, new HashSet<CosmeticDefId>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => run.CompleteBattle((BattleOutcome)99, remainingCommanderHp: 10, new HashSet<CosmeticDefId>()));
    }

    [Fact]
    public void RunDeckRemovingMatchesByRunCardIdAndThrowsWhenMissing()
    {
        var cardA = new RunCardEntry(new RunCardId(1), RestoreContent.StarterOrder, 0, PromotionTiers.Base, null, []);
        var cardB = new RunCardEntry(new RunCardId(2), RestoreContent.StarterUnit, 0, PromotionTiers.Base, null, []);
        var deck = new RunDeck([cardA, cardB], new RunCardId(3));

        RunCardEntry sameIdDifferentFields = cardA with { UpgradeLevel = CardUpgradeLevel.Upgraded };
        Assert.Equal<RunCardEntry>([cardB], deck.Removing(sameIdDifferentFields).Cards);

        var missing = new RunCardEntry(new RunCardId(99), RestoreContent.StarterOrder, 0, PromotionTiers.Base, null, []);
        Assert.Throws<KeyNotFoundException>(() => deck.Removing(missing));
    }

    [Fact]
    public void RunCardEntryWithoutItemRemovesOneCopyOrThrowsWhenMissing()
    {
        var itemA = new ItemDefId("item_a");
        var itemB = new ItemDefId("item_b");
        var card = new RunCardEntry(new RunCardId(1), RestoreContent.StarterUnit, 0, PromotionTiers.Base, null, [itemA, itemA]);

        RunCardEntry updated = card.WithoutItem(itemA);
        Assert.Equal<ItemDefId>([itemA], updated.EquippedItemIds);
        Assert.Throws<InvalidOperationException>(() => card.WithoutItem(itemB));
    }

    [Fact]
    public void MajorSpoilsExposesOfferForfeitAndSettledQueries()
    {
        var relic = new RelicDefId("relic_a");
        var item = new ItemDefId("item_a");

        var eitherOpen = new MajorSpoils(relic, RelicClaimed: false, item, ItemClaimed: false, AllowBoth: false);
        Assert.True(eitherOpen.BothOffered);
        Assert.False(eitherOpen.IsSettled);
        Assert.False(eitherOpen.IsRelicForfeited);
        Assert.False(eitherOpen.IsItemForfeited);

        var relicClaimed = eitherOpen with { RelicClaimed = true };
        Assert.True(relicClaimed.IsSettled);
        Assert.False(relicClaimed.IsRelicForfeited);
        Assert.True(relicClaimed.IsItemForfeited);

        var bothOpen = eitherOpen with { AllowBoth = true, RelicClaimed = true };
        Assert.False(bothOpen.IsSettled);
        Assert.False(bothOpen.IsItemForfeited);
    }

    [Fact]
    public void CardDraftAndArmoryRelayLookupsThrowForUnOfferedCard()
    {
        var offered = new CardDefId("card_offered");
        var missing = new CardDefId("card_missing");

        var draft = new CardDraft([offered], [1], [PromotionTiers.Veteran], Claimed: false);
        Assert.Equal(1, draft.UpgradeLevelOf(offered));
        Assert.Equal(PromotionTiers.Veteran, draft.StartingTierOf(offered));
        Assert.Throws<KeyNotFoundException>(() => draft.UpgradeLevelOf(missing));
        Assert.Throws<KeyNotFoundException>(() => draft.StartingTierOf(missing));

        var armory = new ArmoryRelayState([], [offered], RequisitionUpgradeLevel: 0, [PromotionTiers.Apex]);
        Assert.Equal(PromotionTiers.Apex, armory.StartingTierOf(offered));
        Assert.Throws<KeyNotFoundException>(() => armory.StartingTierOf(missing));
    }

    [Fact]
    public void RunNodeAndActQueriesRejectInvalidInputs()
    {
        var boss = RestoreFixture.NodeOf(MapNodeType.Boss);
        var forge = RestoreFixture.NodeOf(MapNodeType.ForgeCamp);
        var skirmish = RestoreFixture.NodeOf(MapNodeType.Skirmish);

        Assert.Throws<ArgumentOutOfRangeException>(() => MapNodePhases.AfterBattleWon(MapNodeType.ForgeCamp));
        Assert.Throws<ArgumentOutOfRangeException>(() => MapNodePhases.AfterBattleWon((MapNodeType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleSalvage.ForBattle(boss, actNumber: 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleSalvage.ForBattle(forge, actNumber: 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleSalvage.ForBattle(skirmish, actNumber: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunActs.HasNext(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunActs.HasNext(RunActs.Total + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RarerDrops.LeanIn(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardRarityBuckets.CollectWithFallback([], CardRarity.Starter));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardRarityBuckets.CollectWithFallback([], (CardRarity)99));
    }

    [Fact]
    public void ActMapGeneratorRejectsEmptyEventsForShrineActs()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        var units = new Dictionary<UnitDefId, UnitDefinition> { [RestoreContent.CommanderUnit.Id] = RestoreContent.CommanderUnit };

        Assert.Throws<ArgumentException>(() => generator.Generate(actNumber: 1, seed: 1, RestoreContent.Encounters, events: [], units));
        Assert.Throws<ArgumentException>(() => generator.Generate(actNumber: 5, seed: 1, RestoreContent.Encounters, events: [], units));
    }

    [Fact]
    public void ContentOrderCommandersByRosterAndMetaCollectionsStayComplete()
    {
        CommanderDefinition first = RestoreContent.Commander with { Id = new CommanderDefId("cmd_z"), RosterOrder = 0 };
        CommanderDefinition second = RestoreContent.Commander with { Id = new CommanderDefId("cmd_a"), RosterOrder = 1 };
        ImmutableArray<CommanderDefinition> ordered = ContentOrder.CommandersByRoster([second, first]);

        Assert.Equal<CommanderDefId>([first.Id, second.Id], ordered.Select(static c => c.Id));
        Assert.Equal(Enum.GetValues<RunScoreFeatKind>().Length, RunScoreFeats.All.Length);
        Assert.Equal(RunScoreFeats.All.Length, RunScoreFeats.All.Distinct().Count());
        Assert.Equal(7, CareerRecords.Empty.AllMilestones.Count);
        Assert.Contains(SectorModifier.IonStorm, SectorModifierRules.Hazards);
        Assert.DoesNotContain(SectorModifier.Overclocked, SectorModifierRules.Hazards);
    }

    [Fact]
    public void EnemyShieldRuleAndSwarmSummonsValidateArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EnemyShieldRule.None.FlatIn(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SwarmSummonUnits.NamedFor([], (Faction)99));
    }

    [Fact]
    public void BossPhaseDefinitionIsTriggeredAtRejectsInvalidHp()
    {
        var phase = new BossPhaseDefinition(
            "Phase 2",
            HpThresholdPercent: 0.5,
            MovementArchetype.Bulwark,
            TargetingPriority.Nearest,
            new BossPhaseTransition(SurgeNextWave: false, ClearThreat: false, BossSquadOrder.None),
            TransitionEffects: [],
            PhaseAbility: null);

        Assert.Throws<ArgumentOutOfRangeException>(() => phase.IsTriggeredAt(-1, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => phase.IsTriggeredAt(50, 0));
    }
}
