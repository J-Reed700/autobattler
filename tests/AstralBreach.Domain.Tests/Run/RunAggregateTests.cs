using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class RunAggregateTests
{
    private static readonly CommanderDefId TestCommanderId = new("cmd_vanguard");
    private static readonly UnitDefId TestCommanderUnitId = new("unit_cmd_vanguard");
    private static readonly RelicDefId StartingRelicId = new("relic_starter");
    private static readonly EnchantmentDefId TestEnchantmentId = new("ench_reactive");

    private static readonly CardDefId UnitCardId = new("card_unit_trooper");
    private static readonly CardDefId BannerCardId = new("card_banner_aegis");
    private static readonly CardDefId OrderCardId = new("card_order_strike");
    private static readonly CardDefId AugmentCardId = new("card_augment_shell");
    private static readonly CardDefId ExtraCard1Id = new("card_common_1");
    private static readonly CardDefId ExtraCard2Id = new("card_common_2");
    private static readonly CardDefId ExtraCard3Id = new("card_rare_1");
    private static readonly CardDefId ExtraCard4Id = new("card_common_3");
    private static readonly CardDefId ExtraCard5Id = new("card_common_4");

    private static readonly RelicDefId RelicPool1Id = new("relic_pool_1");
    private static readonly RelicDefId RelicPool2Id = new("relic_pool_2");
    private static readonly RelicDefId RelicPool3Id = new("relic_pool_3");

    private static CommanderDefinition CreateCommander(IReadOnlyList<CardDefId>? starterDeck = null) =>
        new(
            TestCommanderId,
            TestCommanderUnitId,
            "Kael",
            "Breach Captain",
            "vanguard",
            "Test commander.",
            StartingRelicId,
            starterDeck ?? [UnitCardId, BannerCardId, OrderCardId, AugmentCardId, UnitCardId, OrderCardId]);

    private static UnitDefinition CreateCommanderUnit(int maxHp = 100) =>
        new(
            TestCommanderUnitId,
            "Kael",
            UnitClass.Commander,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            new UnitStats(maxHp, 12, 10, 1.0, 2, 100, 10.0, 0.0, 1.5, 0.0, 1, 12),
            Reforming: false);

    private static IReadOnlyList<CardDefinition> CreateCardPool() =>
    [
        new CardDefinition(UnitCardId, "Trooper", "Deploy trooper", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_trooper"), FactionTag: "vanguard", Rarity: CardRarity.Starter),
        new CardDefinition(BannerCardId, "Aegis Banner", "Deploy banner", CardType.Banner, 1, CardTargetRule.EmptyDeployHex, DeployUnitDefId: new UnitDefId("u_banner"), FactionTag: "vanguard", Rarity: CardRarity.Common),
        new CardDefinition(OrderCardId, "Tactical Strike", "Order", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "vanguard", Rarity: CardRarity.Starter),
        new CardDefinition(AugmentCardId, "Reactive Shell", "Augment", CardType.Augment, 1, CardTargetRule.AnyAlly, AugmentDefId: new AugmentDefId("aug_shell"), FactionTag: "neutral", Rarity: CardRarity.Common),
        new CardDefinition(ExtraCard1Id, "Skirmisher", "Deploy skirmisher", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_skirmisher"), FactionTag: "vanguard", Rarity: CardRarity.Common),
        new CardDefinition(ExtraCard2Id, "Pulse Surge", "Order", CardType.Order, 1, CardTargetRule.AnyAlly, FactionTag: "neutral", Rarity: CardRarity.Common),
        new CardDefinition(ExtraCard3Id, "Solar Lance", "Rare Order", CardType.Order, 2, CardTargetRule.AnyEnemy, FactionTag: "vanguard", Rarity: CardRarity.Rare),
        new CardDefinition(ExtraCard4Id, "Bulwark Guard", "Unit", CardType.Unit, 2, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_guard"), FactionTag: "neutral", Rarity: CardRarity.Common),
        new CardDefinition(ExtraCard5Id, "Beacon Ward", "Banner", CardType.Banner, 1, CardTargetRule.EmptyDeployHex, DeployUnitDefId: new UnitDefId("u_ward"), FactionTag: "vanguard", Rarity: CardRarity.Common)
    ];

    private static Dictionary<CardDefId, CardDefinition> CreateCardMap() =>
        CreateCardPool().ToDictionary(static c => c.Id);

    private static IReadOnlyList<RelicDefinition> CreateRelicPool()
    {
        var dummyTrigger = new TriggerDefinition(
            new AugmentDefId("aug_relic"),
            "Relic Trigger",
            "Trigger",
            "PulseStarted",
            TriggerPriority.Relic,
            false,
            false,
            []);

        return
        [
            new RelicDefinition(StartingRelicId, "Starter Core", "Starter", dummyTrigger, RelicRarity.Starter, "vanguard"),
            new RelicDefinition(RelicPool1Id, "Alloy Plating", "Common", dummyTrigger, RelicRarity.Common, "vanguard"),
            new RelicDefinition(RelicPool2Id, "Flux Capacitor", "Rare", dummyTrigger, RelicRarity.Rare, "neutral"),
            new RelicDefinition(RelicPool3Id, "Void Lens", "Common", dummyTrigger, RelicRarity.Common, "neutral")
        ];
    }

    private static ActMap CreateLinearTestMap(
        int actNumber,
        params (MapNodeType Type, EncounterDefId? EncounterId, AnomalyEventDefId? EventId)[] specs)
    {
        var nodes = new List<MapNode>(specs.Length);
        for (int i = 0; i < specs.Length; i++)
        {
            var id = new MapNodeId(i + 1);
            IReadOnlyList<MapNodeId> next = i < specs.Length - 1 ? [new MapNodeId(i + 2)] : [];
            nodes.Add(new MapNode(id, i, 0, specs[i].Type, specs[i].EncounterId, specs[i].EventId, next));
        }

        return new ActMap(actNumber, specs.Length, 1, nodes, new MapNodeId(specs.Length));
    }

    private static ActMap CreateLinearTestMap(params (MapNodeType Type, EncounterDefId? EncounterId, AnomalyEventDefId? EventId)[] specs) =>
        CreateLinearTestMap(1, specs);

    private static ActMap CreateBranchingFloor0TestMap()
    {
        var n1 = new MapNode(new MapNodeId(1), 0, 0, MapNodeType.Skirmish, new EncounterDefId("enc_1"), null, [new MapNodeId(3)]);
        var n2 = new MapNode(new MapNodeId(2), 0, 1, MapNodeType.Skirmish, new EncounterDefId("enc_2"), null, [new MapNodeId(4)]);
        var n3 = new MapNode(new MapNodeId(3), 1, 0, MapNodeType.Elite, new EncounterDefId("enc_elite"), null, [new MapNodeId(5)]);
        var n4 = new MapNode(new MapNodeId(4), 1, 1, MapNodeType.ForgeCamp, null, null, [new MapNodeId(5)]);
        var n5 = new MapNode(new MapNodeId(5), 2, 0, MapNodeType.Boss, new EncounterDefId("enc_boss"), null, []);
        return new ActMap(1, 3, 2, [n1, n2, n3, n4, n5], new MapNodeId(5));
    }

    [Fact]
    public void StartNewInitializesHpDeckRelicsSalvageAndPhase()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 115);
        ActMap map = CreateBranchingFloor0TestMap();

        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0x1234UL, map, itemPool: [], startingSalvage: 95);

        Assert.Equal(115, run.MaxHp);
        Assert.Equal(115, run.CurrentHp);
        Assert.Equal(95, run.Salvage);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal(BattleModeKind.TacticalClash, run.Mode);
        Assert.Null(run.CurrentNodeId);
        Assert.Empty(run.VisitedNodeIds);
        Assert.Equal(0, run.BattlesWon);
        Assert.Equal(0, run.ElitesDefeated);
        Assert.Equal(0, run.StepCounter);

        Assert.Equal(commander.StarterDeckCardIds.Count, run.Deck.Count);
        Assert.Equal(commander.StarterDeckCardIds, run.Deck.Select(static c => c.CardDefId).ToArray());
        Assert.Equal(run.Deck.Count, run.Deck.Select(static c => c.RunCardId).Distinct().Count());

        RelicDefId relic = Assert.Single(run.Relics);
        Assert.Equal(StartingRelicId, relic);
    }

    [Fact]
    public void SelectNodeRejectsUnreachableAndWrongPhaseAndAcceptsFloorZero()
    {
        ActMap map = CreateBranchingFloor0TestMap();
        RunAggregate run = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(), BattleModeKind.TacticalClash, 42UL, map, itemPool: []);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        // Floor 1 node is unreachable before selecting a Floor 0 node.
        RunOperationError unreachable = run.SelectNode(new MapNodeId(3), cards, relics);
        Assert.Equal(RunOperationError.NodeNotReachable, unreachable);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Null(run.CurrentNodeId);

        // Unknown node is rejected.
        RunOperationError missing = run.SelectNode(new MapNodeId(999), cards, relics);
        Assert.Equal(RunOperationError.NodeNotReachable, missing);

        // Floor 0 node succeeds and transitions to InBattle.
        RunOperationError ok = run.SelectNode(new MapNodeId(1), cards, relics);
        Assert.Equal(RunOperationError.None, ok);
        Assert.Equal(RunPhase.InBattle, run.Phase);
        Assert.Equal(new MapNodeId(1), run.CurrentNodeId);
        Assert.Contains(new MapNodeId(1), run.VisitedNodeIds);

        // Selecting while InBattle is rejected.
        RunOperationError wrongPhase = run.SelectNode(new MapNodeId(3), cards, relics);
        Assert.Equal(RunOperationError.WrongPhase, wrongPhase);
    }

    [Fact]
    public void CompleteBattleSkirmishAndEliteRewardsSupportSingleClaimsAndReturnToMap()
    {
        ActMap map = CreateLinearTestMap(
            (MapNodeType.Skirmish, new EncounterDefId("enc_skirmish"), null),
            (MapNodeType.Elite, new EncounterDefId("enc_elite"), null),
            (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));

        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        RunAggregate run = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(100), BattleModeKind.TacticalClash, 777UL, map, itemPool: [], startingSalvage: 50);

        // 1. Skirmish battle
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.BattleStillInProgress, run.CompleteBattle(BattleOutcome.InProgress, 90, cards, relics));

        RunOperationError skirmishWin = run.CompleteBattle(BattleOutcome.Victory, 85, cards, relics);
        Assert.Equal(RunOperationError.None, skirmishWin);
        Assert.Equal(RunPhase.BattleReward, run.Phase);
        Assert.Equal(85, run.CurrentHp);
        Assert.Equal(50 + RunAggregate.SkirmishSalvageReward, run.Salvage);
        Assert.Equal(1, run.BattlesWon);
        Assert.Equal(0, run.ElitesDefeated);

        Assert.NotNull(run.PendingReward);
        Assert.Equal(3, run.PendingReward.CardChoices.Count);
        Assert.Null(run.PendingReward.RelicReward);

        // Invalid card choice rejected, relic claim rejected when none offered.
        Assert.Equal(RunOperationError.CardNotOffered, run.ClaimRewardCard(new CardDefId("nonexistent")));
        Assert.Equal(RunOperationError.RelicRewardUnavailable, run.ClaimRewardRelic());

        CardDefId chosenCard = run.PendingReward.CardChoices[0];
        int deckCountBefore = run.Deck.Count;
        Assert.Equal(RunOperationError.None, run.ClaimRewardCard(chosenCard));
        Assert.Equal(deckCountBefore + 1, run.Deck.Count);
        Assert.Equal(chosenCard, run.Deck[^1].CardDefId);
        Assert.True(run.PendingReward.CardClaimed);

        // Duplicate card claim rejected.
        Assert.Equal(RunOperationError.CardAlreadyClaimed, run.ClaimRewardCard(chosenCard));
        Assert.Equal(deckCountBefore + 1, run.Deck.Count);

        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Null(run.PendingReward);
        Assert.Equal(RunOperationError.WrongPhase, run.FinishRewardAndReturnToMap());

        // 2. Elite battle
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cards, relics));
        RunOperationError eliteWin = run.CompleteBattle(BattleOutcome.Victory, 72, cards, relics);
        Assert.Equal(RunOperationError.None, eliteWin);
        Assert.Equal(RunPhase.BattleReward, run.Phase);
        Assert.Equal(50 + RunAggregate.SkirmishSalvageReward + RunAggregate.EliteSalvageReward, run.Salvage);
        Assert.Equal(2, run.BattlesWon);
        Assert.Equal(1, run.ElitesDefeated);

        Assert.NotNull(run.PendingReward);
        Assert.Equal(3, run.PendingReward.CardChoices.Count);
        Assert.NotNull(run.PendingReward.RelicReward);
        Assert.DoesNotContain(run.PendingReward.RelicReward.Value, run.Relics);

        RelicDefId offeredRelic = run.PendingReward.RelicReward.Value;
        Assert.Equal(RunOperationError.None, run.ClaimRewardRelic());
        Assert.Contains(offeredRelic, run.Relics);
        Assert.True(run.PendingReward.RelicClaimed);

        // Duplicate relic claim rejected.
        Assert.Equal(RunOperationError.RelicAlreadyClaimed, run.ClaimRewardRelic());

        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Fact]
    public void EliteBattleSpoilsAreMutuallyExclusiveBetweenRelicAndGear()
    {
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        IReadOnlyList<ItemDefinition> items =
        [
            new ItemDefinition(
                new ItemDefId("item_test_core"),
                "Aegis Core",
                "Grants +10 Max HP.",
                ItemRarity.Rare,
                BonusMaxHp: 10)
        ];

        // Choosing Relic locks out Gear
        ActMap map1 = CreateLinearTestMap(1, (MapNodeType.Elite, new EncounterDefId("enc_elite_1"), null));
        RunAggregate runChooseRelic = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(80), BattleModeKind.TacticalClash, 42UL, map1, itemPool: []);
        Assert.Equal(RunOperationError.None, runChooseRelic.SelectNode(new MapNodeId(1), cards, relics, items));
        Assert.Equal(RunOperationError.None, runChooseRelic.CompleteBattle(BattleOutcome.Victory, 70, cards, relics, items));
        Assert.NotNull(runChooseRelic.PendingReward?.RelicReward);
        Assert.NotNull(runChooseRelic.PendingReward?.ItemReward);

        Assert.Equal(RunOperationError.None, runChooseRelic.ClaimRewardRelic());
        Assert.Equal(RunOperationError.MajorSpoilAlreadyChosen, runChooseRelic.ClaimRewardItem());
        Assert.Empty(runChooseRelic.ItemStash);

        // Choosing Gear locks out Relic
        ActMap map2 = CreateLinearTestMap(1, (MapNodeType.Elite, new EncounterDefId("enc_elite_1"), null));
        RunAggregate runChooseGear = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(80), BattleModeKind.TacticalClash, 42UL, map2, itemPool: []);
        Assert.Equal(RunOperationError.None, runChooseGear.SelectNode(new MapNodeId(1), cards, relics, items));
        Assert.Equal(RunOperationError.None, runChooseGear.CompleteBattle(BattleOutcome.Victory, 70, cards, relics, items));

        int relicsBefore = runChooseGear.Relics.Count;
        Assert.Equal(RunOperationError.None, runChooseGear.ClaimRewardItem());
        Assert.Equal(RunOperationError.MajorSpoilAlreadyChosen, runChooseGear.ClaimRewardRelic());
        Assert.Single(runChooseGear.ItemStash);
        Assert.Equal(relicsBefore, runChooseGear.Relics.Count);
    }

    [Fact]
    public void CompleteBattleTransitionsToVictoryOnBossAndDefeatOnLossOrZeroHp()
    {
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        // Act 1 Boss transitions to ActTransition (not immediate campaign Victory).
        ActMap act1BossMap = CreateLinearTestMap(1, (MapNodeType.Boss, new EncounterDefId("enc_boss_1"), null));
        RunAggregate act1WinRun = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(100), BattleModeKind.RealtimeBlitz, 11UL, act1BossMap, itemPool: [], startingSalvage: 10);
        Assert.Equal(RunOperationError.None, act1WinRun.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, act1WinRun.CompleteBattle(BattleOutcome.Victory, 40, cards, relics));
        Assert.Equal(RunPhase.ActTransition, act1WinRun.Phase);
        Assert.NotNull(act1WinRun.PendingActTransition);
        Assert.Equal(1, act1WinRun.PendingActTransition!.CompletedActNumber);
        Assert.Equal(2, act1WinRun.PendingActTransition.NextActNumber);
        Assert.Equal(110, act1WinRun.MaxHp);
        Assert.Equal(95, act1WinRun.CurrentHp); // 40 + 50% of 110 (55) = 95
        Assert.Equal(10 + RunAggregate.BossSalvageReward, act1WinRun.Salvage);
        Assert.Equal(1, act1WinRun.BattlesWon);

        // Act 3 Boss transitions to campaign Victory with Act 3 scaled salvage (+80).
        ActMap act3BossMap = CreateLinearTestMap(3, (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null));
        RunAggregate act3WinRun = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(100), BattleModeKind.RealtimeBlitz, 14UL, act3BossMap, itemPool: [], startingSalvage: 10);
        Assert.Equal(RunOperationError.None, act3WinRun.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, act3WinRun.CompleteBattle(BattleOutcome.Victory, 40, cards, relics));
        Assert.Equal(RunPhase.Victory, act3WinRun.Phase);
        Assert.Null(act3WinRun.PendingActTransition);
        Assert.Equal(40, act3WinRun.CurrentHp);
        Assert.Equal(10 + RunAggregate.BossSalvageReward + 90, act3WinRun.Salvage);
        Assert.Equal(1, act3WinRun.BattlesWon);

        // Explicit Defeat outcome even with positive remaining HP parameter.
        ActMap skirmishMap = CreateLinearTestMap((MapNodeType.Skirmish, new EncounterDefId("enc_1"), null));
        RunAggregate defeatRun = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(100), BattleModeKind.TacticalClash, 12UL, skirmishMap, itemPool: []);
        Assert.Equal(RunOperationError.None, defeatRun.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, defeatRun.CompleteBattle(BattleOutcome.Defeat, 25, cards, relics));
        Assert.Equal(RunPhase.Defeat, defeatRun.Phase);
        Assert.Equal(0, defeatRun.CurrentHp);

        // 0 HP triggers Defeat even if outcome argument says Victory.
        RunAggregate zeroHpRun = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(100), BattleModeKind.TacticalClash, 13UL, skirmishMap, itemPool: []);
        Assert.Equal(RunOperationError.None, zeroHpRun.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, zeroHpRun.CompleteBattle(BattleOutcome.Victory, 0, cards, relics));
        Assert.Equal(RunPhase.Defeat, zeroHpRun.Phase);
        Assert.Equal(0, zeroHpRun.CurrentHp);
    }

    [Fact]
    public void MultiActCampaignTransitionsAcrossActsOneTwoAndThreeWithMementoRoundTrip()
    {
        var dummyTrigger = new TriggerDefinition(
            new AugmentDefId("aug_relic"),
            "Relic Trigger",
            "Trigger",
            "PulseStarted",
            TriggerPriority.Relic,
            false,
            false,
            []);

        var bossRelic1 = new RelicDefId("relic_boss_1");
        var bossRelic2 = new RelicDefId("relic_boss_2");
        var rareRelic = new RelicDefId("relic_rare_extra");

        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics =
        [
            .. CreateRelicPool(),
            new RelicDefinition(bossRelic1, "Boss Crown", "Boss", dummyTrigger, RelicRarity.Boss, "neutral"),
            new RelicDefinition(bossRelic2, "Boss Reactor", "Boss", dummyTrigger, RelicRarity.Boss, "neutral"),
            new RelicDefinition(rareRelic, "Rare Prism", "Rare", dummyTrigger, RelicRarity.Rare, "neutral")
        ];

        CommanderDefinition commander = CreateCommander();
        ActMap act1Map = CreateLinearTestMap(1, (MapNodeType.Boss, new EncounterDefId("enc_boss_1"), null));
        ActMap act2Map = CreateLinearTestMap(
            2,
            (MapNodeType.Skirmish, new EncounterDefId("enc_skirmish_2"), null),
            (MapNodeType.Boss, new EncounterDefId("enc_boss_2"), null));
        ActMap act3Map = CreateLinearTestMap(
            3,
            (MapNodeType.Elite, new EncounterDefId("enc_elite_3"), null),
            (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null));

        RunAggregate run = RunAggregate.StartNew(commander, CreateCommanderUnit(100), BattleModeKind.TacticalClash, 0xFACE1234UL, act1Map, itemPool: [], startingSalvage: 50);

        // Act 1 Boss -> ActTransition.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 30, cards, relics));

        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.Equal(110, run.MaxHp);
        Assert.Equal(85, run.CurrentHp); // 30 + 50% of 110 (55) = 85
        Assert.Equal(50 + RunAggregate.BossSalvageReward, run.Salvage);

        ActTransitionState? transition1 = run.PendingActTransition;
        Assert.NotNull(transition1);
        Assert.Equal(1, transition1!.CompletedActNumber);
        Assert.Equal(2, transition1.NextActNumber);
        Assert.Equal(RunAggregate.BossSalvageReward, transition1.SalvageAwarded);
        Assert.Equal(55, transition1.HpRestored);
        Assert.Equal(10, transition1.MaxHpBonus);
        Assert.Equal(3, transition1.RelicChoices.Count);
        Assert.Null(transition1.ClaimedRelicId);

        // Boss relics prioritized first, then Rare, never offering starter/owned relics.
        Assert.Contains(bossRelic1, transition1.RelicChoices);
        Assert.Contains(bossRelic2, transition1.RelicChoices);
        Assert.DoesNotContain(StartingRelicId, transition1.RelicChoices);

        // Invalid relic claim rejected.
        Assert.Equal(RunOperationError.RelicNotOffered, run.ClaimActTransitionRelic(new RelicDefId("nonexistent")));

        // Valid claim succeeds and single-claim guard blocks second claim.
        RelicDefId chosenBossRelic = transition1.RelicChoices[0];
        Assert.Equal(RunOperationError.None, run.ClaimActTransitionRelic(chosenBossRelic));
        Assert.Contains(chosenBossRelic, run.Relics);
        Assert.Equal(chosenBossRelic, run.PendingActTransition!.ClaimedRelicId);
        Assert.Equal(RunOperationError.RelicAlreadyClaimed, run.ClaimActTransitionRelic(transition1.RelicChoices[1]));

        // Memento round-trip during ActTransition preserves PendingActTransition cleanly.
        RunMemento transitionMemento = run.ToMemento();
        RunAggregate restored = RunAggregate.FromMemento(transitionMemento, commander, act1Map);
        Assert.Equal(RunPhase.ActTransition, restored.Phase);
        Assert.NotNull(restored.PendingActTransition);
        Assert.Equal(transition1.CompletedActNumber, restored.PendingActTransition!.CompletedActNumber);
        Assert.Equal(transition1.NextActNumber, restored.PendingActTransition.NextActNumber);
        Assert.Equal(transition1.SalvageAwarded, restored.PendingActTransition.SalvageAwarded);
        Assert.Equal(transition1.HpRestored, restored.PendingActTransition.HpRestored);
        Assert.Equal(transition1.MaxHpBonus, restored.PendingActTransition.MaxHpBonus);
        Assert.Equal(transition1.RelicChoices, restored.PendingActTransition.RelicChoices);
        Assert.Equal(chosenBossRelic, restored.PendingActTransition.ClaimedRelicId);

        // Wrong act map number rejected.
        Assert.Equal(RunOperationError.InvalidNextAct, restored.AdvanceToNextAct(act3Map));

        // Advance to Act 2 resets node/visited/pending state and sets ActNumber = 2.
        Assert.Equal(RunOperationError.None, restored.AdvanceToNextAct(act2Map));
        Assert.Equal(2, restored.ActNumber);
        Assert.Equal(RunPhase.MapNavigation, restored.Phase);
        Assert.Null(restored.CurrentNodeId);
        Assert.Empty(restored.VisitedNodeIds);
        Assert.Null(restored.PendingActTransition);
        Assert.Same(act2Map, restored.Map);

        // Act 2 Skirmish (+53 salvage) and Boss (+165 salvage, +10 MaxHp -> 120, heal >= 60).
        int salvageBeforeAct2 = restored.Salvage;
        Assert.Equal(RunOperationError.None, restored.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, restored.CompleteBattle(BattleOutcome.Victory, 40, cards, relics));
        Assert.Equal(salvageBeforeAct2 + RunAggregate.SkirmishSalvageReward + 18, restored.Salvage);
        Assert.Equal(RunOperationError.None, restored.FinishRewardAndReturnToMap());

        Assert.Equal(RunOperationError.None, restored.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(RunOperationError.None, restored.CompleteBattle(BattleOutcome.Victory, 40, cards, relics));
        Assert.Equal(RunPhase.ActTransition, restored.Phase);
        Assert.Equal(120, restored.MaxHp);
        Assert.Equal(100, restored.CurrentHp); // 40 + 50% of 120 (60) = 100
        Assert.Equal(salvageBeforeAct2 + (RunAggregate.SkirmishSalvageReward + 18) + (RunAggregate.BossSalvageReward + 45), restored.Salvage);
        Assert.Equal(2, restored.PendingActTransition!.CompletedActNumber);
        Assert.Equal(3, restored.PendingActTransition.NextActNumber);

        // Advance to Act 3 without claiming a relic is allowed; test Act 3 Elite (+120) and Boss (+210 -> Victory).
        Assert.Equal(RunOperationError.None, restored.AdvanceToNextAct(act3Map));
        Assert.Equal(3, restored.ActNumber);
        Assert.Equal(RunPhase.MapNavigation, restored.Phase);

        int salvageBeforeAct3 = restored.Salvage;
        Assert.Equal(RunOperationError.None, restored.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, restored.CompleteBattle(BattleOutcome.Victory, 90, cards, relics));
        Assert.Equal(salvageBeforeAct3 + RunAggregate.EliteSalvageReward + 50, restored.Salvage);
        Assert.Equal(RunOperationError.None, restored.FinishRewardAndReturnToMap());

        Assert.Equal(RunOperationError.None, restored.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(RunOperationError.None, restored.CompleteBattle(BattleOutcome.Victory, 75, cards, relics));
        Assert.Equal(RunPhase.Victory, restored.Phase);
        Assert.Null(restored.PendingActTransition);
        Assert.Equal(salvageBeforeAct3 + (RunAggregate.EliteSalvageReward + 50) + (RunAggregate.BossSalvageReward + 90), restored.Salvage);
    }

    [Fact]
    public void ForgeCampRestUpgradeAndEnchantEnforceAllInvariants()
    {
        ActMap map = CreateLinearTestMap(
            (MapNodeType.Skirmish, new EncounterDefId("enc_1"), null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.ForgeCamp, null, null));

        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyDictionary<CardDefId, CardDefinition> cardMap = CreateCardMap();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        RunAggregate run = RunAggregate.StartNew(
            CreateCommander([UnitCardId, BannerCardId, OrderCardId, AugmentCardId]),
            CreateCommanderUnit(maxHp: 100),
            BattleModeKind.TacticalClash,
            99UL,
            map, itemPool: []);

        // Take damage in Skirmish first: 100 -> 50 HP.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, cards, relics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());

        // Forge 1: Rest heals 30% of 100 (= 30) -> 80 HP.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(80, run.CurrentHp);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        // Forge 2: Rest heals 30% of 100 (= 30), clamped to MaxHp (100).
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(3), cards, relics));
        Assert.Equal(RunOperationError.None, run.UseForgeRest());
        Assert.Equal(100, run.CurrentHp);

        // Forge 3: Upgrade once succeeds; double-upgrade is rejected; Order/Augment enchant rejected; Unit enchant succeeds.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(4), cards, relics));
        int unitRunCardId = run.Deck[0].RunCardId;
        int bannerRunCardId = run.Deck[1].RunCardId;
        int orderRunCardId = run.Deck[2].RunCardId;
        int augmentRunCardId = run.Deck[3].RunCardId;

        Assert.Equal(RunOperationError.None, run.UseForgeUpgrade(unitRunCardId));
        Assert.Equal(1, run.Deck[0].UpgradeLevel);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        // Forge 4: Double-upgrade rejected, Order/Augment enchant rejected, Banner enchant succeeds.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(5), cards, relics));
        Assert.Equal(RunOperationError.CardAlreadyUpgraded, run.UseForgeUpgrade(unitRunCardId));
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);

        Assert.Equal(RunOperationError.CardCannotBeEnchanted, run.UseForgeEnchant(orderRunCardId, TestEnchantmentId, cardMap));
        Assert.Null(run.Deck[2].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);

        Assert.Equal(RunOperationError.CardCannotBeEnchanted, run.UseForgeEnchant(augmentRunCardId, TestEnchantmentId, cardMap));
        Assert.Null(run.Deck[3].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);

        Assert.Equal(RunOperationError.None, run.UseForgeEnchant(bannerRunCardId, TestEnchantmentId, cardMap));
        Assert.Equal(TestEnchantmentId, run.Deck[1].EnchantmentId);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Fact]
    public void ForgeCampAllowsEnchantingUnitCardAndRejectsWrongPhase()
    {
        ActMap map = CreateLinearTestMap((MapNodeType.ForgeCamp, null, null));
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyDictionary<CardDefId, CardDefinition> cardMap = CreateCardMap();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        RunAggregate run = RunAggregate.StartNew(
            CreateCommander([UnitCardId, OrderCardId, UnitCardId, OrderCardId]),
            CreateCommanderUnit(100),
            BattleModeKind.TacticalClash,
            55UL,
            map, itemPool: []);

        Assert.Equal(RunOperationError.WrongPhase, run.UseForgeRest());
        Assert.Equal(RunOperationError.WrongPhase, run.UseForgeUpgrade(run.Deck[0].RunCardId));
        Assert.Equal(RunOperationError.WrongPhase, run.UseForgeEnchant(run.Deck[0].RunCardId, TestEnchantmentId, cardMap));

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, run.UseForgeEnchant(run.Deck[0].RunCardId, TestEnchantmentId, cardMap));
        Assert.Equal(TestEnchantmentId, run.Deck[0].EnchantmentId);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Fact]
    public void VoidMarketPurchasesAndCardRemovalEnforceSalvageDoubleBuyAndMinimumDeckSize()
    {
        ActMap map = CreateLinearTestMap(
            (MapNodeType.VoidMarket, null, null),
            (MapNodeType.VoidMarket, null, null),
            (MapNodeType.VoidMarket, null, null));

        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        // Start with 5 cards (1 above MinimumDeckSize = 4) and 400 Salvage.
        RunAggregate run = RunAggregate.StartNew(
            CreateCommander([UnitCardId, BannerCardId, OrderCardId, AugmentCardId, UnitCardId]),
            CreateCommanderUnit(100),
            BattleModeKind.TacticalClash,
            101UL,
            map, itemPool: [],
            startingSalvage: 400);

        // Shop 1: Buy a card, buy a relic, remove a card down to 4.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunPhase.VoidMarket, run.Phase);
        Assert.NotNull(run.ActiveShop);

        ShopCardOffer cardOffer = run.ActiveShop.Cards[0];
        int salvageBefore = run.Salvage;
        int deckBefore = run.Deck.Count;
        Assert.Equal(RunOperationError.None, run.BuyShopCard(cardOffer.OfferIndex));
        Assert.Equal(salvageBefore - cardOffer.Price, run.Salvage);
        Assert.Equal(deckBefore + 1, run.Deck.Count);
        Assert.True(run.ActiveShop.Cards[0].IsPurchased);

        // Reject double-purchase of card offer.
        Assert.Equal(RunOperationError.OfferAlreadyPurchased, run.BuyShopCard(cardOffer.OfferIndex));

        ShopRelicOffer relicOffer = run.ActiveShop.Relics[0];
        salvageBefore = run.Salvage;
        Assert.Equal(RunOperationError.None, run.BuyShopRelic(relicOffer.OfferIndex));
        Assert.Equal(salvageBefore - relicOffer.Price, run.Salvage);
        Assert.Contains(relicOffer.RelicDefId, run.Relics);
        Assert.True(run.ActiveShop.Relics[0].IsPurchased);

        // Reject double-purchase of relic offer.
        Assert.Equal(RunOperationError.OfferAlreadyPurchased, run.BuyShopRelic(relicOffer.OfferIndex));

        // Remove two cards? Second removal in same shop is rejected even if deck > 4 and Salvage enough.
        salvageBefore = run.Salvage;
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(run.Deck[0].RunCardId));
        Assert.Equal(salvageBefore - run.ActiveShop.CardRemovalPrice, run.Salvage);
        Assert.True(run.ActiveShop.CardRemovalUsed);
        Assert.Equal(RunOperationError.CardRemovalAlreadyUsed, run.RemoveCardAtShop(run.Deck[0].RunCardId));

        Assert.Equal(RunOperationError.None, run.LeaveShop());
        Assert.Null(run.ActiveShop);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        // Shop 2: Remove one more card so Deck.Count == MinimumDeckSize (4), then verify Shop 3 rejects removal below 4.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(5, run.Deck.Count);
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(run.Deck[0].RunCardId));
        Assert.Equal(RunAggregate.MinimumDeckSize, run.Deck.Count);
        Assert.Equal(RunOperationError.None, run.LeaveShop());

        // Shop 3: Reject removing below MinimumDeckSize (4) AND reject insufficient Salvage.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(3), cards, relics));
        Assert.NotNull(run.ActiveShop);
        Assert.Equal(RunOperationError.DeckAtMinimumSize, run.RemoveCardAtShop(run.Deck[0].RunCardId));
        Assert.Equal(RunAggregate.MinimumDeckSize, run.Deck.Count);

        // Relic offer costs 120..180; after max 95 + 180 + 60 + 60 = 395 or min 45 + 120 + 60 + 60 = 285 spent, Salvage <= 115 < 120.
        ShopRelicOffer unaffordableRelic = run.ActiveShop.Relics[0];
        Assert.True(run.Salvage < unaffordableRelic.Price);
        Assert.Equal(RunOperationError.InsufficientSalvage, run.BuyShopRelic(unaffordableRelic.OfferIndex));

        // If Salvage is below a card offer price, BuyShopCard also fails.
        ShopCardOffer? unaffordableCard = run.ActiveShop.Cards.FirstOrDefault(c => c.Price > run.Salvage);
        if (unaffordableCard is not null)
        {
            Assert.NotEqual(RunOperationError.None, run.BuyShopCard(unaffordableCard.OfferIndex));
        }
    }

    [Fact]
    public void VoidMarketRejectsInsufficientSalvageForCardAndRemoval()
    {
        ActMap map = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        RunAggregate poorRun = RunAggregate.StartNew(
            CreateCommander(),
            CreateCommanderUnit(100),
            BattleModeKind.TacticalClash,
            202UL,
            map, itemPool: [],
            startingSalvage: 10);

        Assert.Equal(RunOperationError.None, poorRun.SelectNode(new MapNodeId(1), cards, relics));
        Assert.NotNull(poorRun.ActiveShop);

        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.BuyShopCard(poorRun.ActiveShop.Cards[0].OfferIndex));
        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.BuyShopRelic(poorRun.ActiveShop.Relics[0].OfferIndex));
        Assert.Equal(RunOperationError.InsufficientSalvage, poorRun.RemoveCardAtShop(poorRun.Deck[0].RunCardId));
        Assert.Equal(10, poorRun.Salvage);
    }

    [Fact]
    public void AnomalyShrineEnforcesSalvageCheckNoDoubleHealAndLethalDefeat()
    {
        var event1Id = new AnomalyEventDefId("evt_1");
        var event2Id = new AnomalyEventDefId("evt_2");
        var event3Id = new AnomalyEventDefId("evt_3");

        var evt1 = new AnomalyEventDefinition(
            event1Id,
            "Shattered Forge",
            "Choice test",
            [
                new AnomalyChoiceDefinition("Pay 50 Salvage", "Paid", SalvageDelta: -50),
                new AnomalyChoiceDefinition("Gain +10 MaxHp & +5 Hp", "No double heal", HpDelta: 5, MaxHpDelta: 10)
            ]);

        var evt2 = new AnomalyEventDefinition(
            event2Id,
            "Vitality Well",
            "MaxHp only test",
            [
                new AnomalyChoiceDefinition("Gain +10 MaxHp only", "Healed by MaxHp delta", HpDelta: 0, MaxHpDelta: 10)
            ]);

        var evt3 = new AnomalyEventDefinition(
            event3Id,
            "Blood Altar",
            "Lethal test",
            [
                new AnomalyChoiceDefinition("Bleed out", "Fatal", HpDelta: -200)
            ]);

        ActMap map = CreateLinearTestMap(
            (MapNodeType.Skirmish, new EncounterDefId("enc_1"), null),
            (MapNodeType.AnomalyShrine, null, event1Id),
            (MapNodeType.AnomalyShrine, null, event2Id),
            (MapNodeType.AnomalyShrine, null, event3Id));

        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        RunAggregate run = RunAggregate.StartNew(
            CreateCommander(),
            CreateCommanderUnit(maxHp: 100),
            BattleModeKind.TacticalClash,
            303UL,
            map, itemPool: [],
            startingSalvage: 0);

        // Win Skirmish at 50 HP -> Salvage becomes 35 (< 50).
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, cards, relics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(35, run.Salvage);
        Assert.Equal(50, run.CurrentHp);

        // Anomaly 1: Rejects -50 Salvage choice when player only has 35 Salvage.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(RunPhase.AnomalyShrine, run.Phase);
        Assert.Equal(RunOperationError.InsufficientSalvage, run.ResolveAnomalyChoice(0, evt1, cards, relics));
        Assert.Equal(RunPhase.AnomalyShrine, run.Phase);

        // Rejects mismatched event definition.
        Assert.Equal(RunOperationError.AnomalyEventMismatch, run.ResolveAnomalyChoice(0, evt2, cards, relics));

        // Choice 1: MaxHpDelta = +10 AND HpDelta = +5 -> must NOT double-heal (+10 + 5 = 65); only +5 (55).
        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(1, evt1, cards, relics));
        Assert.Equal(110, run.MaxHp);
        Assert.Equal(55, run.CurrentHp);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        // Anomaly 2: MaxHpDelta = +10 with HpDelta = 0 -> increases both MaxHp and CurrentHp by +10 (55 -> 65).
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(3), cards, relics));
        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0, evt2, cards, relics));
        Assert.Equal(120, run.MaxHp);
        Assert.Equal(65, run.CurrentHp);

        // Anomaly 3: Lethal HP loss transitions to Defeat with CurrentHp == 0.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(4), cards, relics));
        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0, evt3, cards, relics));
        Assert.Equal(0, run.CurrentHp);
        Assert.Equal(RunPhase.Defeat, run.Phase);
    }

    [Fact]
    public void ToMementoAndFromMementoRoundTripPreservesFullStateAndStepSeedSequence()
    {
        var eventId = new AnomalyEventDefId("evt_roundtrip");
        var evt = new AnomalyEventDefinition(
            eventId,
            "Echo Chamber",
            "Gain relic and summary",
            [new AnomalyChoiceDefinition("Take Relic", "Claimed relic.", SalvageDelta: 15, GrantRandomRelic: true)]);

        ActMap map = CreateLinearTestMap(
            (MapNodeType.Skirmish, new EncounterDefId("enc_1"), null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.AnomalyShrine, null, eventId),
            (MapNodeType.Elite, new EncounterDefId("enc_elite"), null));

        CommanderDefinition commander = CreateCommander();
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyDictionary<CardDefId, CardDefinition> cardMap = CreateCardMap();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        RunAggregate original = RunAggregate.StartNew(commander, CreateCommanderUnit(100), BattleModeKind.TacticalClash, 0x9988776655443322UL, map, itemPool: [], startingSalvage: 80);

        // Progress through Skirmish + reward, Forge upgrade, Forge enchant, Anomaly relic, and Elite battle reward.
        Assert.Equal(RunOperationError.None, original.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, original.CompleteBattle(BattleOutcome.Victory, 76, cards, relics));
        Assert.Equal(RunOperationError.None, original.ClaimRewardCard(original.PendingReward!.CardChoices[0]));
        Assert.Equal(RunOperationError.None, original.FinishRewardAndReturnToMap());

        Assert.Equal(RunOperationError.None, original.SelectNode(new MapNodeId(2), cards, relics));
        Assert.Equal(RunOperationError.None, original.UseForgeUpgrade(original.Deck[0].RunCardId));

        Assert.Equal(RunOperationError.None, original.SelectNode(new MapNodeId(3), cards, relics));
        Assert.Equal(RunOperationError.None, original.UseForgeEnchant(original.Deck[0].RunCardId, TestEnchantmentId, cardMap));

        Assert.Equal(RunOperationError.None, original.SelectNode(new MapNodeId(4), cards, relics));
        Assert.Equal(RunOperationError.None, original.ResolveAnomalyChoice(0, evt, cards, relics));

        Assert.Equal(RunOperationError.None, original.SelectNode(new MapNodeId(5), cards, relics));
        Assert.Equal(RunOperationError.None, original.CompleteBattle(BattleOutcome.Victory, 64, cards, relics));

        RunMemento memento = original.ToMemento();
        RunAggregate restored = RunAggregate.FromMemento(memento, commander, map);

        Assert.Equal(original.RunId, restored.RunId);
        Assert.Equal(original.Seed, restored.Seed);
        Assert.Equal(original.Commander.Id, restored.Commander.Id);
        Assert.Equal(original.Mode, restored.Mode);
        Assert.Equal(original.ActNumber, restored.ActNumber);
        Assert.Equal(original.CurrentHp, restored.CurrentHp);
        Assert.Equal(original.MaxHp, restored.MaxHp);
        Assert.Equal(original.Salvage, restored.Salvage);
        Assert.Equal(original.StepCounter, restored.StepCounter);
        Assert.Equal(original.BattlesWon, restored.BattlesWon);
        Assert.Equal(original.ElitesDefeated, restored.ElitesDefeated);
        Assert.Equal(original.CurrentNodeId, restored.CurrentNodeId);
        Assert.Equal(original.VisitedNodeIds.OrderBy(static id => id), restored.VisitedNodeIds.OrderBy(static id => id));
        Assert.Equal(original.Phase, restored.Phase);
        Assert.Equal(original.Deck, restored.Deck);
        Assert.Equal(original.Relics, restored.Relics);
        Assert.Equal(original.ActiveEventId, restored.ActiveEventId);
        Assert.Equal(original.LastEventSummary, restored.LastEventSummary);

        Assert.NotNull(restored.PendingReward);
        Assert.Equal(original.PendingReward!.SalvageReward, restored.PendingReward.SalvageReward);
        Assert.Equal(original.PendingReward.CardChoices, restored.PendingReward.CardChoices);
        Assert.Equal(original.PendingReward.RelicReward, restored.PendingReward.RelicReward);
        Assert.Equal(original.PendingReward.CardClaimed, restored.PendingReward.CardClaimed);
        Assert.Equal(original.PendingReward.RelicClaimed, restored.PendingReward.RelicClaimed);

        // Verify NextRunCardId preserved by claiming another card on both.
        CardDefId rewardCard = original.PendingReward.CardChoices[0];
        Assert.Equal(RunOperationError.None, original.ClaimRewardCard(rewardCard));
        Assert.Equal(RunOperationError.None, restored.ClaimRewardCard(rewardCard));
        Assert.Equal(original.Deck[^1].RunCardId, restored.Deck[^1].RunCardId);

        // Verify deterministic DeriveStepSeed sequence matches across multiple calls.
        ulong[] salts = [0x1111UL, 0x2222UL, 0x3333UL];
        foreach (ulong salt in salts)
        {
            Assert.Equal(original.DeriveStepSeed(salt), restored.DeriveStepSeed(salt));
        }
    }

    [Fact]
    public void BreachDepthModifiersForDepthCoversZeroThroughFiveAndClampsOutOfRange()
    {
        BreachDepthModifiers clampedLow = BreachDepthModifiers.ForDepth(-5);
        BreachDepthModifiers depth0 = BreachDepthModifiers.ForDepth(0);
        Assert.Equal(0, clampedLow.Depth);
        Assert.Equal(depth0, clampedLow);
        Assert.Equal("Standard Breach", depth0.Title);
        Assert.Equal(1.0, depth0.EnemyHpMultiplier);
        Assert.Equal(1.0, depth0.EnemyDamageMultiplier);
        Assert.Equal(1.0, depth0.ShopPriceMultiplier);
        Assert.Equal(0, depth0.StartingSalvageDelta);
        Assert.Equal(0, depth0.WavePulseReduction);
        Assert.Equal(1.0, depth0.EliteBossHpBonusMultiplier);
        Assert.Equal(1.0, depth0.EliteBossCooldownMultiplier);
        Assert.Equal(0, depth0.StartingCommanderMaxHpDelta);
        Assert.Single(depth0.ActiveRuleSummaries);

        BreachDepthModifiers depth1 = BreachDepthModifiers.ForDepth(1);
        Assert.Equal(1, depth1.Depth);
        Assert.Equal("Reinforced Vanguard", depth1.Title);
        Assert.Equal(1.12, depth1.EnemyHpMultiplier);
        Assert.Equal(1.0, depth1.EnemyDamageMultiplier);
        Assert.Single(depth1.ActiveRuleSummaries);

        BreachDepthModifiers depth2 = BreachDepthModifiers.ForDepth(2);
        Assert.Equal(2, depth2.Depth);
        Assert.Equal("Hardened Ordnance", depth2.Title);
        Assert.Equal(1.12, depth2.EnemyHpMultiplier);
        Assert.Equal(1.12, depth2.EnemyDamageMultiplier);
        Assert.Equal(2, depth2.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth3 = BreachDepthModifiers.ForDepth(3);
        Assert.Equal(3, depth3.Depth);
        Assert.Equal("Volatile Economy", depth3.Title);
        Assert.Equal(1.15, depth3.ShopPriceMultiplier);
        Assert.Equal(-15, depth3.StartingSalvageDelta);
        Assert.Equal(3, depth3.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth4 = BreachDepthModifiers.ForDepth(4);
        Assert.Equal(4, depth4.Depth);
        Assert.Equal("Accelerated Waves", depth4.Title);
        Assert.Equal(1, depth4.WavePulseReduction);
        Assert.Equal(4, depth4.ActiveRuleSummaries.Count);

        BreachDepthModifiers depth5 = BreachDepthModifiers.ForDepth(5);
        BreachDepthModifiers clampedHigh = BreachDepthModifiers.ForDepth(99);
        Assert.Equal(5, clampedHigh.Depth);
        Assert.Equal(depth5, clampedHigh);
        Assert.Equal("Astral Singularity", depth5.Title);
        Assert.Equal(1.15, depth5.EliteBossHpBonusMultiplier);
        Assert.Equal(0.85, depth5.EliteBossCooldownMultiplier);
        Assert.Equal(-10, depth5.StartingCommanderMaxHpDelta);
        Assert.Equal(5, depth5.ActiveRuleSummaries.Count);
    }

    [Fact]
    public void MetaProfileRecordRunEnforcesIdempotencyRecentCapAndHighestDepthByCommander()
    {
        MetaProfile profile = MetaProfile.Empty;
        Assert.Equal(-1, profile.HighestBreachDepthCleared);
        Assert.Equal(0, profile.TotalRuns);
        Assert.Equal(0, profile.TotalVictories);
        Assert.Empty(profile.RecentRuns);

        var t0 = new DateTimeOffset(2026, 11, 29, 6, 0, 0, TimeSpan.Zero);

        // Defeat does not advance highest cleared depth or victories.
        profile = profile.RecordRun(new RunHistoryEntry(
            "run-1", 1UL, new CommanderDefId("vaelis"), "Vaelis", BattleModeKind.TacticalClash, 2, false, 2, 3, 1, t0));
        Assert.Equal(1, profile.TotalRuns);
        Assert.Equal(0, profile.TotalVictories);
        Assert.Equal(-1, profile.HighestBreachDepthCleared);
        Assert.Empty(profile.HighestDepthByCommander);

        // Victory updates global and per-commander highest depth.
        var vaelisWin = new RunHistoryEntry(
            "run-2", 2UL, new CommanderDefId("vaelis"), "Vaelis", BattleModeKind.TacticalClash, 2, true, 3, 9, 2, t0.AddMinutes(10));
        profile = profile.RecordRun(vaelisWin);
        Assert.Equal(2, profile.TotalRuns);
        Assert.Equal(1, profile.TotalVictories);
        Assert.Equal(2, profile.HighestBreachDepthCleared);
        Assert.Equal(2, profile.HighestDepthByCommander["vaelis"]);

        // Re-recording same RunId is idempotent.
        MetaProfile duplicate = profile.RecordRun(vaelisWin);
        Assert.Same(profile, duplicate);

        // Second commander victory at higher depth updates global max and keeps first commander's depth.
        profile = profile.RecordRun(new RunHistoryEntry(
            "run-3", 3UL, new CommanderDefId("kaelen"), "Kaelen", BattleModeKind.RealtimeBlitz, 4, true, 3, 10, 3, t0.AddMinutes(20)));
        Assert.Equal(4, profile.HighestBreachDepthCleared);
        Assert.Equal(4, profile.HighestDepthByCommander["kaelen"]);
        Assert.Equal(2, profile.HighestDepthByCommander["vaelis"]);

        // Lower-depth victory for kaelen does not downgrade highest depth.
        profile = profile.RecordRun(new RunHistoryEntry(
            "run-4", 4UL, new CommanderDefId("kaelen"), "Kaelen", BattleModeKind.TacticalClash, 1, true, 3, 8, 1, t0.AddMinutes(30)));
        Assert.Equal(4, profile.HighestDepthByCommander["kaelen"]);

        // Cap RecentRuns at MaxRecentRuns (20) while TotalRuns keeps incrementing.
        for (int i = 5; i <= 25; i++)
        {
            profile = profile.RecordRun(new RunHistoryEntry(
                $"run-{i}", (ulong)i, new CommanderDefId("vaelis"), "Vaelis", BattleModeKind.TacticalClash, 0, false, 1, 1, 0, t0.AddMinutes(i)));
        }

        Assert.Equal(25, profile.TotalRuns);
        Assert.Equal(MetaProfile.MaxRecentRuns, profile.RecentRuns.Count);
        Assert.Equal("run-25", profile.RecentRuns[0].RunId);
        Assert.Equal("run-6", profile.RecentRuns[^1].RunId);
    }

    [Fact]
    public void BreachDepthThreeAndFiveScaleEconomyMaxHpShopPricesAndMementoRoundTrip()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        ActMap map0 = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));
        ActMap map3 = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));
        ActMap map5 = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));

        RunAggregate depth0 = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0xABCDUL, map0, itemPool: [], startingSalvage: 80, breachDepth: 0);
        RunAggregate depth3 = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0xABCDUL, map3, itemPool: [], startingSalvage: 80, breachDepth: 3);
        RunAggregate depth5 = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0xABCDUL, map5, itemPool: [], startingSalvage: 80, breachDepth: 5);

        Assert.Equal(0, depth0.BreachDepth);
        Assert.Equal(100, depth0.MaxHp);
        Assert.Equal(80, depth0.Salvage);

        Assert.Equal(3, depth3.BreachDepth);
        Assert.Equal(100, depth3.MaxHp);
        Assert.Equal(65, depth3.Salvage);

        Assert.Equal(5, depth5.BreachDepth);
        Assert.Equal(90, depth5.MaxHp);
        Assert.Equal(90, depth5.CurrentHp);
        Assert.Equal(65, depth5.Salvage);

        Assert.Equal(RunOperationError.None, depth0.SelectNode(new MapNodeId(1), cards, relics));
        Assert.Equal(RunOperationError.None, depth3.SelectNode(new MapNodeId(1), cards, relics));

        Assert.NotNull(depth0.ActiveShop);
        Assert.NotNull(depth3.ActiveShop);
        Assert.Equal(RunAggregate.DefaultShopCardRemovalPrice, depth0.ActiveShop!.CardRemovalPrice);
        Assert.Equal(69, depth3.ActiveShop!.CardRemovalPrice); // 60 * 1.15 = 69

        for (int i = 0; i < depth0.ActiveShop.Cards.Count; i++)
        {
            int expectedScaled = (int)Math.Max(10, Math.Round(depth0.ActiveShop.Cards[i].Price * 1.15));
            Assert.Equal(expectedScaled, depth3.ActiveShop.Cards[i].Price);
        }

        RunMemento memento5 = depth5.ToMemento();
        Assert.Equal(5, memento5.BreachDepth);
        RunAggregate restored5 = RunAggregate.FromMemento(memento5, commander, map5);
        Assert.Equal(5, restored5.BreachDepth);
        Assert.Equal(90, restored5.MaxHp);
        Assert.Equal(65, restored5.Salvage);
    }

    [Fact]
    public void SectorScalingPolicyEscalatesAcrossActsFloorsAndOverclockedApexModifiers()
    {
        SectorCombatScaling act1F0 = SectorScalingPolicy.Compute(1, 0, false, SectorModifier.None, 0);
        SectorCombatScaling act1F8 = SectorScalingPolicy.Compute(1, 8, false, SectorModifier.None, 0);
        SectorCombatScaling act2F0 = SectorScalingPolicy.Compute(2, 0, false, SectorModifier.None, 0);
        SectorCombatScaling act3F6 = SectorScalingPolicy.Compute(3, 6, true, SectorModifier.Overclocked, 0);

        Assert.Equal(1.0, act1F0.EnemyHpMultiplier);
        Assert.Equal(1.0, act1F0.EnemyDamageMultiplier);
        Assert.True(act1F8.EnemyHpMultiplier > act1F0.EnemyHpMultiplier);
        Assert.True(act2F0.EnemyHpMultiplier >= 1.15);
        Assert.True(act2F0.EnemyDamageMultiplier >= 1.10);
        Assert.Equal(1, act2F0.EnemyBonusArmor);
        Assert.True(act3F6.EnemyHpMultiplier > 1.70);
        Assert.True(act3F6.EnemyStartingShieldFlat >= 25);
        Assert.Equal(2, act3F6.EnemyBonusArmor);
    }

    [Fact]
    public void TreasureVaultAndArmoryRelaySupportAllChoicesAndPersistenceRoundTrip()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        IReadOnlyList<ItemDefinition> items =
        [
            new ItemDefinition(new ItemDefId("item_a"), "Arc Core", "Bonus attack", ItemRarity.Common, BonusAttack: 4),
            new ItemDefinition(new ItemDefId("item_b"), "Aegis Matrix", "Bonus shield", ItemRarity.Rare, StartingShield: 15),
            new ItemDefinition(new ItemDefId("item_c"), "Singularity Coil", "Mythic boost", ItemRarity.Mythic, BonusFlux: 12)
        ];

        ActMap map = CreateLinearTestMap(
            actNumber: 2,
            (MapNodeType.TreasureVault, null, null),
            (MapNodeType.ArmoryRelay, null, null),
            (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));

        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0x998877UL, map, itemPool: [], startingSalvage: 50);

        // 1. Enter TreasureVault and test memento round-trip while inside vault.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics, items));
        Assert.Equal(RunPhase.TreasureVault, run.Phase);
        Assert.NotNull(run.ActiveVault);
        Assert.NotNull(run.ActiveVault!.OfferedItemId);
        Assert.NotNull(run.ActiveVault.OfferedRelicId);

        RunAggregate restoredVault = RunAggregate.FromMemento(run.ToMemento(), commander, map);
        Assert.Equal(RunPhase.TreasureVault, restoredVault.Phase);
        Assert.Equal(run.ActiveVault, restoredVault.ActiveVault);

        Assert.Equal(RunOperationError.None, run.ClaimVaultSalvageCache());
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.True(run.Salvage > 50);
        Assert.Contains(run.Deck, static c => c.UpgradeLevel > 0);

        // 2. Enter ArmoryRelay and replicate a deck card cleanly.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cards, relics, items));
        Assert.Equal(RunPhase.ArmoryRelay, run.Phase);
        Assert.NotNull(run.ActiveArmory);
        Assert.NotEmpty(run.ActiveArmory!.GearChoices);
        Assert.NotEmpty(run.ActiveArmory.RequisitionCards);
        Assert.Equal(1, run.ActiveArmory.RequisitionUpgradeLevel); // Act 2 Armory offers +1 cards

        int deckBefore = run.Deck.Count;
        RunCardEntry cardToCopy = run.Deck[0];
        Assert.Equal(RunOperationError.None, run.ReplicateDeckCardAtArmory(cardToCopy.RunCardId));
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal(deckBefore + 1, run.Deck.Count);
        Assert.Equal(cardToCopy.CardDefId, run.Deck[^1].CardDefId);
    }

    [Fact]
    public void ApexOverclockedEliteAllowsBothSpoilsAndFluxSurgeDropsPreUpgradedCards()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        IReadOnlyList<ItemDefinition> items =
        [
            new ItemDefinition(new ItemDefId("item_mythic"), "Apex Core", "Mythic", ItemRarity.Mythic, BonusAttack: 8)
        ];

        var apexNode = new MapNode(new MapNodeId(1), 0, 0, MapNodeType.Elite, new EncounterDefId("enc_elite"), null, [new MapNodeId(2)], SectorModifier.Overclocked);
        var surgeNode = new MapNode(new MapNodeId(2), 1, 0, MapNodeType.Skirmish, new EncounterDefId("enc_skirm"), null, [new MapNodeId(3)], SectorModifier.FluxSurge);
        var bossNode = new MapNode(new MapNodeId(3), 2, 0, MapNodeType.Boss, new EncounterDefId("enc_boss"), null, []);
        var map = new ActMap(2, 3, 1, [apexNode, surgeNode, bossNode], bossNode.Id);

        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0x5151UL, map, itemPool: [], startingSalvage: 0);

        // Apex Elite: allows claiming BOTH Relic and Gear + boosted salvage.
        Assert.Equal(RunOperationError.None, run.SelectNode(apexNode.Id, cards, relics, items));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 90, cards, relics, items));
        Assert.NotNull(run.PendingReward);
        Assert.True(run.PendingReward!.AllowBothMajorSpoils);
        Assert.Equal(RunOperationError.None, run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());

        // Flux Surge: guarantees all reward cards drop pre-upgraded (+1) and enter deck upgraded.
        Assert.Equal(RunOperationError.None, run.SelectNode(surgeNode.Id, cards, relics, items));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 85, cards, relics, items));
        Assert.NotNull(run.PendingReward?.CardUpgradeLevels);
        Assert.All(run.PendingReward!.CardUpgradeLevels!, static lvl => Assert.Equal(1, lvl));

        CardDefId picked = run.PendingReward.CardChoices[0];
        Assert.Equal(RunOperationError.None, run.ClaimRewardCard(picked));
        Assert.Equal(1, run.Deck[^1].UpgradeLevel);
    }

    [Fact]
    public void VoidMarketGeneratesSixCuratedSlotsWithExoticSlotAndFallback()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        List<CardDefinition> richPool =
        [
            .. CreateCardPool(),
            new CardDefinition(new CardDefId("card_exotic_chrono"), "Chrono Reaver", "Exotic unit", CardType.Unit, 2, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_chrono"), FactionTag: "chrono", Rarity: CardRarity.Rare),
            new CardDefinition(new CardDefId("card_exotic_ossuary"), "Ossuary Malediction", "Exotic order", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "ossuary", Rarity: CardRarity.Heroic)
        ];
        Dictionary<CardDefId, CardDefinition> richMap = richPool.ToDictionary(static c => c.Id);

        ActMap map = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));
        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0xCAFE01UL, map, itemPool: [], startingSalvage: 500);

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), richPool, relics));
        ShopState shop = run.ActiveShop!;

        Assert.Equal(6, shop.Cards.Count);
        Assert.Equal(6, shop.Cards.Select(static c => c.CardDefId).Distinct().Count());
        Assert.Equal(CardType.Unit, richMap[shop.Cards[0].CardDefId].CardType);
        Assert.Equal(CardType.Unit, richMap[shop.Cards[1].CardDefId].CardType);
        Assert.Equal(CardType.Order, richMap[shop.Cards[2].CardDefId].CardType);
        Assert.Equal(CardType.Order, richMap[shop.Cards[3].CardDefId].CardType);
        Assert.True(richMap[shop.Cards[4].CardDefId].CardType is CardType.Banner or CardType.Augment);

        ShopCardOffer exoticOffer = shop.Cards[5];
        Assert.True(exoticOffer.IsExotic);
        CardDefinition exoticCard = richMap[exoticOffer.CardDefId];
        Assert.False(string.Equals(exoticCard.FactionTag, commander.FactionTag, StringComparison.OrdinalIgnoreCase));
        Assert.False(string.Equals(exoticCard.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase));

        // Synthetic pool with no off-faction cards falls back gracefully with IsExotic = false.
        IReadOnlyList<CardDefinition> monoPool = CreateCardPool();
        RunAggregate monoRun = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0xCAFE02UL, map, itemPool: [], startingSalvage: 500);
        Assert.Equal(RunOperationError.None, monoRun.SelectNode(new MapNodeId(1), monoPool, relics));
        Assert.Equal(6, monoRun.ActiveShop!.Cards.Count);
        Assert.All(monoRun.ActiveShop.Cards, static offer => Assert.False(offer.IsExotic));
    }

    [Fact]
    public void VoidMarketRerollRefreshesOffersEscalatesPriceAndPreservesPurchasedRelicsAndRemoval()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<RelicDefinition> relics =
        [
            .. CreateRelicPool(),
            new RelicDefinition(new RelicDefId("relic_pool_4"), "Chrono Gyro", "Extra", Rarity: RelicRarity.Rare, FactionTag: "neutral"),
            new RelicDefinition(new RelicDefId("relic_pool_5"), "Aegis Sigil", "Extra", Rarity: RelicRarity.Common, FactionTag: "vanguard")
        ];
        List<CardDefinition> cards =
        [
            .. CreateCardPool(),
            new CardDefinition(new CardDefId("card_u3"), "Vanguard Pikeman", "Unit", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_pike"), FactionTag: "vanguard", Rarity: CardRarity.Common),
            new CardDefinition(new CardDefId("card_o3"), "Aegis Volley", "Order", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "vanguard", Rarity: CardRarity.Common),
            new CardDefinition(new CardDefId("card_exotic_1"), "Chrono Anchor", "Exotic", CardType.Unit, 2, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_anchor"), FactionTag: "chrono", Rarity: CardRarity.Rare),
            new CardDefinition(new CardDefId("card_exotic_2"), "Ossuary Husk", "Exotic", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "ossuary", Rarity: CardRarity.Rare)
        ];
        IReadOnlyList<ItemDefinition> items =
        [
            new(new ItemDefId("item_1"), "Arc Core", "Item 1", ItemRarity.Common, BonusAttack: 2),
            new(new ItemDefId("item_2"), "Flux Plate", "Item 2", ItemRarity.Rare, BonusArmor: 3),
            new(new ItemDefId("item_3"), "Void Coil", "Item 3", ItemRarity.Mythic, BonusFlux: 6)
        ];

        ActMap map = CreateLinearTestMap((MapNodeType.VoidMarket, null, null));
        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0x7711UL, map, itemPool: [], startingSalvage: 500);

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics, items));
        ShopState initialShop = run.ActiveShop!;
        Assert.Equal(RunAggregate.DefaultShopRerollBasePrice, initialShop.RerollPrice);
        Assert.Equal(0, initialShop.RerollCount);

        // Purchase relic slot 0 and use Card Removal before rerolling.
        ShopRelicOffer boughtRelic = initialShop.Relics[0];
        Assert.Equal(RunOperationError.None, run.BuyShopRelic(boughtRelic.OfferIndex));
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(run.Deck[0].RunCardId));
        int salvageBeforeReroll = run.Salvage;
        int stepBeforeReroll = run.StepCounter;
        RelicDefId unpurchasedRelicBefore = run.ActiveShop!.Relics[1].RelicDefId;

        Assert.Equal(RunOperationError.None, run.RerollShop(cards, relics, items));
        ShopState rerolled = run.ActiveShop!;

        Assert.Equal(salvageBeforeReroll - initialShop.RerollPrice, run.Salvage);
        Assert.True(run.StepCounter > stepBeforeReroll);
        Assert.Equal(1, rerolled.RerollCount);
        Assert.Equal(RunAggregate.DefaultShopRerollBasePrice + RunAggregate.DefaultShopRerollIncrement, rerolled.RerollPrice);
        Assert.True(rerolled.CardRemovalUsed);
        Assert.Equal(initialShop.CardRemovalPrice, rerolled.CardRemovalPrice);

        // Purchased relic slot stays purchased; unpurchased relic slot refreshes when other unowned relics exist.
        Assert.True(rerolled.Relics[0].IsPurchased);
        Assert.Equal(boughtRelic.RelicDefId, rerolled.Relics[0].RelicDefId);
        Assert.False(rerolled.Relics[1].IsPurchased);
        Assert.NotEqual(unpurchasedRelicBefore, rerolled.Relics[1].RelicDefId);
        Assert.Equal(6, rerolled.Cards.Count);

        // Second reroll escalates price again and rejects if Salvage is insufficient.
        Assert.Equal(RunOperationError.None, run.RerollShop(cards, relics, items));
        Assert.Equal(2, run.ActiveShop!.RerollCount);
        Assert.Equal(RunAggregate.DefaultShopRerollBasePrice + (2 * RunAggregate.DefaultShopRerollIncrement), run.ActiveShop.RerollPrice);

        RunAggregate brokeRun = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 0x7712UL, map, itemPool: [], startingSalvage: 10);
        Assert.Equal(RunOperationError.None, brokeRun.SelectNode(new MapNodeId(1), cards, relics, items));
        Assert.Equal(RunOperationError.InsufficientSalvage, brokeRun.RerollShop(cards, relics, items));
    }

    [Fact]
    public void ActThreeShopPreUpgradesCardsAndBuyShopCardPreservesUpgradeLevel()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        ActMap act3Map = CreateLinearTestMap(actNumber: 3, (MapNodeType.VoidMarket, null, null));

        ShopCardOffer? upgradedOffer = null;
        RunAggregate? targetRun = null;
        for (ulong seed = 1; seed <= 30 && upgradedOffer is null; seed++)
        {
            RunAggregate candidate = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, seed, act3Map, itemPool: [], startingSalvage: 500);
            Assert.Equal(RunOperationError.None, candidate.SelectNode(new MapNodeId(1), cards, relics));
            upgradedOffer = candidate.ActiveShop!.Cards.FirstOrDefault(static o => o.UpgradeLevel > 0);
            if (upgradedOffer is not null)
            {
                targetRun = candidate;
            }
        }

        Assert.NotNull(targetRun);
        Assert.NotNull(upgradedOffer);
        Assert.Equal(RunOperationError.None, targetRun!.BuyShopCard(upgradedOffer!.OfferIndex));
        Assert.Equal(upgradedOffer.UpgradeLevel, targetRun.Deck[^1].UpgradeLevel);
    }

    [Fact]
    public void RecencyMemoryTracksMaxEighteenCardsRoundTripsMementoAndAvoidsThreeSameTypeRewards()
    {
        CommanderDefinition commander = CreateCommander();
        UnitDefinition commanderUnit = CreateCommanderUnit(maxHp: 100);
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();

        // Pool dominated by Orders plus 1 Unit so PickScaledRewardCards (3 choices) must pick the Unit instead of 3 Orders.
        var diversePool = new List<CardDefinition>();
        for (int i = 0; i < 12; i++)
        {
            diversePool.Add(new CardDefinition(
                new CardDefId($"order_{i}"),
                $"Order {i}",
                "Order",
                CardType.Order,
                1,
                CardTargetRule.AnyEnemy,
                FactionTag: "vanguard",
                Rarity: CardRarity.Common));
        }
        diversePool.Add(new CardDefinition(
            new CardDefId("sole_unit"),
            "Sole Unit",
            "Unit",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: new UnitDefId("u_sole"),
            FactionTag: "vanguard",
            Rarity: CardRarity.Common));

        ActMap map = CreateLinearTestMap(
            (MapNodeType.Skirmish, new EncounterDefId("e1"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e2"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e3"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e4"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e5"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e6"), null),
            (MapNodeType.Skirmish, new EncounterDefId("e7"), null));

        // Even with 12 Orders vs 1 Unit, across seeds every 3-card reward contains >1 CardType when another exists.
        for (ulong seed = 10; seed <= 25; seed++)
        {
            RunAggregate testRun = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, seed, map, itemPool: []);
            Assert.Equal(RunOperationError.None, testRun.SelectNode(new MapNodeId(1), diversePool, relics));
            Assert.Equal(RunOperationError.None, testRun.CompleteBattle(BattleOutcome.Victory, 90, diversePool, relics));
            Dictionary<CardDefId, CardDefinition> mapDict = diversePool.ToDictionary(static c => c.Id);
            int distinctTypes = testRun.PendingReward!.CardChoices.Select(id => mapDict[id].CardType).Distinct().Count();
            Assert.True(distinctTypes >= 2);
        }

        // Verify recency memory caps at MaxRecentOfferedCards (18) and survives ToMemento/FromMemento.
        var bigPool = new List<CardDefinition>();
        for (int i = 0; i < 30; i++)
        {
            bigPool.Add(new CardDefinition(
                new CardDefId($"big_card_{i}"),
                $"Big {i}",
                "Desc",
                i % 2 == 0 ? CardType.Unit : CardType.Order,
                1,
                CardTargetRule.None,
                FactionTag: "vanguard",
                Rarity: CardRarity.Common));
        }

        RunAggregate memoryRun = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 999UL, map, itemPool: []);
        for (int floor = 1; floor <= 7; floor++)
        {
            Assert.Equal(RunOperationError.None, memoryRun.SelectNode(new MapNodeId(floor), bigPool, relics));
            Assert.Equal(RunOperationError.None, memoryRun.CompleteBattle(BattleOutcome.Victory, 90, bigPool, relics));
            Assert.Equal(RunOperationError.None, memoryRun.FinishRewardAndReturnToMap());
        }

        Assert.True(memoryRun.RecentlyOfferedCardIds.Count <= RunAggregate.MaxRecentOfferedCards);
        Assert.Equal(RunAggregate.MaxRecentOfferedCards, memoryRun.RecentlyOfferedCardIds.Count);
        Assert.Equal(memoryRun.RecentlyOfferedCardIds.Distinct().Count(), memoryRun.RecentlyOfferedCardIds.Count);

        RunMemento memento = memoryRun.ToMemento();
        RunAggregate restored = RunAggregate.FromMemento(memento, commander, map);
        Assert.Equal(memoryRun.RecentlyOfferedCardIds, restored.RecentlyOfferedCardIds);
    }
}
