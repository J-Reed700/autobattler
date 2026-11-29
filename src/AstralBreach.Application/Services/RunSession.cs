using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Application Facade orchestrating a complete roguelike run across map navigation, battles, rewards, forges, shops, events, and persistence.
/// </summary>
public sealed class RunSession
{
    private const ulong BattleSeedSalt = 0xBADC0FFEEUL;

    private readonly BattleFactory _battleFactory;
    private readonly IActMapGenerator _mapGenerator;
    private readonly IRunRepository? _repository;
    private readonly List<CardDefinition> _cardPool;
    private readonly List<RelicDefinition> _relicPool;
    private readonly List<ItemDefinition> _itemPool;
    private readonly List<HeroCosmeticDefinition> _cosmeticPool;

    private RunSession(
        RunAggregate run,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IActMapGenerator mapGenerator,
        IRunRepository? repository)
    {
        Run = run;
        Catalog = catalog;
        _battleFactory = battleFactory;
        _mapGenerator = mapGenerator;
        _repository = repository;
        _cardPool = catalog.Cards.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).ToList();
        _relicPool = catalog.Relics.Values.OrderBy(r => r.Id.Value, StringComparer.Ordinal).ToList();
        _itemPool = catalog.Items.Values.OrderBy(i => i.Id.Value, StringComparer.Ordinal).ToList();
        _cosmeticPool = catalog.Cosmetics.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).ToList();
    }

    public RunAggregate Run { get; }
    public BattleSession? ActiveBattle { get; private set; }
    public IContentCatalog Catalog { get; }

    public static RunSession StartNewRun(
        CommanderDefId commanderId,
        BattleModeKind mode,
        ulong seed,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IActMapGenerator? mapGenerator = null,
        IRunRepository? repository = null,
        int breachDepth = 0)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(battleFactory);

        IActMapGenerator generator = mapGenerator ?? new ActMapGenerator();
        CommanderDefinition commander = catalog.GetCommander(commanderId);
        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);

        ActMap map = GenerateActMap(generator, actNumber: 1, seed, catalog);

        var commonItems = catalog.Items.Values
            .Where(i => i.Rarity == ItemRarity.Common)
            .OrderBy(i => i.Id.Value, StringComparer.Ordinal)
            .ToList();
        ItemDefId? startingItemId = commonItems.Count > 0
            ? commonItems[new DeterministicRng(seed ^ 0x7777UL).NextInt(commonItems.Count)].Id
            : null;

        RunAggregate run = RunAggregate.StartNew(
            commander,
            commanderUnit,
            mode,
            seed,
            map,
            startingItemId: startingItemId,
            breachDepth: breachDepth);

        var session = new RunSession(run, catalog, battleFactory, generator, repository);
        session.Save();
        return session;
    }

    public static RunSession? LoadSavedRun(
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        IActMapGenerator? mapGenerator = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(battleFactory);
        ArgumentNullException.ThrowIfNull(repository);

        RunMemento? memento = repository.Load();
        if (memento is null)
        {
            return null;
        }

        IActMapGenerator generator = mapGenerator ?? new ActMapGenerator();
        CommanderDefinition commander = catalog.GetCommander(memento.CommanderId);
        ActMap map = GenerateActMap(generator, memento.ActNumber, memento.Seed, catalog);
        RunAggregate run = RunAggregate.FromMemento(memento, commander, map);

        var session = new RunSession(run, catalog, battleFactory, generator, repository);
        if (run.Phase == RunPhase.InBattle)
        {
            session.CreateBattleForCurrentNode();
        }

        return session;
    }

    public RunSnapshot GetSnapshot()
    {
        var visited = Run.VisitedNodeIds.OrderBy(id => id).ToList();
        var reachable = Run.Phase == RunPhase.MapNavigation
            ? Run.Map.GetReachableNodes(Run.CurrentNodeId).Select(n => n.Id).ToList()
            : [];

        var deck = new List<RunCardSnapshot>(Run.Deck.Count);
        foreach (RunCardEntry entry in Run.Deck)
        {
            CardDefinition cardDef = Catalog.GetCard(entry.CardDefId);
            CardEnchantmentDefinition? enchantment = entry.EnchantmentId.HasValue
                ? Catalog.GetEnchantment(entry.EnchantmentId.Value)
                : null;
            int effectiveCost = cardDef.IsXCost
                ? 0
                : Math.Max(0, cardDef.EnergyCost - (entry.UpgradeLevel > 0 ? 1 : 0));

            deck.Add(new RunCardSnapshot(
                RunCardId: entry.RunCardId,
                CardDefId: entry.CardDefId,
                Name: cardDef.Name,
                Description: cardDef.Description,
                CardType: cardDef.CardType,
                EffectiveCost: effectiveCost,
                UpgradeLevel: entry.UpgradeLevel,
                EnchantmentId: entry.EnchantmentId,
                EnchantmentName: enchantment?.Name,
                EnchantmentDescription: enchantment?.Description,
                EquippedItemIds: entry.EquippedItemIds is { Count: > 0 } ? [.. entry.EquippedItemIds] : [],
                Rarity: cardDef.Rarity,
                IsXCost: cardDef.IsXCost));
        }

        var relics = Run.Relics.Select(Catalog.GetRelic).ToList();
        AnomalyEventDefinition? activeEvent = Run.ActiveEventId.HasValue
            ? Catalog.GetAnomalyEvent(Run.ActiveEventId.Value)
            : null;

        return new RunSnapshot(
            RunId: Run.RunId,
            Seed: Run.Seed,
            CommanderId: Run.Commander.Id,
            CommanderName: Run.Commander.Name,
            CommanderTitle: Run.Commander.Title,
            FactionTag: Run.Commander.FactionTag,
            Mode: Run.Mode,
            ActNumber: Run.ActNumber,
            CurrentHp: Run.CurrentHp,
            MaxHp: Run.MaxHp,
            Salvage: Run.Salvage,
            Phase: Run.Phase,
            CurrentNodeId: Run.CurrentNodeId,
            VisitedNodeIds: visited,
            ReachableNodeIds: reachable,
            Map: Run.Map,
            Deck: deck,
            Relics: relics,
            PendingReward: Run.PendingReward,
            ActiveShop: Run.ActiveShop,
            ActiveEvent: activeEvent,
            LastEventSummary: Run.LastEventSummary,
            BattlesWon: Run.BattlesWon,
            ElitesDefeated: Run.ElitesDefeated,
            ItemStash: [.. Run.ItemStash],
            CommanderEquippedItemIds: [.. Run.CommanderEquippedItemIds],
            PendingActTransition: Run.PendingActTransition,
            TotalActs: RunAggregate.TotalActs,
            BreachDepth: Run.BreachDepth,
            ActiveVault: Run.ActiveVault,
            ActiveArmory: Run.ActiveArmory,
            VictoryCosmeticReward: Run.VictoryCosmeticReward);
    }

    public RunOperationResult SetMode(BattleModeKind mode)
    {
        RunOperationResult result = Run.SetMode(mode);
        if (!result.Success)
        {
            return result;
        }

        if (Run.Phase == RunPhase.InBattle)
        {
            CreateBattleForCurrentNode();
        }

        Save();
        return result;
    }

    public RunOperationResult SelectMapNode(MapNodeId nodeId)
    {
        RunOperationResult result = Run.SelectNode(nodeId, _cardPool, _relicPool, _itemPool);
        if (!result.Success)
        {
            return result;
        }

        if (Run.Phase == RunPhase.InBattle)
        {
            CreateBattleForCurrentNode();
        }

        Save();
        return result;
    }

    public RunOperationResult CompleteActiveBattle(IReadOnlySet<CosmeticDefId>? ownedCosmeticIds = null)
    {
        if (ActiveBattle is null)
        {
            return RunOperationResult.Fail("There is no active battle to complete.");
        }

        if (ActiveBattle.Battle.Outcome == BattleOutcome.InProgress)
        {
            return RunOperationResult.Fail("Cannot complete battle while it is still in progress.");
        }

        int remainingHp = ActiveBattle.Battle.PlayerCommander.CurrentHp;
        RunOperationResult result = Run.CompleteBattle(
            ActiveBattle.Battle.Outcome,
            remainingHp,
            _cardPool,
            _relicPool,
            _itemPool,
            _cosmeticPool,
            ownedCosmeticIds);
        if (!result.Success)
        {
            return result;
        }

        ActiveBattle = null;
        Save();
        return result;
    }

    public RunOperationResult ClaimRewardCard(CardDefId cardId) =>
        ExecuteAndPersist(() => Run.ClaimRewardCard(cardId, _relicPool, Catalog.Cards));

    public RunOperationResult ClaimRewardRelic() =>
        ExecuteAndPersist(Run.ClaimRewardRelic);

    public RunOperationResult ClaimRewardItem() =>
        ExecuteAndPersist(Run.ClaimRewardItem);

    public RunOperationResult ClaimRewardCosmetic() =>
        ExecuteAndPersist(Run.ClaimRewardCosmetic);

    public RunOperationResult FinishReward() =>
        ExecuteAndPersist(Run.FinishRewardAndReturnToMap);

    public RunOperationResult ClaimActTransitionRelic(RelicDefId relicId) =>
        ExecuteAndPersist(() => Run.ClaimActTransitionRelic(relicId));

    public RunOperationResult ProceedToNextAct()
    {
        if (Run.Phase != RunPhase.ActTransition)
        {
            return RunOperationResult.Fail($"Cannot advance to next act during phase '{Run.Phase}'.");
        }

        if (Run.ActNumber >= RunAggregate.TotalActs)
        {
            return RunOperationResult.Fail($"Already at final Act {Run.ActNumber}.");
        }

        ActMap nextMap = GenerateActMap(_mapGenerator, Run.ActNumber + 1, Run.Seed, Catalog);
        return ExecuteAndPersist(() => Run.AdvanceToNextAct(nextMap));
    }

    public RunOperationResult UseForgeRest() =>
        ExecuteAndPersist(Run.UseForgeRest);

    public RunOperationResult UseForgeUpgrade(int runCardId) =>
        ExecuteAndPersist(() => Run.UseForgeUpgrade(runCardId));

    public RunOperationResult UseForgeEnchant(int runCardId, EnchantmentDefId enchantmentId)
    {
        if (!Catalog.Enchantments.ContainsKey(enchantmentId))
        {
            return RunOperationResult.Fail($"Unknown enchantment '{enchantmentId}'.");
        }

        return ExecuteAndPersist(() => Run.UseForgeEnchant(runCardId, enchantmentId, Catalog.Cards));
    }

    public RunOperationResult BuyShopCard(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopCard(offerIndex, _relicPool, Catalog.Cards));

    public RunOperationResult BuyShopRelic(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopRelic(offerIndex));

    public RunOperationResult BuyShopItem(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopItem(offerIndex));

    public RunOperationResult EquipItemOnCard(int runCardId, ItemDefId itemId)
    {
        if (!Catalog.Items.ContainsKey(itemId))
        {
            return RunOperationResult.Fail($"Unknown item '{itemId}'.");
        }

        return ExecuteAndPersist(() => Run.EquipItemOnCard(runCardId, itemId, Catalog.Cards));
    }

    public RunOperationResult UnequipItemFromCard(int runCardId, ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.UnequipItemFromCard(runCardId, itemId));

    public RunOperationResult EquipItemOnCommander(ItemDefId itemId)
    {
        if (!Catalog.Items.ContainsKey(itemId))
        {
            return RunOperationResult.Fail($"Unknown item '{itemId}'.");
        }

        return ExecuteAndPersist(() => Run.EquipItemOnCommander(itemId));
    }

    public RunOperationResult UnequipItemFromCommander(ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.UnequipItemFromCommander(itemId));

    public RunOperationResult RemoveShopCard(int runCardId) =>
        ExecuteAndPersist(() => Run.RemoveCardAtShop(runCardId));

    public RunOperationResult RerollShop() =>
        ExecuteAndPersist(() => Run.RerollShop(_cardPool, _relicPool, _itemPool));

    public RunOperationResult LeaveShop() =>
        ExecuteAndPersist(Run.LeaveShop);

    public RunOperationResult ClaimVaultItem() =>
        ExecuteAndPersist(Run.ClaimVaultItem);

    public RunOperationResult ClaimVaultRelic() =>
        ExecuteAndPersist(Run.ClaimVaultRelic);

    public RunOperationResult ClaimVaultSalvageCache() =>
        ExecuteAndPersist(Run.ClaimVaultSalvageCache);

    public RunOperationResult ClaimArmoryGear(ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.ClaimArmoryGear(itemId));

    public RunOperationResult ClaimArmoryCard(CardDefId cardId) =>
        ExecuteAndPersist(() => Run.ClaimArmoryCard(cardId, _relicPool, Catalog.Cards));

    public RunOperationResult ReplicateDeckCardAtArmory(int runCardId) =>
        ExecuteAndPersist(() => Run.ReplicateDeckCardAtArmory(runCardId));

    public RunOperationResult LeaveArmoryRelay() =>
        ExecuteAndPersist(Run.LeaveArmoryRelay);

    public RunOperationResult ResolveAnomalyChoice(int choiceIndex)
    {
        if (Run.Phase != RunPhase.AnomalyShrine || !Run.ActiveEventId.HasValue)
        {
            return RunOperationResult.Fail($"Cannot resolve anomaly choice during phase '{Run.Phase}'.");
        }

        if (!Catalog.AnomalyEvents.TryGetValue(Run.ActiveEventId.Value, out AnomalyEventDefinition? evt))
        {
            return RunOperationResult.Fail($"Unknown anomaly event '{Run.ActiveEventId.Value}'.");
        }

        return ExecuteAndPersist(() => Run.ResolveAnomalyChoice(choiceIndex, evt, _cardPool, _relicPool, _itemPool));
    }

    public void Save()
    {
        if (_repository is null)
        {
            return;
        }

        if (Run.Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            _repository.DeleteSave();
            return;
        }

        _repository.Save(Run.ToMemento());
    }

    private RunOperationResult ExecuteAndPersist(Func<RunOperationResult> action)
    {
        RunOperationResult result = action();
        if (result.Success)
        {
            Save();
        }

        return result;
    }

    private void CreateBattleForCurrentNode()
    {
        if (!Run.CurrentNodeId.HasValue)
        {
            throw new InvalidOperationException("Cannot start battle without a selected map node.");
        }

        MapNode currentNode = Run.Map.GetNode(Run.CurrentNodeId.Value);
        if (!currentNode.EncounterId.HasValue)
        {
            throw new InvalidOperationException($"Map node '{currentNode.Id}' ({currentNode.NodeType}) has no encounter assigned.");
        }

        ulong battleSeed = Run.Seed ^
                           ((ulong)Run.ActNumber * 0x9E3779B97F4A7C15UL) ^
                           ((ulong)currentNode.Id.Value * BattleSeedSalt);

        var deckCardIds = Run.Deck.Select(e => e.CardDefId).ToList();
        var config = new BattleSetupConfig(
            EncounterId: currentNode.EncounterId.Value,
            CommanderUnitId: Run.Commander.UnitDefId,
            CommanderCurrentHp: Run.CurrentHp,
            DeckCardIds: deckCardIds,
            Seed: battleSeed,
            Mode: Run.Mode,
            RelicIds: Run.Relics,
            RunDeckCards: Run.Deck,
            CommanderMaxHpOverride: Run.MaxHp,
            CommanderEquippedItemIds: Run.CommanderEquippedItemIds,
            BreachDepth: Run.BreachDepth,
            ActNumber: Run.ActNumber,
            FloorIndex: currentNode.Floor,
            SectorModifier: currentNode.Modifier);

        ActiveBattle = _battleFactory.CreateBattle(config);
    }

    private static ActMap GenerateActMap(IActMapGenerator generator, int actNumber, ulong seed, IContentCatalog catalog)
    {
        var encounters = catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();
        var events = catalog.AnomalyEvents.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();
        return generator.Generate(actNumber, seed, encounters, events);
    }
}
