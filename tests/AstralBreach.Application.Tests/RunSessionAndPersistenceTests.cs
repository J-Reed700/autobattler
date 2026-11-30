using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests;

public sealed class RunSessionAndPersistenceTests
{
    [Theory]
    [InlineData("vaelis")]
    [InlineData("kaelen")]
    public void StartNewRunForBothCommandersInitializesStarterDeckRelicsAndMap(string commanderIdValue)
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            var commanderId = new CommanderDefId(commanderIdValue);
            CommanderDefinition commanderDef = catalog.GetCommander(commanderId);
            UnitDefinition commanderUnit = catalog.GetUnit(commanderDef.UnitDefId);

            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);

            RunSession session = RunSession.StartNewRun(
                commanderId,
                BattleModeKind.TacticalClash,
                seed: 20260101UL,
                catalog: catalog,
                battleFactory: battleFactory,
                repository: repository);

            RunSnapshot snap = session.GetSnapshot();

            Assert.Equal(commanderId, snap.CommanderId);
            Assert.Equal(commanderDef.Name, snap.CommanderName);
            Assert.Equal(commanderDef.Title, snap.CommanderTitle);
            Assert.Equal(commanderDef.FactionTag, snap.FactionTag);
            Assert.Equal(BattleModeKind.TacticalClash, snap.Mode);
            Assert.Equal(1, snap.ActNumber);
            Assert.Equal(commanderUnit.BaseStats.MaxHp, snap.MaxHp);
            Assert.Equal(snap.MaxHp, snap.CurrentHp);
            Assert.Equal(RunPhase.MapNavigation, snap.Phase);
            Assert.Null(snap.CurrentNodeId);
            Assert.Empty(snap.VisitedNodeIds);
            Assert.Equal(commanderDef.StarterDeckCardIds.Count, snap.Deck.Count);
            Assert.Equal(
                commanderDef.StarterDeckCardIds,
                snap.Deck.Select(c => c.CardDefId).ToList());

            RelicDefinition relic = Assert.Single(snap.Relics);
            Assert.Equal(commanderDef.StartingRelicId, relic.Id);

            Assert.Equal(ActMapGenerator.DefaultTotalFloors, snap.Map.TotalFloors);
            Assert.InRange(snap.ReachableNodeIds.Count, 3, 4);
            Assert.All(
                snap.ReachableNodeIds,
                nodeId => Assert.Equal(0, snap.Map.GetNode(nodeId).Floor));

            Assert.True(repository.Load().IsLoaded);
            Assert.True(File.Exists(savePath));
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void SaveAndLoadRunRoundTripPreservesStateAndDeterministicBattleSeed()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);

            RunSession originalSession = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: 987654321UL,
                catalog: catalog,
                battleFactory: battleFactory,
                repository: repository);

            MapNodeId floor0Node = originalSession.GetSnapshot().ReachableNodeIds[0];
            RunOperationResult selectResult = originalSession.SelectMapNode(floor0Node);
            Assert.True(selectResult.Success);
            Assert.NotNull(originalSession.ActiveBattle);

            RunSnapshot originalRunSnap = originalSession.GetSnapshot();
            ulong originalBattleHash = originalSession.ActiveBattle!.ComputeStateHash();
            List<CardDefId> originalHandDefIds = originalSession.ActiveBattle
                .GetSnapshot()
                .Deck.Hand
                .Select(c => c.DefId)
                .ToList();
            List<CardInstanceId> originalHandInstanceIds = originalSession.ActiveBattle
                .GetSnapshot()
                .Deck.Hand
                .Select(c => c.InstanceId)
                .ToList();

            var reloadRepository = new JsonRunRepository(savePath);
            RunSession? loadedSession = SavedRunResumer.Resume(
                catalog,
                new BattleFactory(catalog),
                reloadRepository).Value;

            Assert.NotNull(loadedSession);
            Assert.NotNull(loadedSession!.ActiveBattle);

            RunSnapshot loadedRunSnap = loadedSession.GetSnapshot();
            AssertRunSnapshotsEquivalent(originalRunSnap, loadedRunSnap);

            ulong loadedBattleHash = loadedSession.ActiveBattle!.ComputeStateHash();
            List<CardDefId> loadedHandDefIds = loadedSession.ActiveBattle
                .GetSnapshot()
                .Deck.Hand
                .Select(c => c.DefId)
                .ToList();
            List<CardInstanceId> loadedHandInstanceIds = loadedSession.ActiveBattle
                .GetSnapshot()
                .Deck.Hand
                .Select(c => c.InstanceId)
                .ToList();

            Assert.Equal(originalBattleHash, loadedBattleHash);
            Assert.Equal(originalHandDefIds, loadedHandDefIds);
            Assert.Equal(originalHandInstanceIds, loadedHandInstanceIds);
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void UpgradedAndEnchantedCardsCarryBonusesIntoBattle()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);

            var commanderId = new CommanderDefId("vaelis");
            RunSession baseSession = RunSession.StartNewRun(
                commanderId,
                BattleModeKind.TacticalClash,
                seed: 55555UL,
                catalog: catalog,
                battleFactory: battleFactory,
                repository: repository);

            var bulwarkCardId = new CardDefId("card_aegis_bulwark");
            var bastionEnchantId = new EnchantmentDefId("ench_bastion");

            List<RunCardEntry> customDeck = Enumerable.Range(1, 6)
                .Select(i => new RunCardEntry(
                    RunCardId: i,
                    CardDefId: bulwarkCardId,
                    UpgradeLevel: 1,
                    EnchantmentId: bastionEnchantId))
                .ToList();

            RunMemento craftedMemento = baseSession.Run.ToMemento() with
            {
                NextRunCardId = customDeck.Count + 1,
                Deck = customDeck
            };
            repository.Save(new SavedRun(craftedMemento, baseSession.Run.Map));

            RunSession? loadedSession = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath)).Value;

            Assert.NotNull(loadedSession);
            Assert.Equal(6, loadedSession!.Run.Deck.Count);
            Assert.All(loadedSession.Run.Deck, card =>
            {
                Assert.Equal(bulwarkCardId, card.CardDefId);
                Assert.Equal(1, card.UpgradeLevel);
                Assert.Equal(bastionEnchantId, card.EnchantmentId);
            });

            CommanderDefinition commanderDef = catalog.GetCommander(commanderId);
            var battleConfig = new BattleSetupConfig(
                Encounter: TestHelpers.FirstFloorOfActOne(TestHelpers.SkirmishEncounterId),
                Commander: new BattleCommanderSetup(commanderDef.UnitDefId, loadedSession.Run.CurrentHp, loadedSession.Run.MaxHp, EquippedItemIds: []),
                Deck: loadedSession.Run.Deck.Select(c => new BattleDeckCard(c.CardDefId, c.UpgradeLevel, c.EnchantmentId, c.EquippedItemIds ?? [])).ToList(),
                RelicIds: loadedSession.Run.Relics,
                Mode: BattleModeKind.TacticalClash,
                PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
                Seed: 1234UL);

            BattleSession battleSession = battleFactory.CreateBattle(battleConfig);
            BattleSnapshot preDeploySnap = battleSession.GetSnapshot();

            CardSnapshot cardInHand = preDeploySnap.Deck.Hand[0];
            Assert.Equal(bulwarkCardId, cardInHand.DefId);
            Assert.Equal(1, cardInHand.Loadout.UpgradeLevel);
            Assert.Equal(bastionEnchantId, cardInHand.Loadout.EnchantmentId);
            Assert.Equal(2, cardInHand.Cost.EffectiveCost); // Base cost 3 reduced by 1 from upgrade

            HexCoord deployHex = HexCoord.FromOffset(2, 2);
            CommandResult playResult = battleSession.Execute(new PlayCardCommand(cardInHand.InstanceId, deployHex));
            Assert.True(playResult.Succeeded);
            Assert.True(playResult.AffectedUnitId.HasValue);

            UnitSnapshot deployedUnit = Assert.Single(battleSession.GetSnapshot().Battlefield.Units, u => u.Id == playResult.AffectedUnitId);

            UnitDefinition baseBulwarkDef = catalog.GetUnit(new UnitDefId("aegis_bulwark"));
            Assert.True(baseBulwarkDef.BaseStats.MaxHp >= 130);
            Assert.True(baseBulwarkDef.BaseStats.Armor >= 6);

            // Base 110 -> +15% upgrade (127) -> +25 Bastion enchantment (152) > 110 + 25.
            Assert.True(
                deployedUnit.Stats.MaxHp > baseBulwarkDef.BaseStats.MaxHp + 25,
                $"Expected MaxHp > {baseBulwarkDef.BaseStats.MaxHp + 25}, got {deployedUnit.Stats.MaxHp}.");
            Assert.True(
                deployedUnit.Stats.Armor > baseBulwarkDef.BaseStats.Armor,
                $"Expected Armor > {baseBulwarkDef.BaseStats.Armor}, got {deployedUnit.Stats.Armor}.");
            Assert.True(
                deployedUnit.Condition.Shield >= 20,
                $"Expected StartingShield >= 20, got {deployedUnit.Condition.Shield}.");
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void BattleSnapshotComputesEnemyIntentsTargetingPlayerUnits()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Seed = 4242UL });

        BattleSnapshot snapshot = session.GetSnapshot();

        Assert.NotNull(snapshot.Forecast.EnemyIntents);
        Assert.Equal(3, snapshot.Forecast.EnemyIntents!.Count);

        var playerUnitsById = snapshot.Battlefield.Units
            .Where(u => u.Faction == Faction.Player)
            .ToDictionary(u => u.Id);
        var enemyUnitIds = snapshot.Battlefield.Units
            .Where(u => u.Faction == Faction.Enemy)
            .Select(u => u.Id)
            .ToHashSet();

        foreach (EnemyIntentSnapshot intent in snapshot.Forecast.EnemyIntents)
        {
            Assert.Contains(intent.EnemyUnitId, enemyUnitIds);
            Assert.True(intent.TargetUnitId.HasValue);
            Assert.True(intent.TargetPosition.HasValue);
            Assert.True(intent.PredictedDamage > 0);

            Assert.True(
                playerUnitsById.TryGetValue(intent.TargetUnitId!.Value, out UnitSnapshot? targetUnit),
                $"Enemy intent target {intent.TargetUnitId} was not found among living player units.");
            Assert.Equal(targetUnit!.Position, intent.TargetPosition!.Value);
        }
    }

    [Fact]
    public void FullRunNodeTransitionsAcrossBattleRewardForgeMarketAndShrine()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);

            List<MapNodeId> plannedPath = [];
            ulong seed = FindSeedForFullRun(catalog, battleFactory, out plannedPath);
            RunSession session = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: seed,
                catalog: catalog,
                battleFactory: battleFactory,
                repository: repository);

            Assert.NotEmpty(plannedPath);

            bool visitedBattleReward = false;
            bool visitedForge = false;
            bool visitedMarket = false;
            bool visitedShrine = false;

            PlayPath(session, catalog, plannedPath, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);

            while (session.Run.Phase == RunPhase.ActTransition)
            {
                RunSnapshot transitionSnap = session.GetSnapshot();
                Assert.NotNull(transitionSnap.PendingActTransition);
                if (transitionSnap.PendingActTransition!.RelicChoices.Count > 0 &&
                    !transitionSnap.PendingActTransition.ClaimedRelicId.HasValue)
                {
                    Assert.True(session.ClaimActTransitionRelic(transitionSnap.PendingActTransition.RelicChoices[0]).Success);
                }

                Assert.True(session.ProceedToNextAct().Success);
                Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);

                List<MapNodeId> nextActPath = FindAnyPathToBoss(session.Run.Map);
                Assert.NotEmpty(nextActPath);
                PlayPath(session, catalog, nextActPath, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);
            }

            Assert.True(visitedBattleReward, "Expected to complete at least one battle and claim rewards.");
            Assert.True(visitedForge, "Expected to visit at least one ForgeCamp node.");
            Assert.True(visitedMarket, "Expected to visit at least one VoidMarket node.");
            Assert.True(visitedShrine, "Expected to visit at least one AnomalyShrine node.");

            RunPhase finalPhase = session.GetSnapshot().Phase;
            Assert.True(
                finalPhase is RunPhase.Victory or RunPhase.Defeat,
                $"Expected terminal run phase Victory or Defeat, got {finalPhase}.");

            Assert.Equal(SaveLoadStatus.NotFound, repository.Load().Status);
            Assert.False(File.Exists(savePath));
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    private static void AssertRunSnapshotsEquivalent(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.RunId, actual.RunId);
        Assert.Equal(expected.Seed, actual.Seed);
        Assert.Equal(expected.CommanderId, actual.CommanderId);
        Assert.Equal(expected.CommanderName, actual.CommanderName);
        Assert.Equal(expected.CommanderTitle, actual.CommanderTitle);
        Assert.Equal(expected.FactionTag, actual.FactionTag);
        Assert.Equal(expected.Mode, actual.Mode);
        Assert.Equal(expected.ActNumber, actual.ActNumber);
        Assert.Equal(expected.CurrentHp, actual.CurrentHp);
        Assert.Equal(expected.MaxHp, actual.MaxHp);
        Assert.Equal(expected.Salvage, actual.Salvage);
        Assert.Equal(expected.Phase, actual.Phase);
        Assert.Equal(expected.CurrentNodeId, actual.CurrentNodeId);
        Assert.Equal(expected.VisitedNodeIds, actual.VisitedNodeIds);
        Assert.Equal(expected.ReachableNodeIds, actual.ReachableNodeIds);
        Assert.Equal(expected.Deck.Count, actual.Deck.Count);
        for (int i = 0; i < expected.Deck.Count; i++)
        {
            RunCardSnapshot expCard = expected.Deck[i];
            RunCardSnapshot actCard = actual.Deck[i];
            Assert.Equal(expCard with { EquippedItemIds = null }, actCard with { EquippedItemIds = null });
            Assert.Equal(expCard.EquippedItemIds, actCard.EquippedItemIds);
        }
        Assert.Equal(expected.Relics, actual.Relics);
        Assert.Equal(expected.PendingReward is null, actual.PendingReward is null);
        if (expected.PendingReward is not null && actual.PendingReward is not null)
        {
            Assert.Equal(expected.PendingReward.SalvageReward, actual.PendingReward.SalvageReward);
            Assert.Equal(expected.PendingReward.CardChoices, actual.PendingReward.CardChoices);
            Assert.Equal(expected.PendingReward.RelicReward, actual.PendingReward.RelicReward);
            Assert.Equal(expected.PendingReward.CardClaimed, actual.PendingReward.CardClaimed);
            Assert.Equal(expected.PendingReward.RelicClaimed, actual.PendingReward.RelicClaimed);
            Assert.Equal(expected.PendingReward.ItemReward, actual.PendingReward.ItemReward);
            Assert.Equal(expected.PendingReward.ItemClaimed, actual.PendingReward.ItemClaimed);
        }

        Assert.Equal(expected.ActiveShop is null, actual.ActiveShop is null);
        if (expected.ActiveShop is not null && actual.ActiveShop is not null)
        {
            Assert.Equal(expected.ActiveShop.Cards, actual.ActiveShop.Cards);
            Assert.Equal(expected.ActiveShop.Relics, actual.ActiveShop.Relics);
            Assert.Equal(expected.ActiveShop.Items, actual.ActiveShop.Items);
            Assert.Equal(expected.ActiveShop.CardRemovalPrice, actual.ActiveShop.CardRemovalPrice);
            Assert.Equal(expected.ActiveShop.CardRemovalUsed, actual.ActiveShop.CardRemovalUsed);
        }
        Assert.Equal(expected.ActiveEvent, actual.ActiveEvent);
        Assert.Equal(expected.LastEventSummary, actual.LastEventSummary);
        Assert.Equal(expected.BattlesWon, actual.BattlesWon);
        Assert.Equal(expected.ElitesDefeated, actual.ElitesDefeated);
        Assert.Equal(expected.ItemStash, actual.ItemStash);
        Assert.Equal(expected.CommanderEquippedItemIds, actual.CommanderEquippedItemIds);
        Assert.Equal(expected.TotalActs, actual.TotalActs);
        Assert.Equal(expected.PendingActTransition is null, actual.PendingActTransition is null);
        if (expected.PendingActTransition is not null && actual.PendingActTransition is not null)
        {
            Assert.Equal(expected.PendingActTransition.CompletedActNumber, actual.PendingActTransition.CompletedActNumber);
            Assert.Equal(expected.PendingActTransition.NextActNumber, actual.PendingActTransition.NextActNumber);
            Assert.Equal(expected.PendingActTransition.SalvageAwarded, actual.PendingActTransition.SalvageAwarded);
            Assert.Equal(expected.PendingActTransition.HpRestored, actual.PendingActTransition.HpRestored);
            Assert.Equal(expected.PendingActTransition.MaxHpBonus, actual.PendingActTransition.MaxHpBonus);
            Assert.Equal(expected.PendingActTransition.RelicChoices, actual.PendingActTransition.RelicChoices);
            Assert.Equal(expected.PendingActTransition.ClaimedRelicId, actual.PendingActTransition.ClaimedRelicId);
        }

        Assert.Equal(expected.Map.BossNodeId, actual.Map.BossNodeId);
        Assert.Equal(expected.Map.Nodes.Count, actual.Map.Nodes.Count);
        Assert.Equal(expected.Map.ActNumber, actual.Map.ActNumber);
    }

    [Fact]
    public void StartNewRunGrantsDeterministicCommonStarterItemInStash()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var battleFactory = new BattleFactory(catalog);

        RunSession sessionA = RunSession.StartNewRun(
            new CommanderDefId("vaelis"),
            BattleModeKind.TacticalClash,
            seed: 424242UL,
            catalog: catalog,
            battleFactory: battleFactory);

        RunSession sessionB = RunSession.StartNewRun(
            new CommanderDefId("vaelis"),
            BattleModeKind.TacticalClash,
            seed: 424242UL,
            catalog: catalog,
            battleFactory: battleFactory);

        RunSnapshot snapA = sessionA.GetSnapshot();
        RunSnapshot snapB = sessionB.GetSnapshot();

        Assert.NotNull(snapA.ItemStash);
        ItemDefId starterItemId = Assert.Single(snapA.ItemStash!);
        Assert.Equal(snapA.ItemStash, snapB.ItemStash);

        ItemDefinition starterItem = catalog.GetItem(starterItemId);
        Assert.Equal(ItemRarity.Common, starterItem.Rarity);
    }

    [Fact]
    public void EquippedItemsOnCommanderAndUnitCardCarryStatsShieldAndManaIntoBattleSession()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);

            var commanderId = new CommanderDefId("vaelis");
            RunSession baseSession = RunSession.StartNewRun(
                commanderId,
                BattleModeKind.TacticalClash,
                seed: 314159UL,
                catalog: catalog,
                battleFactory: battleFactory,
                repository: repository);

            var aegisCoreId = new ItemDefId("item_aegis_core");          // +25 MaxHp, 25 StartingShield
            var manaPrismId = new ItemDefId("item_mana_prism");          // +5.0 ManaRegen, 50% StartingMana
            var thornsCarapaceId = new ItemDefId("item_thorns_carapace"); // +30 MaxHp, +4 Armor, 6 Thorns

            // Deterministic deck of Aegis Bulwark so the opening hand always contains the equipped card.
            var bulwarkCardId = new CardDefId("card_aegis_bulwark");
            List<RunCardEntry> customDeck = Enumerable.Range(1, 6)
                .Select(i => new RunCardEntry(i, bulwarkCardId))
                .ToList();

            RunMemento seededMemento = baseSession.Run.ToMemento() with
            {
                NextRunCardId = customDeck.Count + 1,
                Deck = customDeck,
                ItemStash = [aegisCoreId, manaPrismId, thornsCarapaceId],
                CommanderEquippedItemIds = []
            };
            repository.Save(new SavedRun(seededMemento, baseSession.Run.Map));

            RunSession session = SavedRunResumer.Resume(catalog, battleFactory, repository).Value!;
            Assert.NotNull(session);

            // Equip Aegis Core on Commander and Mana Prism + Thorns Carapace on every Bulwark card? No, on the first card
            // (or equip on the first card and assert on that exact card, or equip on all? Let's equip on card #1 and find it in hand,
            // or equip on card #1 and verify via RunCardId/hand). To guarantee card #1 is drawn in 6-card opening hand, 6 cards = full deck!
            Assert.True(session.EquipItemOnCommander(aegisCoreId).Success);
            Assert.True(session.EquipItemOnCard(customDeck[0].RunCardId, manaPrismId).Success);
            Assert.True(session.EquipItemOnCard(customDeck[0].RunCardId, thornsCarapaceId).Success);
            Assert.Empty(session.Run.ItemStash);

            MapNodeId floor0Node = session.GetSnapshot().ReachableNodeIds[0];
            Assert.True(session.SelectMapNode(floor0Node).Success);
            Assert.NotNull(session.ActiveBattle);

            BattleSession battle = session.ActiveBattle!;
            UnitSnapshot commander = Assert.Single(battle.GetSnapshot().Battlefield.Units, u => u.Profile.UnitClass == UnitClass.Commander);
            UnitDefinition baseCommanderDef = catalog.GetUnit(catalog.GetCommander(commanderId).UnitDefId);

            // Commander receives Aegis Core stats & starting shield (note BattleFactory passes CommanderMaxHpOverride = Run.MaxHp,
            // and BattleAggregate applies commanderItems on top).
            Assert.Contains(aegisCoreId, commander.Loadout.EquippedItemIds);
            Assert.Equal(baseCommanderDef.BaseStats.MaxHp + 25, commander.Stats.MaxHp);
            Assert.True(commander.Condition.Shield >= 25, $"Expected Commander Shield >= 25, got {commander.Condition.Shield}.");

            BattleSnapshot preDeploy = battle.GetSnapshot();
            UnitSnapshot commanderSnap = Assert.Single(preDeploy.Battlefield.Units, u => u.Id == commander.Id);
            Assert.NotNull(commanderSnap.Loadout.EquippedItemIds);
            Assert.Equal([aegisCoreId], commanderSnap.Loadout.EquippedItemIds);

            // Opening hand draws all 6 cards in the 6-card deck, so the 2-item card is guaranteed in hand!
            CardSnapshot equippedCard = Assert.Single(
                preDeploy.Deck.Hand,
                c => c.Loadout.EquippedItemIds is { Count: 2 });
            Assert.Equal([manaPrismId, thornsCarapaceId], equippedCard.Loadout.EquippedItemIds);

            CommandResult deployRes = battle.Execute(new PlayCardCommand(equippedCard.InstanceId, HexCoord.FromOffset(1, 2)));
            Assert.True(deployRes.Succeeded);
            UnitId deployedId = deployRes.AffectedUnitId!.Value;

            UnitSnapshot deployedBulwark = Assert.Single(battle.GetSnapshot().Battlefield.Units, u => u.Id == deployedId);
            UnitDefinition baseBulwarkDef = catalog.GetUnit(new UnitDefId("aegis_bulwark"));

            Assert.Equal(baseBulwarkDef.BaseStats.MaxHp + 30, deployedBulwark.Stats.MaxHp);
            Assert.Equal(baseBulwarkDef.BaseStats.Armor + 4, deployedBulwark.Stats.Armor);
            Assert.Equal(6, deployedBulwark.Stats.ThornsDamage);
            Assert.Equal(baseBulwarkDef.BaseStats.MaxMana * 0.50, deployedBulwark.Condition.Mana, precision: 6);

            UnitSnapshot deployedSnap = Assert.Single(battle.GetSnapshot().Battlefield.Units, u => u.Id == deployedId);
            Assert.Equal(6, deployedSnap.Stats.ThornsDamage);
            Assert.Equal([manaPrismId, thornsCarapaceId], deployedSnap.Loadout.EquippedItemIds);
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void VoidMarketItemPurchaseAndSaveReloadPreservesItemStashCommanderItemsAndCardItems()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);
            var fixedMapGenerator = new VoidMarketFirstMapGenerator();

            RunSession original = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: 777888UL,
                catalog: catalog,
                battleFactory: battleFactory,
                mapGenerator: fixedMapGenerator,
                repository: repository);

            // Give ample Salvage so we can purchase any shop item offer cleanly.
            RunMemento wealthyMemento = original.Run.ToMemento() with { Salvage = 500 };
            repository.Save(new SavedRun(wealthyMemento, original.Run.Map));
            original = SavedRunResumer.Resume(catalog, battleFactory, repository, fixedMapGenerator).Value!;

            ItemDefId starterItem = Assert.Single(original.Run.ItemStash);
            int unitCardId = original.GetSnapshot().Deck.First(c => c.CardType == CardType.Unit).RunCardId;

            // Equip starter item onto a Unit card, then enter VoidMarket and purchase a shop item.
            Assert.True(original.EquipItemOnCard(unitCardId, starterItem).Success);

            MapNodeId marketNode = original.GetSnapshot().ReachableNodeIds[0];
            Assert.True(original.SelectMapNode(marketNode).Success);
            Assert.Equal(RunPhase.VoidMarket, original.GetSnapshot().Phase);

            ShopState shop = original.GetSnapshot().ActiveShop!;
            Assert.NotNull(shop.Items);
            Assert.NotEmpty(shop.Items!);

            ShopItemOffer itemOffer = shop.Items![0];
            int salvageBeforeBuy = original.Run.Salvage;
            Assert.True(original.BuyShopItem(itemOffer.OfferIndex).Success);
            Assert.Equal(salvageBeforeBuy - itemOffer.Price, original.Run.Salvage);
            Assert.Contains(itemOffer.ItemDefId, original.Run.ItemStash);

            // Also equip a second bought item (if available) onto Commander, or equip the purchased item on Commander
            // and keep a second item in stash so all 3 item collections are non-empty on round-trip!
            ShopItemOffer secondOffer = shop.Items[1];
            Assert.True(original.BuyShopItem(secondOffer.OfferIndex).Success);
            Assert.True(original.EquipItemOnCommander(itemOffer.ItemDefId).Success);

            RunSnapshot expectedSnap = original.GetSnapshot();
            Assert.Single(expectedSnap.ItemStash!);
            Assert.Equal(secondOffer.ItemDefId, expectedSnap.ItemStash![0]);
            Assert.Equal([itemOffer.ItemDefId], expectedSnap.CommanderEquippedItemIds);
            Assert.Equal([starterItem], expectedSnap.Deck.First(c => c.RunCardId == unitCardId).EquippedItemIds);

            // Reload from disk via JsonRunRepository and assert full equivalence across ItemStash,
            // CommanderEquippedItemIds, RunCardEntry.EquippedItemIds, and ActiveShop.Items.
            RunSession? reloaded = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath),
                fixedMapGenerator).Value;

            Assert.NotNull(reloaded);
            RunSnapshot actualSnap = reloaded!.GetSnapshot();
            AssertRunSnapshotsEquivalent(expectedSnap, actualSnap);
            Assert.NotNull(actualSnap.ActiveShop?.Items);
            Assert.All(actualSnap.ActiveShop!.Items!, o => Assert.True(o.IsPurchased));
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void ActTransitionAndProceedToNextActPersistAcrossSaveAndReload()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);
            var bossOnlyMapGenerator = new BossOnlyActMapGenerator();

            RunSession session = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: 889977UL,
                catalog: catalog,
                battleFactory: battleFactory,
                mapGenerator: bossOnlyMapGenerator,
                repository: repository);

            // Enter Act 1 Boss and win.
            MapNodeId act1Boss = Assert.Single(session.GetSnapshot().ReachableNodeIds);
            Assert.True(session.SelectMapNode(act1Boss).Success);
            Assert.NotNull(session.ActiveBattle);
            SimulateBattleToCompletion(session.ActiveBattle!, catalog);
            Assert.Equal(BattleOutcome.Victory, session.ActiveBattle!.GetSnapshot().Flow.Outcome);

            RunOperationResult completeRes = session.CompleteActiveBattle();
            Assert.True(completeRes.Success, completeRes.Message);

            RunSnapshot transitionSnap = session.GetSnapshot();
            Assert.Equal(RunPhase.ActTransition, transitionSnap.Phase);
            Assert.Equal(1, transitionSnap.ActNumber);
            Assert.Equal(RunAggregate.TotalActs, transitionSnap.TotalActs);
            Assert.NotNull(transitionSnap.PendingActTransition);
            Assert.Equal(1, transitionSnap.PendingActTransition!.CompletedActNumber);
            Assert.Equal(2, transitionSnap.PendingActTransition.NextActNumber);
            Assert.Equal(10, transitionSnap.PendingActTransition.MaxHpBonus);
            Assert.NotEmpty(transitionSnap.PendingActTransition.RelicChoices);
            Assert.Null(transitionSnap.PendingActTransition.ClaimedRelicId);
            Assert.True(repository.Load().IsLoaded);

            // Save/reload during ActTransition before claiming relic.
            RunSession reloadedTransition = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath),
                bossOnlyMapGenerator).Value!;
            Assert.NotNull(reloadedTransition);
            AssertRunSnapshotsEquivalent(transitionSnap, reloadedTransition.GetSnapshot());

            // Claim first offered Boss/transition relic and reload again.
            RelicDefId offeredRelic = transitionSnap.PendingActTransition.RelicChoices[0];
            Assert.True(reloadedTransition.ClaimActTransitionRelic(offeredRelic).Success);
            RunSnapshot claimedSnap = reloadedTransition.GetSnapshot();
            Assert.Equal(offeredRelic, claimedSnap.PendingActTransition!.ClaimedRelicId);
            Assert.Contains(claimedSnap.Relics, r => r.Id == offeredRelic);

            // Proceed to Act 2 and verify state + save/reload in Act 2.
            RunOperationResult proceedRes = reloadedTransition.ProceedToNextAct();
            Assert.True(proceedRes.Success, proceedRes.Message);

            RunSnapshot act2Snap = reloadedTransition.GetSnapshot();
            Assert.Equal(2, act2Snap.ActNumber);
            Assert.Equal(2, act2Snap.Map.ActNumber);
            Assert.Equal(RunPhase.MapNavigation, act2Snap.Phase);
            Assert.Null(act2Snap.CurrentNodeId);
            Assert.Empty(act2Snap.VisitedNodeIds);
            Assert.Null(act2Snap.PendingActTransition);
            Assert.NotEmpty(act2Snap.ReachableNodeIds);

            RunSession reloadedAct2 = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath),
                bossOnlyMapGenerator).Value!;
            Assert.NotNull(reloadedAct2);
            AssertRunSnapshotsEquivalent(act2Snap, reloadedAct2.GetSnapshot());
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    private sealed class BossOnlyActMapGenerator : IActMapGenerator
    {
        public ActMap Generate(
            int actNumber,
            ulong seed,
            IReadOnlyList<EncounterDefinition> encounters,
            IReadOnlyList<AnomalyEventDefinition> events)
        {
            EncounterDefinition skirmish = encounters.FirstOrDefault(e => !e.IsBossEncounter) ?? encounters[0];
            var boss = new MapNode(new MapNodeId(1), 0, 0, MapNodeType.Boss, skirmish.Id, null, []);
            return new ActMap(actNumber, 1, 1, [boss], new MapNodeId(1));
        }
    }

    private sealed class VoidMarketFirstMapGenerator : IActMapGenerator
    {
        public ActMap Generate(
            int actNumber,
            ulong seed,
            IReadOnlyList<EncounterDefinition> encounters,
            IReadOnlyList<AnomalyEventDefinition> events)
        {
            var market = new MapNode(new MapNodeId(1), 0, 0, MapNodeType.VoidMarket, null, null, [new MapNodeId(2)]);
            var boss = new MapNode(new MapNodeId(2), 1, 0, MapNodeType.Boss, encounters[0].Id, null, []);
            return new ActMap(actNumber, 2, 1, [market, boss], new MapNodeId(2));
        }
    }

    private static ulong FindSeedForFullRun(
        JsonContentCatalog catalog,
        BattleFactory battleFactory,
        out List<MapNodeId> winningPath)
    {
        var generator = new ActMapGenerator();
        var encounters = catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();
        var events = catalog.AnomalyEvents.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();

        for (ulong seed = 1; seed < 200; seed++)
        {
            ActMap map = generator.Generate(1, seed, encounters, events);
            List<MapNodeId> path = FindPathVisitingNodeTypes(map);
            if (path.Count == 0)
            {
                continue;
            }

            RunSession probe = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: seed,
                catalog: catalog,
                battleFactory: battleFactory,
                mapGenerator: generator);

            bool visitedBattleReward = false;
            bool visitedForge = false;
            bool visitedMarket = false;
            bool visitedShrine = false;

            PlayPath(probe, catalog, path, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);

            while (probe.Run.Phase == RunPhase.ActTransition)
            {
                RunSnapshot transitionSnap = probe.GetSnapshot();
                if (transitionSnap.PendingActTransition?.RelicChoices.Count > 0 &&
                    !transitionSnap.PendingActTransition.ClaimedRelicId.HasValue)
                {
                    probe.ClaimActTransitionRelic(transitionSnap.PendingActTransition.RelicChoices[0]);
                }

                if (!probe.ProceedToNextAct().Success)
                {
                    break;
                }

                List<MapNodeId> nextActPath = FindAnyPathToBoss(probe.Run.Map);
                if (nextActPath.Count == 0)
                {
                    break;
                }

                PlayPath(probe, catalog, nextActPath, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);
            }

            if (visitedBattleReward && visitedForge && visitedMarket && visitedShrine &&
                probe.Run.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                winningPath = path;
                return seed;
            }
        }

        throw new InvalidOperationException("Failed to locate a deterministic seed covering all node types through terminal phase.");
    }

    private static void PlayPath(
        RunSession session,
        JsonContentCatalog catalog,
        IReadOnlyList<MapNodeId> path,
        ref bool visitedBattleReward,
        ref bool visitedForge,
        ref bool visitedMarket,
        ref bool visitedShrine)
    {
        foreach (MapNodeId nodeId in path)
        {
            if (session.Run.Phase is RunPhase.Victory or RunPhase.Defeat or RunPhase.ActTransition)
            {
                break;
            }

            Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
            RunOperationResult selectRes = session.SelectMapNode(nodeId);
            Assert.True(selectRes.Success, selectRes.Message);

            RunSnapshot snap = session.GetSnapshot();
            switch (snap.Phase)
            {
                case RunPhase.InBattle:
                    SimulateBattleToCompletion(session.ActiveBattle!, catalog);
                    RunOperationResult completeRes = session.CompleteActiveBattle();
                    Assert.True(completeRes.Success, completeRes.Message);

                    RunSnapshot afterBattle = session.GetSnapshot();
                    if (afterBattle.Phase == RunPhase.BattleReward)
                    {
                        visitedBattleReward = true;
                        Assert.NotNull(afterBattle.PendingReward);
                        if (afterBattle.PendingReward!.CardChoices.Count > 0)
                        {
                            Assert.True(session.ClaimRewardCard(afterBattle.PendingReward.CardChoices[0]).Success);
                        }

                        if (afterBattle.PendingReward.RelicReward.HasValue)
                        {
                            Assert.True(session.ClaimRewardRelic().Success);
                        }

                        Assert.True(session.FinishReward().Success);
                        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    }

                    break;

                case RunPhase.ForgeCamp:
                    visitedForge = true;
                    RunCardSnapshot? upgradable = snap.Deck.FirstOrDefault(c => c.UpgradeLevel == 0);
                    if (upgradable is not null)
                    {
                        Assert.True(session.UseForgeUpgrade(upgradable.RunCardId).Success);
                    }
                    else
                    {
                        Assert.True(session.UseForgeRest().Success);
                    }

                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.VoidMarket:
                    visitedMarket = true;
                    Assert.NotNull(snap.ActiveShop);
                    ShopCardOffer? affordable = snap.ActiveShop!.Cards
                        .FirstOrDefault(o => !o.IsPurchased && o.Price <= snap.Salvage);
                    if (affordable is not null)
                    {
                        Assert.True(session.BuyShopCard(affordable.OfferIndex).Success);
                    }

                    Assert.True(session.LeaveShop().Success);
                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.AnomalyShrine:
                    visitedShrine = true;
                    Assert.NotNull(snap.ActiveEvent);
                    int choice = PickSafeAnomalyChoiceIndex(snap.ActiveEvent!, snap.Salvage);
                    Assert.True(session.ResolveAnomalyChoice(choice).Success);
                    break;

                case RunPhase.TreasureVault:
                    Assert.NotNull(snap.ActiveVault);
                    Assert.True(session.ClaimVaultSalvageCache().Success);
                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.ArmoryRelay:
                    Assert.NotNull(snap.ActiveArmory);
                    if (snap.ActiveArmory!.GearChoices.Count > 0)
                    {
                        Assert.True(session.ClaimArmoryGear(snap.ActiveArmory.GearChoices[0]).Success);
                    }
                    else
                    {
                        Assert.True(session.LeaveArmoryRelay().Success);
                    }

                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;
            }
        }
    }

    private static List<MapNodeId> FindAnyPathToBoss(ActMap map)
    {
        var queue = new Queue<(MapNodeId NodeId, List<MapNodeId> Path)>();
        foreach (MapNode start in map.GetStartingNodes())
        {
            queue.Enqueue((start.Id, [start.Id]));
        }

        while (queue.Count > 0)
        {
            (MapNodeId nodeId, List<MapNodeId> path) = queue.Dequeue();
            MapNode node = map.GetNode(nodeId);
            if (node.NodeType == MapNodeType.Boss)
            {
                return path;
            }

            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                queue.Enqueue((nextId, [.. path, nextId]));
            }
        }

        return [];
    }

    private static List<MapNodeId> FindPathVisitingNodeTypes(ActMap map)
    {
        var queue = new Queue<(MapNodeId NodeId, List<MapNodeId> Path, bool HasShrine, bool HasMarket, bool HasForge)>();
        foreach (MapNode start in map.GetStartingNodes())
        {
            queue.Enqueue((
                start.Id,
                [start.Id],
                start.NodeType == MapNodeType.AnomalyShrine,
                start.NodeType == MapNodeType.VoidMarket,
                start.NodeType == MapNodeType.ForgeCamp));
        }

        while (queue.Count > 0)
        {
            (MapNodeId nodeId, List<MapNodeId> path, bool hasShrine, bool hasMarket, bool hasForge) = queue.Dequeue();
            MapNode node = map.GetNode(nodeId);
            if (node.NodeType == MapNodeType.Boss)
            {
                if (hasShrine && hasMarket && hasForge)
                {
                    return path;
                }

                continue;
            }

            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                MapNode nextNode = map.GetNode(nextId);
                var nextPath = new List<MapNodeId>(path) { nextId };
                queue.Enqueue((
                    nextId,
                    nextPath,
                    hasShrine || nextNode.NodeType == MapNodeType.AnomalyShrine,
                    hasMarket || nextNode.NodeType == MapNodeType.VoidMarket,
                    hasForge || nextNode.NodeType == MapNodeType.ForgeCamp));
            }
        }

        return [];
    }

    private static int PickSafeAnomalyChoiceIndex(AnomalyEventDefinition evt, int currentSalvage)
    {
        for (int i = 0; i < evt.Choices.Count; i++)
        {
            AnomalyChoiceDefinition c = evt.Choices[i];
            if (c.SalvageDelta >= -currentSalvage && c.HpDelta >= 0 && c.MaxHpDelta >= 0)
            {
                return i;
            }
        }

        for (int i = 0; i < evt.Choices.Count; i++)
        {
            if (evt.Choices[i].SalvageDelta >= -currentSalvage)
            {
                return i;
            }
        }

        return 0;
    }

    private static void SimulateBattleToCompletion(BattleSession session, JsonContentCatalog catalog)
    {
        int[] rowOrder = [2, 3, 1, 4, 0, 5];

        for (int pulse = 0; pulse < 20; pulse++)
        {
            BattleSnapshot snap = session.GetSnapshot();
            if (snap.Flow.Outcome != BattleOutcome.InProgress)
            {
                return;
            }

            if (snap.Flow.Phase == BattlePhase.Command)
            {
                PlaySimpleCommandPhase(session, catalog, rowOrder);
                session.Execute(new StartClashPulseCommand());
            }

            session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
        }
    }

    private static void PlaySimpleCommandPhase(BattleSession session, JsonContentCatalog catalog, int[] rowOrder)
    {
        var skipped = new HashSet<CardInstanceId>();
        for (int step = 0; step < 20; step++)
        {
            BattleSnapshot snap = session.GetSnapshot();
            if (snap.Flow.Outcome != BattleOutcome.InProgress || snap.Flow.Phase != BattlePhase.Command)
            {
                return;
            }

            CardSnapshot? cardToPlay = snap.Deck.Hand
                .Where(c => !skipped.Contains(c.InstanceId) && c.Cost.HasEnoughEnergy)
                .OrderBy(c => c.Profile.CardType switch
                {
                    CardType.Unit or CardType.Banner => 0,
                    CardType.Augment => 1,
                    _ => 2
                })
                .ThenBy(c => c.Cost.EffectiveCost)
                .FirstOrDefault();

            if (cardToPlay is null)
            {
                return;
            }

            HexCoord? target = FindTargetForCard(session, snap, catalog, cardToPlay, rowOrder, out bool shouldPlay);
            if (!shouldPlay)
            {
                skipped.Add(cardToPlay.InstanceId);
                continue;
            }

            CommandResult res = session.Execute(new PlayCardCommand(cardToPlay.InstanceId, target));
            if (!res.Succeeded)
            {
                skipped.Add(cardToPlay.InstanceId);
            }
        }
    }

    private static HexCoord? FindTargetForCard(
        BattleSession session,
        BattleSnapshot snap,
        JsonContentCatalog catalog,
        CardSnapshot card,
        int[] rowOrder,
        out bool shouldPlay)
    {
        shouldPlay = false;
        CardDefinition def = catalog.GetCard(card.DefId);

        if (card.Profile.CardType is CardType.Unit or CardType.Banner)
        {
            if (card.Profile.CardType == CardType.Unit && card.Payload.DeployUnitDefId.HasValue)
            {
                List<UnitSnapshot> allies = snap.Battlefield.Units.Where(u => u.Faction == Faction.Player).ToList();
                UnitSnapshot? matching = allies.FirstOrDefault(u => u.Profile.DefId == card.Payload.DeployUnitDefId.Value);
                if (matching is not null && allies.Count >= 3)
                {
                    shouldPlay = true;
                    return matching.Position;
                }
            }

            int[] cols = [1, 0, 2];
            if (card.Profile.CardType == CardType.Unit && card.Payload.DeployUnitDefId.HasValue)
            {
                UnitDefinition unitDef = catalog.GetUnit(card.Payload.DeployUnitDefId.Value);
                bool isFront = unitDef.MovementArchetype is MovementArchetype.Bulwark
                                   or MovementArchetype.Vanguard
                                   or MovementArchetype.Swarm
                               && unitDef.BaseStats.Range < 3;
                cols = isFront ? [2, 1, 0] : [1, 0, 2];
            }

            foreach (int col in cols)
            {
                foreach (int row in rowOrder)
                {
                    var hex = HexCoord.FromOffset(col, row);
                    if (session.IsValidPlayerDeployHex(hex))
                    {
                        shouldPlay = true;
                        return hex;
                    }
                }
            }

            return null;
        }

        if (card.Profile.CardType == CardType.Augment)
        {
            UnitSnapshot? ally = snap.Battlefield.Units
                .Where(u => u.Faction == Faction.Player)
                .OrderByDescending(u => u.Profile.UnitClass == UnitClass.Champion ? 1 : 0)
                .ThenByDescending(u => u.Stats.MaxHp)
                .FirstOrDefault();
            if (ally is not null)
            {
                shouldPlay = true;
                return ally.Position;
            }

            return null;
        }

        switch (def.TargetRule)
        {
            case CardTargetRule.None:
                shouldPlay = true;
                return null;
            case CardTargetRule.AnyEnemy:
                UnitSnapshot? enemy = snap.Battlefield.Units
                    .Where(u => u.Faction == Faction.Enemy)
                    .OrderBy(u => u.Condition.CurrentHp)
                    .FirstOrDefault();
                if (enemy is not null)
                {
                    shouldPlay = true;
                    return enemy.Position;
                }

                return null;
            case CardTargetRule.AnyAlly:
                UnitSnapshot? injured = snap.Battlefield.Units
                    .Where(u => u.Faction == Faction.Player)
                    .OrderByDescending(u => u.Stats.MaxHp - u.Condition.CurrentHp)
                    .FirstOrDefault();
                if (injured is not null)
                {
                    shouldPlay = true;
                    return injured.Position;
                }

                return null;
            case CardTargetRule.AnyHex:
                UnitSnapshot? commander = snap.Battlefield.Units.FirstOrDefault(u => u.Profile.UnitClass == UnitClass.Commander);
                shouldPlay = commander is not null;
                return commander?.Position ?? HexCoord.FromOffset(1, 2);
            default:
                return null;
        }
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), $"ab_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    [Fact]
    public void JsonMetaRepositorySaveAndLoadRoundTripAndHandlesMissingOrCorruptFiles()
    {
        string tempDir = CreateTempDirectory();
        try
        {
            string metaPath = Path.Combine(tempDir, "meta_profile.json");
            var repository = new JsonMetaRepository(metaPath);

            Assert.Equal(SaveLoadStatus.NotFound, repository.Load().Status);

            File.WriteAllText(metaPath, string.Empty);
            Assert.Equal(SaveLoadStatus.Corrupt, repository.Load().Status);

            File.WriteAllText(metaPath, "{ invalid json !!!");
            Assert.Equal(SaveLoadStatus.Corrupt, repository.Load().Status);

            // Save & reload round-trip
            var completedAt = new DateTimeOffset(2026, 11, 29, 6, 30, 0, TimeSpan.Zero);
            MetaProfile profile = MetaProfile.Empty
                .RecordRun(new RunHistoryEntry(
                    RunId: "run-meta-1",
                    Seed: 123456UL,
                    CommanderId: new CommanderDefId("vaelis"),
                    CommanderName: "Vaelis",
                    Mode: BattleModeKind.TacticalClash,
                    BreachDepth: 3,
                    Victory: true,
                    ActReached: 3,
                    BattlesWon: 11,
                    ElitesDefeated: 2,
                    CompletedAtUtc: completedAt))
                .RecordRun(new RunHistoryEntry(
                    RunId: "run-meta-2",
                    Seed: 789012UL,
                    CommanderId: new CommanderDefId("kaelen"),
                    CommanderName: "Kaelen",
                    Mode: BattleModeKind.RealtimeBlitz,
                    BreachDepth: 5,
                    Victory: false,
                    ActReached: 2,
                    BattlesWon: 5,
                    ElitesDefeated: 1,
                    CompletedAtUtc: completedAt.AddHours(1)));

            repository.Save(profile);

            MetaProfile reloaded = new JsonMetaRepository(metaPath).Load().Value!;
            Assert.Equal(profile.HighestBreachDepthCleared, reloaded.HighestBreachDepthCleared);
            Assert.Equal(profile.TotalRuns, reloaded.TotalRuns);
            Assert.Equal(profile.TotalVictories, reloaded.TotalVictories);
            Assert.Equal(3, reloaded.HighestDepthByCommander["vaelis"]);
            Assert.Equal(2, reloaded.RecentRuns.Count);
            Assert.Equal(profile.RecentRuns[0], reloaded.RecentRuns[0]);
            Assert.Equal(profile.RecentRuns[1], reloaded.RecentRuns[1]);
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Fact]
    public void BreachDepthFiveScalesEnemyStatsAndAcceleratesWaveTimingInBattle()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var battleFactory = new BattleFactory(catalog);
        var commanderId = new CommanderDefId("vaelis");
        CommanderDefinition commanderDef = catalog.GetCommander(commanderId);
        UnitDefinition commanderUnit = catalog.GetUnit(commanderDef.UnitDefId);

        // 1. RunSession with breachDepth: 5 propagates to snapshot and active battle.
        RunSession depth0Run = RunSession.StartNewRun(
            commanderId,
            BattleModeKind.TacticalClash,
            seed: 424242UL,
            catalog: catalog,
            battleFactory: battleFactory,
            breachDepth: 0);
        RunSession depth5Run = RunSession.StartNewRun(
            commanderId,
            BattleModeKind.TacticalClash,
            seed: 424242UL,
            catalog: catalog,
            battleFactory: battleFactory,
            breachDepth: 5);

        RunSnapshot snap0 = depth0Run.GetSnapshot();
        RunSnapshot snap5 = depth5Run.GetSnapshot();
        Assert.Equal(0, snap0.BreachDepth);
        Assert.Equal(5, snap5.BreachDepth);
        Assert.Equal(commanderUnit.BaseStats.MaxHp - 10, snap5.MaxHp);
        Assert.Equal(snap0.Salvage - 15, snap5.Salvage);

        MapNodeId firstNodeId = snap5.ReachableNodeIds[0];
        Assert.True(depth0Run.SelectMapNode(firstNodeId).Success);
        Assert.True(depth5Run.SelectMapNode(firstNodeId).Success);
        Assert.NotNull(depth0Run.ActiveBattle);
        Assert.NotNull(depth5Run.ActiveBattle);
        // Depth 5 reaches the battle: on this floor its enemies gain exactly the depth's +12% Max HP and Attack.
        Assert.Equal((0, 0), EnemyBonusPercents(depth0Run.ActiveBattle!.GetSnapshot().Encounter));
        Assert.Equal((12, 12), EnemyBonusPercents(depth5Run.ActiveBattle!.GetSnapshot().Encounter));
        Assert.Equal(snap5.MaxHp, depth5Run.ActiveBattle.GetSnapshot().Commander.MaxHp);

        // 2. Verify Elite/Boss encounter scaling (+12% * +15% HP, +12% Attack, faster attack speed, and Pulse 3+ -> Pulse 2).
        EncounterDefinition eliteOrBoss = catalog.Encounters.Values
            .First(e => (e.Tier is EncounterTier.Elite or EncounterTier.Boss || e.IsBossEncounter) &&
                        e.Spawns.Any(s => s.SpawnPulse >= 3));

        BattleSetupConfig config0 = TestHelpers.StandardSetup(
            eliteOrBoss.Id, commanderDef.UnitDefId, commanderUnit.BaseStats.MaxHp, commanderDef.StarterDeckCardIds, seed: 9999UL);
        var config5 = config0 with { Encounter = config0.Encounter with { BreachDepth = 5 } };

        BattleSession battle0 = battleFactory.CreateBattle(config0);
        BattleSession battle5 = battleFactory.CreateBattle(config5);

        BattleSnapshot opening0 = battle0.GetSnapshot();
        BattleSnapshot opening5 = battle5.GetSnapshot();
        List<UnitSnapshot> enemies0 = opening0.Battlefield.Units.Where(u => u.Faction == Faction.Enemy).ToList();
        List<UnitSnapshot> enemies5 = opening5.Battlefield.Units.Where(u => u.Faction == Faction.Enemy).ToList();
        Assert.Equal(enemies0.Select(u => u.Profile.DefId), enemies5.Select(u => u.Profile.DefId));

        // The faster attack speed is a domain rule: BreachDepthEnemyScalingTests covers it.
        foreach (UnitSnapshot scaledEnemy in enemies5)
        {
            UnitStats baseStats = catalog.GetUnit(scaledEnemy.Profile.DefId).BaseStats;
            int expectedHp = (int)Math.Round(baseStats.MaxHp * 1.12 * 1.15);
            Assert.Equal(expectedHp, scaledEnemy.Stats.MaxHp);
            Assert.Equal(expectedHp, scaledEnemy.Condition.CurrentHp);

            if (baseStats.Attack > 0)
            {
                int expectedAttack = (int)Math.Round(baseStats.Attack * 1.12);
                Assert.Equal(expectedAttack, scaledEnemy.Stats.Attack);
            }
        }

        // Pulse 3+ spawns arrive 1 pulse earlier at Depth 4+, reducing TotalWaves accordingly.
        int maxRawPulse = eliteOrBoss.Spawns.Max(s => s.SpawnPulse);
        int expectedMaxPulseAtDepth5 = eliteOrBoss.Spawns.Max(s => s.SpawnPulse >= 3 ? Math.Max(2, s.SpawnPulse - 1) : s.SpawnPulse);
        Assert.Equal(maxRawPulse, opening0.Forecast.TotalWaves);
        Assert.Equal(expectedMaxPulseAtDepth5, opening5.Forecast.TotalWaves);
        Assert.DoesNotContain(opening5.Forecast.UpcomingBreaches, s => s.SpawnPulse >= maxRawPulse && maxRawPulse >= 3);
    }

    private static (int Hp, int Damage) EnemyBonusPercents(EncounterSnapshot encounter) =>
        (encounter.EnemyHpBonusPercent, encounter.EnemyDamageBonusPercent);

    [Fact]
    public void RunSessionVoidMarketCuratedExoticRerollAndRecencyPersistenceRoundTrip()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"astral-breach-shop-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
            string savePath = Path.Combine(tempDir, "run_save.json");
            var repository = new JsonRunRepository(savePath);
            var battleFactory = new BattleFactory(catalog);
            var fixedMapGenerator = new VoidMarketFirstMapGenerator();

            RunSession session = RunSession.StartNewRun(
                new CommanderDefId("vaelis"),
                BattleModeKind.TacticalClash,
                seed: 20261129UL,
                catalog: catalog,
                battleFactory: battleFactory,
                mapGenerator: fixedMapGenerator,
                repository: repository);

            RunMemento wealthyMemento = session.Run.ToMemento() with { Salvage = 400 };
            repository.Save(new SavedRun(wealthyMemento, session.Run.Map));
            session = SavedRunResumer.Resume(catalog, battleFactory, repository, fixedMapGenerator).Value!;

            MapNodeId marketNode = session.GetSnapshot().ReachableNodeIds[0];
            Assert.True(session.SelectMapNode(marketNode).Success);

            ShopState initialShop = session.GetSnapshot().ActiveShop!;
            Assert.Equal(6, initialShop.Cards.Count);
            Assert.Equal(RunAggregate.DefaultShopRerollBasePrice, initialShop.RerollPrice);
            Assert.Equal(0, initialShop.RerollCount);
            Assert.True(initialShop.Cards[5].IsExotic);
            CardDefinition exoticDef = catalog.GetCard(initialShop.Cards[5].CardDefId);
            Assert.NotEqual("vaelis_unused", exoticDef.FactionTag);
            Assert.False(string.Equals(exoticDef.FactionTag, session.Run.Commander.FactionTag, StringComparison.OrdinalIgnoreCase));
            Assert.False(string.Equals(exoticDef.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase));

            List<CardDefId> firstOfferIds = initialShop.Cards.Select(static c => c.CardDefId).ToList();
            Assert.Equal(6, session.Run.RecentlyOfferedCardIds.Count);

            Assert.True(session.RerollShop().Success);
            ShopState rerolledShop = session.GetSnapshot().ActiveShop!;
            Assert.Equal(6, rerolledShop.Cards.Count);
            Assert.Equal(1, rerolledShop.RerollCount);
            Assert.Equal(RunAggregate.DefaultShopRerollBasePrice + RunAggregate.DefaultShopRerollIncrement, rerolledShop.RerollPrice);
            Assert.NotEqual(firstOfferIds, rerolledShop.Cards.Select(static c => c.CardDefId).ToList());

            RunSession? reloaded = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath),
                fixedMapGenerator).Value;
            Assert.NotNull(reloaded);

            ShopState reloadedShop = reloaded!.GetSnapshot().ActiveShop!;
            Assert.Equal(rerolledShop.RerollCount, reloadedShop.RerollCount);
            Assert.Equal(rerolledShop.RerollPrice, reloadedShop.RerollPrice);
            Assert.Equal(rerolledShop.Cards, reloadedShop.Cards);
            Assert.Equal(session.Run.RecentlyOfferedCardIds, reloaded.Run.RecentlyOfferedCardIds);
        }
        finally
        {
            CleanupTempDirectory(tempDir);
        }
    }

    [Theory]
    [InlineData("vaelis")]
    [InlineData("kaelen")]
    [InlineData("vexia")]
    [InlineData("solarius")]
    [InlineData("selene")]
    [InlineData("varek")]
    public void AllSixCommandersStartNewRunAndCompleteOpeningCommandPhaseAndClashPulseCleanly(string commanderIdValue)
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var commanderId = new CommanderDefId(commanderIdValue);
        CommanderDefinition commanderDef = catalog.GetCommander(commanderId);
        var battleFactory = new BattleFactory(catalog);

        RunSession session = RunSession.StartNewRun(
            commanderId,
            BattleModeKind.TacticalClash,
            seed: 20261129UL,
            catalog: catalog,
            battleFactory: battleFactory);

        RunSnapshot runSnap = session.GetSnapshot();
        Assert.Equal(commanderId, runSnap.CommanderId);
        Assert.Equal(12, runSnap.Deck.Count);
        Assert.Single(runSnap.Relics, r => r.Id == commanderDef.StartingRelicId);
        Assert.NotEmpty(runSnap.ReachableNodeIds);

        // Floor 0 node enters the opening battle.
        MapNodeId openingNode = runSnap.ReachableNodeIds[0];
        RunOperationResult enterRes = session.SelectMapNode(openingNode);
        Assert.True(enterRes.Success, enterRes.Message);
        Assert.NotNull(session.ActiveBattle);

        BattleSession battle = session.ActiveBattle!;
        BattleSnapshot openingSnap = battle.GetSnapshot();
        Assert.Equal(BattlePhase.Command, openingSnap.Flow.Phase);
        Assert.Equal(BattleOutcome.InProgress, openingSnap.Flow.Outcome);
        Assert.NotEmpty(openingSnap.Deck.Hand);

        // Play affordable cards during the opening Command Phase (respecting Energy and StarCost).
        int cardsPlayed = 0;
        for (int attempt = 0; attempt < 8; attempt++)
        {
            BattleSnapshot snap = battle.GetSnapshot();
            if (snap.Flow.Outcome != BattleOutcome.InProgress || snap.Flow.Phase != BattlePhase.Command)
            {
                break;
            }

            bool playedThisPass = false;
            foreach (CardSnapshot card in snap.Deck.Hand)
            {
                if (!card.Cost.IsAffordable)
                {
                    continue;
                }

                HexCoord? target = card.Profile.CardType switch
                {
                    CardType.Unit or CardType.Banner => battle.Board.Hexes
                        .FirstOrDefault(battle.IsValidPlayerDeployHex),
                    CardType.Augment => snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Player)?.Position,
                    CardType.Order => card.Profile.TargetRule switch
                    {
                        CardTargetRule.None => null,
                        CardTargetRule.AnyEnemy => snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Enemy)?.Position,
                        CardTargetRule.AnyAlly => snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander)?.Position
                                                  ?? snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Player)?.Position,
                        CardTargetRule.AnyUnit => snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Enemy)?.Position,
                        CardTargetRule.AnyHex => snap.Battlefield.Units.FirstOrDefault(u => u.Faction == Faction.Enemy)?.Position ?? HexCoord.FromOffset(2, 2),
                        CardTargetRule.OpenHexForCommander => battle.Board.Hexes.FirstOrDefault(h => snap.Battlefield.UnitAt(h) is null),
                        _ => null
                    },
                    _ => null
                };

                if (card.Profile.CardType is CardType.Unit or CardType.Banner && (!target.HasValue || !battle.IsValidPlayerDeployHex(target.Value)))
                {
                    continue;
                }

                CommandResult playRes = battle.Execute(new PlayCardCommand(card.InstanceId, target));
                if (playRes.Succeeded)
                {
                    cardsPlayed++;
                    playedThisPass = true;
                    break;
                }
            }

            if (!playedThisPass)
            {
                break;
            }
        }

        Assert.True(cardsPlayed >= 1, $"Expected commander '{commanderIdValue}' to play at least 1 card in opening Command Phase.");

        // Start and complete a full opening Clash Pulse cleanly.
        if (battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress)
        {
            CommandResult pulseRes = battle.Execute(new StartClashPulseCommand());
            Assert.True(pulseRes.Succeeded, pulseRes.Error.ToString());
            Assert.Equal(BattlePhase.ClashPulse, battle.GetSnapshot().Flow.Phase);

            CommandResult tickRes = battle.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
            Assert.True(tickRes.Succeeded, tickRes.Error.ToString());
        }

        BattleSnapshot afterPulse = battle.GetSnapshot();
        Assert.True(
            afterPulse.Flow.Outcome != BattleOutcome.InProgress ||
            (afterPulse.Flow.Phase == BattlePhase.Command && afterPulse.Flow.PulseNumber >= 1),
            $"Expected clean completion of Pulse 1 for '{commanderIdValue}', got Outcome={afterPulse.Flow.Outcome}, Phase={afterPulse.Flow.Phase}, Pulse={afterPulse.Flow.PulseNumber}.");
    }

    private static void CleanupTempDirectory(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }
}
