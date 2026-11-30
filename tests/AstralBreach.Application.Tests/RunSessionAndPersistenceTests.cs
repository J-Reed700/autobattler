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
                new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 20260101UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository);

            RunSnapshot snap = session.GetSnapshot();

            Assert.Equal(commanderId, snap.Commander.Definition.Id);
            Assert.Equal(commanderDef.Name, snap.Commander.Definition.Name);
            Assert.Equal(commanderDef.Title, snap.Commander.Definition.Title);
            Assert.Equal(commanderDef.FactionTag, snap.Commander.Definition.FactionTag);
            Assert.Equal(BattleModeKind.TacticalClash, snap.Settings.Mode);
            Assert.Equal(1, snap.Progress.ActNumber);
            Assert.Equal(commanderUnit.BaseStats.MaxHp, snap.Commander.MaxHp);
            Assert.Equal(snap.Commander.MaxHp, snap.Commander.CurrentHp);
            Assert.Equal(RunPhase.MapNavigation, snap.Phase);
            Assert.Null(snap.Map.Route.CurrentNodeId);
            Assert.Empty(snap.Map.Route.VisitedNodeIds);
            Assert.Equal(commanderDef.StarterDeckCardIds.Count, snap.Inventory.Deck.Count);
            Assert.Equal(
                commanderDef.StarterDeckCardIds,
                snap.Inventory.Deck.Select(c => c.Definition.Id).ToList());

            RelicDefinition relic = Assert.Single(snap.Inventory.Relics);
            Assert.Equal(commanderDef.StartingRelicId, relic.Id);

            Assert.Equal(ActMapGenerator.DefaultTotalFloors, snap.Map.TotalFloors);
            Assert.InRange(snap.Map.Route.ReachableNodeIds.Count, 3, 4);
            Assert.All(
                snap.Map.Route.ReachableNodeIds,
                nodeId => Assert.Equal(0, snap.Map.GetNode(nodeId).Placement.Floor));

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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 987654321UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository);

            MapNodeId floor0Node = originalSession.GetSnapshot().Map.Route.ReachableNodeIds[0];
            RunOperationResult selectResult = originalSession.SelectMapNode(floor0Node);
            Assert.Equal(RunOperationError.None, selectResult.Error);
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
                new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 55555UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository);

            var bulwarkCardId = new CardDefId("card_aegis_bulwark");
            var bastionEnchantId = new EnchantmentDefId("ench_bastion");

            List<RunCardEntry> customDeck = Enumerable.Range(1, 6)
                .Select(i => new RunCardEntry(
                    RunCardId: i,
                    CardDefId: bulwarkCardId,
                    UpgradeLevel: 1,
                    EnchantmentId: bastionEnchantId))
                .ToList();

            TestHelpers.SaveEditedRun(repository, m => m with { NextRunCardId = customDeck.Count + 1, Deck = customDeck });

            RunSession? loadedSession = SavedRunResumer.Resume(
                catalog,
                battleFactory,
                new JsonRunRepository(savePath)).Value;

            Assert.NotNull(loadedSession);
            RunSnapshot loaded = loadedSession!.GetSnapshot();
            Assert.Equal(
                customDeck.Select(c => (c.RunCardId, c.CardDefId, c.UpgradeLevel, c.EnchantmentId)),
                loaded.Inventory.Deck.Select(c => (c.RunCardId, c.Definition.Id, c.UpgradeLevel, c.Enchantment?.Id)));
            Assert.All(loaded.Inventory.Deck, card => Assert.Empty(card.EquippedItemIds));

            CommanderDefinition commanderDef = catalog.GetCommander(commanderId);
            var battleConfig = new BattleSetupConfig(
                Encounter: TestHelpers.FirstFloorOfActOne(TestHelpers.SkirmishEncounterId),
                Commander: new BattleCommanderSetup(commanderDef.UnitDefId, loaded.Commander.CurrentHp, loaded.Commander.MaxHp, EquippedItemIds: []),
                Deck: [.. loaded.Inventory.Deck.Select(c => new BattleDeckCard(c.Definition.Id, c.UpgradeLevel, c.Enchantment?.Id, c.EquippedItemIds))],
                RelicIds: [.. loaded.Inventory.Relics.Select(r => r.Id)],
                Mode: BattleModeKind.TacticalClash,
                PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
                Seed: 1234UL);

            BattleSession battleSession = battleFactory.CreateBattle(battleConfig);
            BattleSnapshot preDeploySnap = battleSession.GetSnapshot();

            CardSnapshot cardInHand = preDeploySnap.Deck.Hand[0];
            Assert.Equal(bulwarkCardId, cardInHand.DefId);
            Assert.Equal(1, cardInHand.Loadout.UpgradeLevel);
            Assert.Equal(bastionEnchantId, cardInHand.Loadout.EnchantmentId);
            Assert.Equal(2, cardInHand.Cost.Energy.EffectiveCost); // Base cost 3 reduced by 1 from upgrade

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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: seed, BreachDepth: 0),
                catalog,
                battleFactory,
                repository);

            Assert.NotEmpty(plannedPath);

            bool visitedBattleReward = false;
            bool visitedForge = false;
            bool visitedMarket = false;
            bool visitedShrine = false;

            PlayPath(session, catalog, plannedPath, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);

            while (session.GetSnapshot().Phase == RunPhase.ActTransition)
            {
                RunSnapshot transitionSnap = session.GetSnapshot();
                Assert.NotNull(transitionSnap.PhaseState.PendingActTransition);
                if (transitionSnap.PhaseState.PendingActTransition!.RelicChoices.Count > 0 &&
                    !transitionSnap.PhaseState.PendingActTransition.ClaimedRelicId.HasValue)
                {
                    Assert.Equal(RunOperationError.None, session.ClaimActTransitionRelic(transitionSnap.PhaseState.PendingActTransition.RelicChoices[0]).Error);
                }

                Assert.Equal(RunOperationError.None, session.ProceedToNextAct().Error);
                Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);

                List<MapNodeId> nextActPath = FindAnyPathToBoss(session.GetSnapshot().Map);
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
        Assert.Equal(expected.Settings.RunId, actual.Settings.RunId);
        Assert.Equal(expected.Settings.Seed, actual.Settings.Seed);
        Assert.Equal(expected.Commander.Definition.Id, actual.Commander.Definition.Id);
        Assert.Equal(expected.Commander.Definition.Name, actual.Commander.Definition.Name);
        Assert.Equal(expected.Commander.Definition.Title, actual.Commander.Definition.Title);
        Assert.Equal(expected.Commander.Definition.FactionTag, actual.Commander.Definition.FactionTag);
        Assert.Equal(expected.Settings.Mode, actual.Settings.Mode);
        Assert.Equal(expected.Progress.ActNumber, actual.Progress.ActNumber);
        Assert.Equal(expected.Commander.CurrentHp, actual.Commander.CurrentHp);
        Assert.Equal(expected.Commander.MaxHp, actual.Commander.MaxHp);
        Assert.Equal(expected.Inventory.Salvage, actual.Inventory.Salvage);
        Assert.Equal(expected.Phase, actual.Phase);
        Assert.Equal(expected.Map.Route.CurrentNodeId, actual.Map.Route.CurrentNodeId);
        Assert.Equal(expected.Map.Route.VisitedNodeIds, actual.Map.Route.VisitedNodeIds);
        Assert.Equal(expected.Map.Route.ReachableNodeIds, actual.Map.Route.ReachableNodeIds);
        Assert.Equal(expected.Inventory.Deck.Count, actual.Inventory.Deck.Count);
        for (int i = 0; i < expected.Inventory.Deck.Count; i++)
        {
            RunCardSnapshot expCard = expected.Inventory.Deck[i];
            RunCardSnapshot actCard = actual.Inventory.Deck[i];
            Assert.Equal(expCard, actCard with { EquippedItemIds = expCard.EquippedItemIds });
            Assert.Equal(expCard.EquippedItemIds, actCard.EquippedItemIds);
        }
        Assert.Equal(expected.Inventory.Relics, actual.Inventory.Relics);
        Assert.Equal(expected.PhaseState.PendingReward is null, actual.PhaseState.PendingReward is null);
        if (expected.PhaseState.PendingReward is not null && actual.PhaseState.PendingReward is not null)
        {
            Assert.Equal(expected.PhaseState.PendingReward.SalvageReward, actual.PhaseState.PendingReward.SalvageReward);
            Assert.Equal(expected.PhaseState.PendingReward.CardChoices, actual.PhaseState.PendingReward.CardChoices);
            Assert.Equal(expected.PhaseState.PendingReward.Relic, actual.PhaseState.PendingReward.Relic);
            Assert.Equal(expected.PhaseState.PendingReward.CardClaimed, actual.PhaseState.PendingReward.CardClaimed);
            Assert.Equal(expected.PhaseState.PendingReward.Item, actual.PhaseState.PendingReward.Item);
        }

        Assert.Equal(expected.PhaseState.ActiveShop is null, actual.PhaseState.ActiveShop is null);
        if (expected.PhaseState.ActiveShop is not null && actual.PhaseState.ActiveShop is not null)
        {
            Assert.Equal(expected.PhaseState.ActiveShop.Cards, actual.PhaseState.ActiveShop.Cards);
            Assert.Equal(expected.PhaseState.ActiveShop.Relics, actual.PhaseState.ActiveShop.Relics);
            Assert.Equal(expected.PhaseState.ActiveShop.Items, actual.PhaseState.ActiveShop.Items);
            Assert.Equal(expected.PhaseState.ActiveShop.CardRemovalPrice, actual.PhaseState.ActiveShop.CardRemovalPrice);
            Assert.Equal(expected.PhaseState.ActiveShop.CardRemovalUsed, actual.PhaseState.ActiveShop.CardRemovalUsed);
        }
        Assert.Equal(expected.PhaseState.ActiveEvent, actual.PhaseState.ActiveEvent);
        Assert.Equal(expected.Progress.LastEventSummary, actual.Progress.LastEventSummary);
        Assert.Equal(expected.Progress.BattlesWon, actual.Progress.BattlesWon);
        Assert.Equal(expected.Progress.ElitesDefeated, actual.Progress.ElitesDefeated);
        Assert.Equal(expected.Inventory.ItemStash, actual.Inventory.ItemStash);
        Assert.Equal(expected.Commander.EquippedItemIds, actual.Commander.EquippedItemIds);
        Assert.Equal(expected.Progress.TotalActs, actual.Progress.TotalActs);
        Assert.Equal(expected.PhaseState.PendingActTransition is null, actual.PhaseState.PendingActTransition is null);
        if (expected.PhaseState.PendingActTransition is not null && actual.PhaseState.PendingActTransition is not null)
        {
            Assert.Equal(expected.PhaseState.PendingActTransition.CompletedActNumber, actual.PhaseState.PendingActTransition.CompletedActNumber);
            Assert.Equal(expected.PhaseState.PendingActTransition.NextActNumber, actual.PhaseState.PendingActTransition.NextActNumber);
            Assert.Equal(expected.PhaseState.PendingActTransition.Awards.SalvageAwarded, actual.PhaseState.PendingActTransition.Awards.SalvageAwarded);
            Assert.Equal(expected.PhaseState.PendingActTransition.Awards.HpRestored, actual.PhaseState.PendingActTransition.Awards.HpRestored);
            Assert.Equal(expected.PhaseState.PendingActTransition.Awards.MaxHpBonus, actual.PhaseState.PendingActTransition.Awards.MaxHpBonus);
            Assert.Equal(expected.PhaseState.PendingActTransition.RelicChoices, actual.PhaseState.PendingActTransition.RelicChoices);
            Assert.Equal(expected.PhaseState.PendingActTransition.ClaimedRelicId, actual.PhaseState.PendingActTransition.ClaimedRelicId);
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
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 424242UL, BreachDepth: 0),
            catalog,
            battleFactory,
            new InMemoryRunRepository());

        RunSession sessionB = RunSession.StartNewRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 424242UL, BreachDepth: 0),
            catalog,
            battleFactory,
            new InMemoryRunRepository());

        RunSnapshot snapA = sessionA.GetSnapshot();
        RunSnapshot snapB = sessionB.GetSnapshot();

        ItemDefId starterItemId = Assert.Single(snapA.Inventory.ItemStash);
        Assert.Equal(snapA.Inventory.ItemStash, snapB.Inventory.ItemStash);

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
                new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 314159UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository);

            var aegisCoreId = new ItemDefId("item_aegis_core");          // +25 MaxHp, 25 StartingShield
            var manaPrismId = new ItemDefId("item_mana_prism");          // +5.0 ManaRegen, 50% StartingMana
            var thornsCarapaceId = new ItemDefId("item_thorns_carapace"); // +30 MaxHp, +4 Armor, 6 Thorns

            // Deterministic deck of Aegis Bulwark so the opening hand always contains the equipped card.
            var bulwarkCardId = new CardDefId("card_aegis_bulwark");
            List<RunCardEntry> customDeck = Enumerable.Range(1, 6)
                .Select(i => new RunCardEntry(i, bulwarkCardId))
                .ToList();

            TestHelpers.SaveEditedRun(repository, m => m with
            {
                NextRunCardId = customDeck.Count + 1,
                Deck = customDeck,
                ItemStash = [aegisCoreId, manaPrismId, thornsCarapaceId],
                CommanderEquippedItemIds = []
            });

            RunSession session = SavedRunResumer.Resume(catalog, battleFactory, repository).Value!;
            Assert.NotNull(session);

            // Equip Aegis Core on Commander and Mana Prism + Thorns Carapace on every Bulwark card? No, on the first card
            // (or equip on the first card and assert on that exact card, or equip on all? Let's equip on card #1 and find it in hand,
            // or equip on card #1 and verify via RunCardId/hand). To guarantee card #1 is drawn in 6-card opening hand, 6 cards = full deck!
            Assert.Equal(RunOperationError.None, session.EquipItemOnCommander(aegisCoreId).Error);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCard(customDeck[0].RunCardId, manaPrismId).Error);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCard(customDeck[0].RunCardId, thornsCarapaceId).Error);
            Assert.Empty(session.GetSnapshot().Inventory.ItemStash);

            MapNodeId floor0Node = session.GetSnapshot().Map.Route.ReachableNodeIds[0];
            Assert.Equal(RunOperationError.None, session.SelectMapNode(floor0Node).Error);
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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 777888UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository,
                fixedMapGenerator);

            // Give ample Salvage so we can purchase any shop item offer cleanly.
            TestHelpers.SaveEditedRun(repository, m => m with { Salvage = 500 });
            original = SavedRunResumer.Resume(catalog, battleFactory, repository, fixedMapGenerator).Value!;

            ItemDefId starterItem = Assert.Single(original.GetSnapshot().Inventory.ItemStash);
            int unitCardId = original.GetSnapshot().Inventory.Deck.First(c => c.Definition.CardType == CardType.Unit).RunCardId;

            // Equip starter item onto a Unit card, then enter VoidMarket and purchase a shop item.
            Assert.Equal(RunOperationError.None, original.EquipItemOnCard(unitCardId, starterItem).Error);

            MapNodeId marketNode = original.GetSnapshot().Map.Route.ReachableNodeIds[0];
            Assert.Equal(RunOperationError.None, original.SelectMapNode(marketNode).Error);
            Assert.Equal(RunPhase.VoidMarket, original.GetSnapshot().Phase);

            ShopSnapshot shop = original.GetSnapshot().PhaseState.ActiveShop!;
            Assert.NotEmpty(shop.Items);

            ShopItemOfferSnapshot itemOffer = shop.Items[0];
            int salvageBeforeBuy = original.GetSnapshot().Inventory.Salvage;
            Assert.Equal(RunOperationError.None, original.BuyShopItem(itemOffer.OfferIndex).Error);
            Assert.Equal(salvageBeforeBuy - itemOffer.Price, original.GetSnapshot().Inventory.Salvage);
            Assert.Contains(itemOffer.ItemDefId, original.GetSnapshot().Inventory.ItemStash);

            // Also equip a second bought item (if available) onto Commander, or equip the purchased item on Commander
            // and keep a second item in stash so all 3 item collections are non-empty on round-trip!
            ShopItemOfferSnapshot secondOffer = shop.Items[1];
            Assert.Equal(RunOperationError.None, original.BuyShopItem(secondOffer.OfferIndex).Error);
            Assert.Equal(RunOperationError.None, original.EquipItemOnCommander(itemOffer.ItemDefId).Error);

            RunSnapshot expectedSnap = original.GetSnapshot();
            Assert.Single(expectedSnap.Inventory.ItemStash);
            Assert.Equal(secondOffer.ItemDefId, expectedSnap.Inventory.ItemStash[0]);
            Assert.Equal([itemOffer.ItemDefId], expectedSnap.Commander.EquippedItemIds);
            Assert.Equal([starterItem], expectedSnap.Inventory.Deck.First(c => c.RunCardId == unitCardId).EquippedItemIds);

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
            Assert.NotNull(actualSnap.PhaseState.ActiveShop);
            Assert.All(actualSnap.PhaseState.ActiveShop.Items, o => Assert.True(o.IsPurchased));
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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 889977UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository,
                bossOnlyMapGenerator);

            // Enter Act 1 Boss and win.
            MapNodeId act1Boss = Assert.Single(session.GetSnapshot().Map.Route.ReachableNodeIds);
            Assert.Equal(RunOperationError.None, session.SelectMapNode(act1Boss).Error);
            Assert.NotNull(session.ActiveBattle);
            SimulateBattleToCompletion(session.ActiveBattle!, catalog);
            Assert.Equal(BattleOutcome.Victory, session.ActiveBattle!.GetSnapshot().Flow.Outcome);

            RunOperationResult completeRes = session.CompleteActiveBattle(TestHelpers.NoOwnedCosmetics);
            Assert.Equal(RunOperationError.None, completeRes.Error);

            RunSnapshot transitionSnap = session.GetSnapshot();
            Assert.Equal(RunPhase.ActTransition, transitionSnap.Phase);
            Assert.Equal(1, transitionSnap.Progress.ActNumber);
            Assert.Equal(RunAggregate.TotalActs, transitionSnap.Progress.TotalActs);
            Assert.NotNull(transitionSnap.PhaseState.PendingActTransition);
            Assert.Equal(1, transitionSnap.PhaseState.PendingActTransition!.CompletedActNumber);
            Assert.Equal(2, transitionSnap.PhaseState.PendingActTransition.NextActNumber);
            Assert.Equal(10, transitionSnap.PhaseState.PendingActTransition.Awards.MaxHpBonus);
            Assert.NotEmpty(transitionSnap.PhaseState.PendingActTransition.RelicChoices);
            Assert.Null(transitionSnap.PhaseState.PendingActTransition.ClaimedRelicId);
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
            RelicDefId offeredRelic = transitionSnap.PhaseState.PendingActTransition.RelicChoices[0];
            Assert.Equal(RunOperationError.None, reloadedTransition.ClaimActTransitionRelic(offeredRelic).Error);
            RunSnapshot claimedSnap = reloadedTransition.GetSnapshot();
            Assert.Equal(offeredRelic, claimedSnap.PhaseState.PendingActTransition!.ClaimedRelicId);
            Assert.Contains(claimedSnap.Inventory.Relics, r => r.Id == offeredRelic);

            // Proceed to Act 2 and verify state + save/reload in Act 2.
            RunOperationResult proceedRes = reloadedTransition.ProceedToNextAct();
            Assert.Equal(RunOperationError.None, proceedRes.Error);

            RunSnapshot act2Snap = reloadedTransition.GetSnapshot();
            Assert.Equal(2, act2Snap.Progress.ActNumber);
            Assert.Equal(2, act2Snap.Map.ActNumber);
            Assert.Equal(RunPhase.MapNavigation, act2Snap.Phase);
            Assert.Null(act2Snap.Map.Route.CurrentNodeId);
            Assert.Empty(act2Snap.Map.Route.VisitedNodeIds);
            Assert.Null(act2Snap.PhaseState.PendingActTransition);
            Assert.NotEmpty(act2Snap.Map.Route.ReachableNodeIds);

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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: seed, BreachDepth: 0),
                catalog,
                battleFactory,
                new InMemoryRunRepository(),
                generator);

            bool visitedBattleReward = false;
            bool visitedForge = false;
            bool visitedMarket = false;
            bool visitedShrine = false;

            PlayPath(probe, catalog, path, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);

            while (probe.GetSnapshot().Phase == RunPhase.ActTransition)
            {
                RunSnapshot transitionSnap = probe.GetSnapshot();
                if (transitionSnap.PhaseState.PendingActTransition?.RelicChoices.Count > 0 &&
                    !transitionSnap.PhaseState.PendingActTransition.ClaimedRelicId.HasValue)
                {
                    probe.ClaimActTransitionRelic(transitionSnap.PhaseState.PendingActTransition.RelicChoices[0]);
                }

                if (!probe.ProceedToNextAct().Succeeded)
                {
                    break;
                }

                List<MapNodeId> nextActPath = FindAnyPathToBoss(probe.GetSnapshot().Map);
                if (nextActPath.Count == 0)
                {
                    break;
                }

                PlayPath(probe, catalog, nextActPath, ref visitedBattleReward, ref visitedForge, ref visitedMarket, ref visitedShrine);
            }

            if (visitedBattleReward && visitedForge && visitedMarket && visitedShrine &&
                probe.GetSnapshot().Phase is RunPhase.Victory or RunPhase.Defeat)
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
            if (session.GetSnapshot().Phase is RunPhase.Victory or RunPhase.Defeat or RunPhase.ActTransition)
            {
                break;
            }

            Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
            RunOperationResult selectRes = session.SelectMapNode(nodeId);
            Assert.Equal(RunOperationError.None, selectRes.Error);

            RunSnapshot snap = session.GetSnapshot();
            switch (snap.Phase)
            {
                case RunPhase.InBattle:
                    SimulateBattleToCompletion(session.ActiveBattle!, catalog);
                    RunOperationResult completeRes = session.CompleteActiveBattle(TestHelpers.NoOwnedCosmetics);
                    Assert.Equal(RunOperationError.None, completeRes.Error);

                    RunSnapshot afterBattle = session.GetSnapshot();
                    if (afterBattle.Phase == RunPhase.BattleReward)
                    {
                        visitedBattleReward = true;
                        Assert.NotNull(afterBattle.PhaseState.PendingReward);
                        if (afterBattle.PhaseState.PendingReward!.CardChoices.Count > 0)
                        {
                            Assert.Equal(RunOperationError.None, session.ClaimRewardCard(afterBattle.PhaseState.PendingReward.CardChoices[0].CardDefId).Error);
                        }

                        if (afterBattle.PhaseState.PendingReward.Relic is not null)
                        {
                            Assert.Equal(RunOperationError.None, session.ClaimRewardRelic().Error);
                        }

                        Assert.Equal(RunOperationError.None, session.FinishReward().Error);
                        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    }

                    break;

                case RunPhase.ForgeCamp:
                    visitedForge = true;
                    RunCardSnapshot? upgradable = snap.Inventory.Deck.FirstOrDefault(c => c.UpgradeLevel == 0);
                    if (upgradable is not null)
                    {
                        Assert.Equal(RunOperationError.None, session.UseForgeUpgrade(upgradable.RunCardId).Error);
                    }
                    else
                    {
                        Assert.Equal(RunOperationError.None, session.UseForgeRest().Error);
                    }

                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.VoidMarket:
                    visitedMarket = true;
                    Assert.NotNull(snap.PhaseState.ActiveShop);
                    ShopCardOfferSnapshot? affordable = snap.PhaseState.ActiveShop!.Cards
                        .FirstOrDefault(o => !o.IsPurchased && o.Price <= snap.Inventory.Salvage);
                    if (affordable is not null)
                    {
                        Assert.Equal(RunOperationError.None, session.BuyShopCard(affordable.OfferIndex).Error);
                    }

                    Assert.Equal(RunOperationError.None, session.LeaveShop().Error);
                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.AnomalyShrine:
                    visitedShrine = true;
                    Assert.NotNull(snap.PhaseState.ActiveEvent);
                    int choice = PickSafeAnomalyChoiceIndex(snap.PhaseState.ActiveEvent!, snap.Inventory.Salvage);
                    Assert.Equal(RunOperationError.None, session.ResolveAnomalyChoice(choice).Error);
                    break;

                case RunPhase.TreasureVault:
                    Assert.NotNull(snap.PhaseState.ActiveVault);
                    Assert.Equal(RunOperationError.None, session.ClaimVaultSalvageCache().Error);
                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;

                case RunPhase.ArmoryRelay:
                    Assert.NotNull(snap.PhaseState.ActiveArmory);
                    if (snap.PhaseState.ActiveArmory!.GearChoices.Count > 0)
                    {
                        Assert.Equal(RunOperationError.None, session.ClaimArmoryGear(snap.PhaseState.ActiveArmory.GearChoices[0]).Error);
                    }
                    else
                    {
                        Assert.Equal(RunOperationError.None, session.LeaveArmoryRelay().Error);
                    }

                    Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
                    break;
            }
        }
    }

    private static List<MapNodeId> FindAnyPathToBoss(ActMapSnapshot map)
    {
        var queue = new Queue<(MapNodeId NodeId, List<MapNodeId> Path)>();
        foreach (MapNodeSnapshot start in map.Nodes.Where(static n => n.Placement.Floor == 0))
        {
            queue.Enqueue((start.Id, [start.Id]));
        }

        while (queue.Count > 0)
        {
            (MapNodeId nodeId, List<MapNodeId> path) = queue.Dequeue();
            MapNodeSnapshot node = map.GetNode(nodeId);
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
                .ThenBy(c => c.Cost.Energy.EffectiveCost)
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
            new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 424242UL, BreachDepth: 0),
            catalog,
            battleFactory,
            new InMemoryRunRepository());
        RunSession depth5Run = RunSession.StartNewRun(
            new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 424242UL, BreachDepth: 5),
            catalog,
            battleFactory,
            new InMemoryRunRepository());

        RunSnapshot snap0 = depth0Run.GetSnapshot();
        RunSnapshot snap5 = depth5Run.GetSnapshot();
        Assert.Equal(0, snap0.Settings.BreachDepth);
        Assert.Equal(5, snap5.Settings.BreachDepth);
        Assert.Equal(commanderUnit.BaseStats.MaxHp - 10, snap5.Commander.MaxHp);
        Assert.Equal(snap0.Inventory.Salvage - 15, snap5.Inventory.Salvage);

        MapNodeId firstNodeId = snap5.Map.Route.ReachableNodeIds[0];
        Assert.Equal(RunOperationError.None, depth0Run.SelectMapNode(firstNodeId).Error);
        Assert.Equal(RunOperationError.None, depth5Run.SelectMapNode(firstNodeId).Error);
        Assert.NotNull(depth0Run.ActiveBattle);
        Assert.NotNull(depth5Run.ActiveBattle);
        // Depth 5 reaches the battle: on this floor its enemies gain exactly the depth's +12% Max HP and Attack.
        Assert.Equal((0, 0), EnemyBonusPercents(depth0Run.ActiveBattle!.GetSnapshot().Encounter));
        Assert.Equal((12, 12), EnemyBonusPercents(depth5Run.ActiveBattle!.GetSnapshot().Encounter));
        Assert.Equal(snap5.Commander.MaxHp, depth5Run.ActiveBattle.GetSnapshot().Commander.MaxHp);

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
                new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 20261129UL, BreachDepth: 0),
                catalog,
                battleFactory,
                repository,
                fixedMapGenerator);

            TestHelpers.SaveEditedRun(repository, m => m with { Salvage = 400 });
            session = SavedRunResumer.Resume(catalog, battleFactory, repository, fixedMapGenerator).Value!;

            MapNodeId marketNode = session.GetSnapshot().Map.Route.ReachableNodeIds[0];
            Assert.Equal(RunOperationError.None, session.SelectMapNode(marketNode).Error);

            ShopSnapshot initialShop = session.GetSnapshot().PhaseState.ActiveShop!;
            Assert.Equal(6, initialShop.Cards.Count);
            Assert.Equal(RunAggregate.DefaultShopRerollBasePrice, initialShop.RerollPrice);
            Assert.Equal(0, initialShop.RerollCount);
            Assert.True(initialShop.Cards[5].IsExotic);
            CardDefinition exoticDef = catalog.GetCard(initialShop.Cards[5].CardDefId);
            Assert.NotEqual("vaelis_unused", exoticDef.FactionTag);
            Assert.False(string.Equals(exoticDef.FactionTag, session.GetSnapshot().Commander.Definition.FactionTag, StringComparison.OrdinalIgnoreCase));
            Assert.False(string.Equals(exoticDef.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase));

            List<CardDefId> firstOfferIds = initialShop.Cards.Select(static c => c.CardDefId).ToList();
            Assert.Equal(6, TestHelpers.LoadSavedRun(repository).Memento.RecentlyOfferedCardIds?.Count);

            Assert.Equal(RunOperationError.None, session.RerollShop().Error);
            ShopSnapshot rerolledShop = session.GetSnapshot().PhaseState.ActiveShop!;
            Assert.Equal(6, rerolledShop.Cards.Count);
            Assert.Equal(1, rerolledShop.RerollCount);
            Assert.Equal(RunAggregate.DefaultShopRerollBasePrice + RunAggregate.DefaultShopRerollIncrement, rerolledShop.RerollPrice);
            Assert.NotEqual(firstOfferIds, rerolledShop.Cards.Select(static c => c.CardDefId).ToList());
            IReadOnlyList<CardDefId>? recentOffersBeforeReload = TestHelpers.LoadSavedRun(repository).Memento.RecentlyOfferedCardIds;

            RunSession? reloaded = SavedRunResumer.Resume(catalog, battleFactory, new JsonRunRepository(savePath), fixedMapGenerator).Value;
            Assert.NotNull(reloaded);

            ShopSnapshot reloadedShop = reloaded!.GetSnapshot().PhaseState.ActiveShop!;
            Assert.Equal(rerolledShop.RerollCount, reloadedShop.RerollCount);
            Assert.Equal(rerolledShop.RerollPrice, reloadedShop.RerollPrice);
            Assert.Equal(rerolledShop.Cards, reloadedShop.Cards);
            reloaded.Save();
            Assert.Equal(recentOffersBeforeReload, TestHelpers.LoadSavedRun(repository).Memento.RecentlyOfferedCardIds);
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
            new NewRunRequest(commanderId, BattleModeKind.TacticalClash, Seed: 20261129UL, BreachDepth: 0),
            catalog,
            battleFactory,
            new InMemoryRunRepository());

        RunSnapshot runSnap = session.GetSnapshot();
        Assert.Equal(commanderId, runSnap.Commander.Definition.Id);
        Assert.Equal(12, runSnap.Inventory.Deck.Count);
        Assert.Single(runSnap.Inventory.Relics, r => r.Id == commanderDef.StartingRelicId);
        Assert.NotEmpty(runSnap.Map.Route.ReachableNodeIds);

        // Floor 0 node enters the opening battle.
        MapNodeId openingNode = runSnap.Map.Route.ReachableNodeIds[0];
        RunOperationResult enterRes = session.SelectMapNode(openingNode);
        Assert.Equal(RunOperationError.None, enterRes.Error);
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
