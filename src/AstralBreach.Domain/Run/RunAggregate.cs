using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ShopCardOffer(
    int OfferIndex,
    CardDefId CardDefId,
    int Price,
    bool IsPurchased,
    bool IsExotic = false,
    int UpgradeLevel = 0);

public sealed record ShopRelicOffer(int OfferIndex, RelicDefId RelicDefId, int Price, bool IsPurchased);

public sealed record ShopItemOffer(int OfferIndex, ItemDefId ItemDefId, int Price, bool IsPurchased);

public sealed record ShopState(
    IReadOnlyList<ShopCardOffer> Cards,
    IReadOnlyList<ShopRelicOffer> Relics,
    int CardRemovalPrice,
    bool CardRemovalUsed,
    IReadOnlyList<ShopItemOffer>? Items = null,
    int RerollPrice = 25,
    int RerollCount = 0);

public sealed record BattleRewardState(
    int SalvageReward,
    IReadOnlyList<CardDefId> CardChoices,
    RelicDefId? RelicReward,
    bool CardClaimed,
    bool RelicClaimed,
    ItemDefId? ItemReward = null,
    bool ItemClaimed = false,
    IReadOnlyList<int>? CardUpgradeLevels = null,
    bool AllowBothMajorSpoils = false,
    CosmeticDefId? CosmeticReward = null,
    bool CosmeticClaimed = false);

public sealed record VaultCacheState(
    ItemDefId? OfferedItemId,
    RelicDefId? OfferedRelicId,
    int SalvageOffer);

public sealed record ArmoryRelayState(
    IReadOnlyList<ItemDefId> GearChoices,
    IReadOnlyList<CardDefId> RequisitionCards,
    int RequisitionUpgradeLevel = 0);

public sealed record ActTransitionState(
    int CompletedActNumber,
    int NextActNumber,
    int SalvageAwarded,
    int HpRestored,
    int MaxHpBonus,
    IReadOnlyList<RelicDefId> RelicChoices,
    RelicDefId? ClaimedRelicId = null,
    CosmeticDefId? CosmeticReward = null);

public sealed record RunOperationResult(bool Success, string? Message = null)
{
    public static RunOperationResult Ok(string? message = null) => new(true, message);
    public static RunOperationResult Fail(string message) => new(false, message);
}

public sealed record RunMemento(
    string RunId,
    ulong Seed,
    CommanderDefId CommanderId,
    BattleModeKind Mode,
    int ActNumber,
    int CurrentHp,
    int MaxHp,
    int Salvage,
    int NextRunCardId,
    int StepCounter,
    int BattlesWon,
    int ElitesDefeated,
    MapNodeId? CurrentNodeId,
    IReadOnlyList<MapNodeId> VisitedNodeIds,
    RunPhase Phase,
    IReadOnlyList<RunCardEntry> Deck,
    IReadOnlyList<RelicDefId> Relics,
    BattleRewardState? PendingReward,
    ShopState? ActiveShop,
    AnomalyEventDefId? ActiveEventId,
    string? LastEventSummary,
    IReadOnlyList<ItemDefId>? ItemStash = null,
    IReadOnlyList<ItemDefId>? CommanderEquippedItemIds = null,
    ActTransitionState? PendingActTransition = null,
    int BreachDepth = 0,
    int RarePityOffset = -5,
    VaultCacheState? ActiveVault = null,
    ArmoryRelayState? ActiveArmory = null,
    IReadOnlyList<CardDefId>? RecentlyOfferedCardIds = null,
    CosmeticDefId? VictoryCosmeticReward = null);

/// <summary>
/// Aggregate Root for a multi-act roguelite run: owns map progression, deck composition,
/// relics, equippable items, Salvage economy, shops, forges, anomaly events, and battle mode preference.
/// </summary>
public sealed class RunAggregate
{
    public const int TotalActs = 3;
    public const int MinimumDeckSize = 4;
    public const int MaxItemsPerUnit = 2;
    public const int DefaultShopCardRemovalPrice = 60;
    public const int DefaultShopRerollBasePrice = 25;
    public const int DefaultShopRerollIncrement = 15;
    public const int MaxRecentOfferedCards = 18;
    public const int SkirmishSalvageReward = 35;
    public const int EliteSalvageReward = 70;
    public const int BossSalvageReward = 120;
    public const int InitialRarePityOffset = -5;
    public const int MaxRarePityOffset = 40;

    private readonly List<RunCardEntry> _deck;
    private readonly List<RelicDefId> _relics;
    private readonly List<ItemDefId> _itemStash;
    private readonly List<ItemDefId> _commanderEquippedItemIds;
    private readonly HashSet<MapNodeId> _visitedNodeIds;
    private readonly List<CardDefId> _recentlyOfferedCardIds;
    private int _nextRunCardId;

    private RunAggregate(
        string runId,
        ulong seed,
        CommanderDefinition commander,
        BattleModeKind mode,
        int actNumber,
        int currentHp,
        int maxHp,
        int salvage,
        int nextRunCardId,
        int stepCounter,
        int battlesWon,
        int elitesDefeated,
        ActMap map,
        MapNodeId? currentNodeId,
        HashSet<MapNodeId> visitedNodeIds,
        RunPhase phase,
        List<RunCardEntry> deck,
        List<RelicDefId> relics,
        List<ItemDefId> itemStash,
        List<ItemDefId> commanderEquippedItemIds,
        BattleRewardState? pendingReward,
        ShopState? activeShop,
        AnomalyEventDefId? activeEventId,
        string? lastEventSummary,
        ActTransitionState? pendingActTransition,
        int breachDepth,
        int rarePityOffset,
        VaultCacheState? activeVault,
        ArmoryRelayState? activeArmory,
        List<CardDefId> recentlyOfferedCardIds,
        CosmeticDefId? victoryCosmeticReward)
    {
        RunId = runId;
        Seed = seed;
        Commander = commander;
        Mode = mode;
        ActNumber = actNumber;
        CurrentHp = currentHp;
        MaxHp = maxHp;
        Salvage = salvage;
        _nextRunCardId = nextRunCardId;
        StepCounter = stepCounter;
        BattlesWon = battlesWon;
        ElitesDefeated = elitesDefeated;
        Map = map;
        CurrentNodeId = currentNodeId;
        _visitedNodeIds = visitedNodeIds;
        Phase = phase;
        _deck = deck;
        _relics = relics;
        _itemStash = itemStash;
        _commanderEquippedItemIds = commanderEquippedItemIds;
        PendingReward = pendingReward;
        ActiveShop = activeShop;
        ActiveEventId = activeEventId;
        LastEventSummary = lastEventSummary;
        PendingActTransition = pendingActTransition;
        BreachDepth = breachDepth;
        RarePityOffset = Math.Clamp(rarePityOffset, InitialRarePityOffset, MaxRarePityOffset);
        ActiveVault = activeVault;
        ActiveArmory = activeArmory;
        _recentlyOfferedCardIds = recentlyOfferedCardIds;
        VictoryCosmeticReward = victoryCosmeticReward;
    }

    public string RunId { get; }
    public ulong Seed { get; }
    public CommanderDefinition Commander { get; }
    public BattleModeKind Mode { get; private set; }
    public int ActNumber { get; private set; }
    public int CurrentHp { get; private set; }
    public int MaxHp { get; private set; }
    public int Salvage { get; private set; }
    public int BreachDepth { get; }
    public int RarePityOffset { get; private set; }
    public IReadOnlyList<RunCardEntry> Deck => _deck;
    public IReadOnlyList<RelicDefId> Relics => _relics;
    public IReadOnlyList<ItemDefId> ItemStash => _itemStash;
    public IReadOnlyList<ItemDefId> CommanderEquippedItemIds => _commanderEquippedItemIds;
    public IReadOnlyList<CardDefId> RecentlyOfferedCardIds => _recentlyOfferedCardIds;
    public ActMap Map { get; private set; }
    public MapNodeId? CurrentNodeId { get; private set; }
    public IReadOnlySet<MapNodeId> VisitedNodeIds => _visitedNodeIds;
    public RunPhase Phase { get; private set; }
    public BattleRewardState? PendingReward { get; private set; }
    public ShopState? ActiveShop { get; private set; }
    public AnomalyEventDefId? ActiveEventId { get; private set; }
    public VaultCacheState? ActiveVault { get; private set; }
    public ArmoryRelayState? ActiveArmory { get; private set; }
    public string? LastEventSummary { get; private set; }
    public ActTransitionState? PendingActTransition { get; private set; }
    public CosmeticDefId? VictoryCosmeticReward { get; private set; }
    public int BattlesWon { get; private set; }
    public int ElitesDefeated { get; private set; }
    public int StepCounter { get; private set; }

    public static RunAggregate StartNew(
        CommanderDefinition commander,
        UnitDefinition commanderUnit,
        BattleModeKind mode,
        ulong seed,
        ActMap map,
        int startingSalvage = 80,
        ItemDefId? startingItemId = null,
        int breachDepth = 0)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(commanderUnit);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentOutOfRangeException.ThrowIfNegative(startingSalvage);

        int clampedDepth = Math.Clamp(breachDepth, BreachDepthModifiers.MinBreachDepth, BreachDepthModifiers.MaxBreachDepth);
        BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(clampedDepth);

        int maxHp = Math.Max(20, commanderUnit.BaseStats.MaxHp + mods.StartingCommanderMaxHpDelta);
        int adjustedSalvage = Math.Max(0, startingSalvage + mods.StartingSalvageDelta);
        int nextRunCardId = 1;

        var deck = new List<RunCardEntry>(commander.StarterDeckCardIds.Count);
        for (int i = 0; i < commander.StarterDeckCardIds.Count; i++)
        {
            deck.Add(new RunCardEntry(nextRunCardId++, commander.StarterDeckCardIds[i]));
        }

        var relics = new List<RelicDefId>();
        if (!string.IsNullOrWhiteSpace(commander.StartingRelicId.Value))
        {
            relics.Add(commander.StartingRelicId);
        }

        var itemStash = new List<ItemDefId>();
        if (startingItemId.HasValue)
        {
            itemStash.Add(startingItemId.Value);
        }

        string runId = $"run-{seed:X16}-{commander.Id.Value}";

        return new RunAggregate(
            runId: runId,
            seed: seed,
            commander: commander,
            mode: mode,
            actNumber: map.ActNumber,
            currentHp: maxHp,
            maxHp: maxHp,
            salvage: adjustedSalvage,
            nextRunCardId: nextRunCardId,
            stepCounter: 0,
            battlesWon: 0,
            elitesDefeated: 0,
            map: map,
            currentNodeId: null,
            visitedNodeIds: [],
            phase: RunPhase.MapNavigation,
            deck: deck,
            relics: relics,
            itemStash: itemStash,
            commanderEquippedItemIds: [],
            pendingReward: null,
            activeShop: null,
            activeEventId: null,
            lastEventSummary: null,
            pendingActTransition: null,
            breachDepth: clampedDepth,
            rarePityOffset: InitialRarePityOffset,
            activeVault: null,
            activeArmory: null,
            recentlyOfferedCardIds: [],
            victoryCosmeticReward: null);
    }

    public static RunAggregate FromMemento(
        RunMemento memento,
        CommanderDefinition commander,
        ActMap map)
    {
        ArgumentNullException.ThrowIfNull(memento);
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(map);

        if (memento.CommanderId != commander.Id)
        {
            throw new ArgumentException(
                $"Memento commander '{memento.CommanderId}' does not match '{commander.Id}'.",
                nameof(commander));
        }

        int maxHp = Math.Max(1, memento.MaxHp);
        int currentHp = Math.Clamp(memento.CurrentHp, 0, maxHp);

        var run = new RunAggregate(
            runId: memento.RunId,
            seed: memento.Seed,
            commander: commander,
            mode: memento.Mode,
            actNumber: memento.ActNumber,
            currentHp: currentHp,
            maxHp: maxHp,
            salvage: Math.Max(0, memento.Salvage),
            nextRunCardId: Math.Max(1, memento.NextRunCardId),
            stepCounter: Math.Max(0, memento.StepCounter),
            battlesWon: Math.Max(0, memento.BattlesWon),
            elitesDefeated: Math.Max(0, memento.ElitesDefeated),
            map: map,
            currentNodeId: memento.CurrentNodeId,
            visitedNodeIds: [.. memento.VisitedNodeIds],
            phase: memento.Phase,
            deck: [.. memento.Deck],
            relics: [.. memento.Relics],
            itemStash: memento.ItemStash is { Count: > 0 } ? [.. memento.ItemStash] : [],
            commanderEquippedItemIds: memento.CommanderEquippedItemIds is { Count: > 0 } ? [.. memento.CommanderEquippedItemIds] : [],
            pendingReward: memento.PendingReward,
            activeShop: memento.ActiveShop,
            activeEventId: memento.ActiveEventId,
            lastEventSummary: memento.LastEventSummary,
            pendingActTransition: memento.PendingActTransition,
            breachDepth: Math.Clamp(memento.BreachDepth, BreachDepthModifiers.MinBreachDepth, BreachDepthModifiers.MaxBreachDepth),
            rarePityOffset: memento.RarePityOffset,
            activeVault: memento.ActiveVault,
            activeArmory: memento.ActiveArmory,
            recentlyOfferedCardIds: [],
            victoryCosmeticReward: memento.VictoryCosmeticReward);

        if (memento.RecentlyOfferedCardIds is { Count: > 0 })
        {
            run.RecordOfferedCards(memento.RecentlyOfferedCardIds);
        }

        return run;
    }

    public RunMemento ToMemento()
    {
        var visitedOrdered = new List<MapNodeId>(_visitedNodeIds);
        visitedOrdered.Sort();

        return new RunMemento(
            RunId: RunId,
            Seed: Seed,
            CommanderId: Commander.Id,
            Mode: Mode,
            ActNumber: ActNumber,
            CurrentHp: CurrentHp,
            MaxHp: MaxHp,
            Salvage: Salvage,
            NextRunCardId: _nextRunCardId,
            StepCounter: StepCounter,
            BattlesWon: BattlesWon,
            ElitesDefeated: ElitesDefeated,
            CurrentNodeId: CurrentNodeId,
            VisitedNodeIds: visitedOrdered,
            Phase: Phase,
            Deck: [.. _deck],
            Relics: [.. _relics],
            PendingReward: PendingReward,
            ActiveShop: ActiveShop,
            ActiveEventId: ActiveEventId,
            LastEventSummary: LastEventSummary,
            ItemStash: [.. _itemStash],
            CommanderEquippedItemIds: [.. _commanderEquippedItemIds],
            PendingActTransition: PendingActTransition,
            BreachDepth: BreachDepth,
            RarePityOffset: RarePityOffset,
            ActiveVault: ActiveVault,
            ActiveArmory: ActiveArmory,
            RecentlyOfferedCardIds: [.. _recentlyOfferedCardIds],
            VictoryCosmeticReward: VictoryCosmeticReward);
    }

    public ulong DeriveStepSeed(ulong salt)
    {
        return Seed ^ ((ulong)(++StepCounter) * 0x517CC1B727220A95UL) ^ salt;
    }

    public RunOperationResult SetMode(BattleModeKind mode)
    {
        if (!Enum.IsDefined(mode))
        {
            return RunOperationResult.Fail($"Unknown battle mode '{mode}'.");
        }

        Mode = mode;
        return RunOperationResult.Ok($"Battle mode switched to {mode}.");
    }

    public RunOperationResult EquipItemOnCard(
        int runCardId,
        ItemDefId itemId,
        IReadOnlyDictionary<CardDefId, CardDefinition> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);

        if (Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            return RunOperationResult.Fail($"Cannot equip items during phase '{Phase}'.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        RunCardEntry entry = _deck[deckIndex];
        if (!cards.TryGetValue(entry.CardDefId, out CardDefinition? cardDef))
        {
            return RunOperationResult.Fail($"Card definition '{entry.CardDefId}' was not found.");
        }

        if (cardDef.CardType is not (CardType.Unit or CardType.Banner))
        {
            return RunOperationResult.Fail("Only Unit and Banner cards can equip items.");
        }

        int stashIndex = _itemStash.IndexOf(itemId);
        if (stashIndex < 0)
        {
            return RunOperationResult.Fail($"Item '{itemId}' is not available in the stash.");
        }

        int equippedCount = entry.EquippedItemIds?.Count ?? 0;
        if (equippedCount >= MaxItemsPerUnit)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} already has the maximum of {MaxItemsPerUnit} equipped items.");
        }

        _itemStash.RemoveAt(stashIndex);
        var updatedEquipped = entry.EquippedItemIds is { Count: > 0 }
            ? new List<ItemDefId>(entry.EquippedItemIds)
            : new List<ItemDefId>(1);
        updatedEquipped.Add(itemId);

        _deck[deckIndex] = entry with { EquippedItemIds = updatedEquipped };
        return RunOperationResult.Ok();
    }

    public RunOperationResult UnequipItemFromCard(int runCardId, ItemDefId itemId)
    {
        if (Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            return RunOperationResult.Fail($"Cannot unequip items during phase '{Phase}'.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        RunCardEntry entry = _deck[deckIndex];
        if (entry.EquippedItemIds is null || entry.EquippedItemIds.Count == 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} has no equipped items.");
        }

        int equippedIndex = -1;
        for (int i = 0; i < entry.EquippedItemIds.Count; i++)
        {
            if (entry.EquippedItemIds[i] == itemId)
            {
                equippedIndex = i;
                break;
            }
        }

        if (equippedIndex < 0)
        {
            return RunOperationResult.Fail($"Item '{itemId}' is not equipped on run card #{runCardId}.");
        }

        var updatedEquipped = new List<ItemDefId>(entry.EquippedItemIds);
        updatedEquipped.RemoveAt(equippedIndex);
        _deck[deckIndex] = entry with { EquippedItemIds = updatedEquipped };
        _itemStash.Add(itemId);
        return RunOperationResult.Ok();
    }

    public RunOperationResult EquipItemOnCommander(ItemDefId itemId)
    {
        if (Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            return RunOperationResult.Fail($"Cannot equip items during phase '{Phase}'.");
        }

        if (_commanderEquippedItemIds.Count >= MaxItemsPerUnit)
        {
            return RunOperationResult.Fail($"Commander already has the maximum of {MaxItemsPerUnit} equipped items.");
        }

        int stashIndex = _itemStash.IndexOf(itemId);
        if (stashIndex < 0)
        {
            return RunOperationResult.Fail($"Item '{itemId}' is not available in the stash.");
        }

        _itemStash.RemoveAt(stashIndex);
        _commanderEquippedItemIds.Add(itemId);
        return RunOperationResult.Ok();
    }

    public RunOperationResult UnequipItemFromCommander(ItemDefId itemId)
    {
        if (Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            return RunOperationResult.Fail($"Cannot unequip items during phase '{Phase}'.");
        }

        int equippedIndex = _commanderEquippedItemIds.IndexOf(itemId);
        if (equippedIndex < 0)
        {
            return RunOperationResult.Fail($"Item '{itemId}' is not equipped on the Commander.");
        }

        _commanderEquippedItemIds.RemoveAt(equippedIndex);
        _itemStash.Add(itemId);
        return RunOperationResult.Ok();
    }

    public bool ShouldAutoUpgradeDraftedCard(
        CardDefId cardId,
        IReadOnlyList<RelicDefinition>? relicPool,
        IReadOnlyDictionary<CardDefId, CardDefinition>? cards)
    {
        if (relicPool is null || cards is null || _relics.Count == 0 || relicPool.Count == 0)
        {
            return false;
        }

        if (!cards.TryGetValue(cardId, out CardDefinition? cardDef) ||
            cardDef.CardType is not (CardType.Unit or CardType.Banner))
        {
            return false;
        }

        for (int i = 0; i < _relics.Count; i++)
        {
            RelicDefId ownedId = _relics[i];
            for (int j = 0; j < relicPool.Count; j++)
            {
                if (relicPool[j].Id == ownedId && relicPool[j].Modifiers?.UpgradeDraftedUnits == true)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public RunOperationResult SelectNode(
        MapNodeId nodeId,
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool = null)
    {
        ArgumentNullException.ThrowIfNull(cardPool);
        ArgumentNullException.ThrowIfNull(relicPool);

        if (Phase != RunPhase.MapNavigation)
        {
            return RunOperationResult.Fail($"Cannot select a map node during phase '{Phase}'.");
        }

        IReadOnlyList<MapNode> reachable = Map.GetReachableNodes(CurrentNodeId);
        MapNode? targetNode = null;
        for (int i = 0; i < reachable.Count; i++)
        {
            if (reachable[i].Id == nodeId)
            {
                targetNode = reachable[i];
                break;
            }
        }

        if (targetNode is null)
        {
            return RunOperationResult.Fail($"Node '{nodeId}' is not reachable from current position.");
        }

        CurrentNodeId = nodeId;
        _visitedNodeIds.Add(nodeId);
        LastEventSummary = null;

        switch (targetNode.NodeType)
        {
            case MapNodeType.Skirmish:
            case MapNodeType.Elite:
            case MapNodeType.Boss:
                Phase = RunPhase.InBattle;
                break;

            case MapNodeType.ForgeCamp:
                Phase = RunPhase.ForgeCamp;
                break;

            case MapNodeType.VoidMarket:
                ActiveShop = GenerateShopState(cardPool, relicPool, itemPool);
                Phase = RunPhase.VoidMarket;
                break;

            case MapNodeType.AnomalyShrine:
                ActiveEventId = targetNode.EventId;
                Phase = RunPhase.AnomalyShrine;
                break;

            case MapNodeType.TreasureVault:
                ActiveVault = GenerateVaultCache(relicPool, itemPool);
                Phase = RunPhase.TreasureVault;
                break;

            case MapNodeType.ArmoryRelay:
                ActiveArmory = GenerateArmoryRelay(cardPool, itemPool);
                Phase = RunPhase.ArmoryRelay;
                break;

            default:
                return RunOperationResult.Fail($"Unsupported node type '{targetNode.NodeType}'.");
        }

        return RunOperationResult.Ok();
    }

    public RunOperationResult CompleteBattle(
        BattleOutcome outcome,
        int remainingCommanderHp,
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool = null,
        IReadOnlyList<HeroCosmeticDefinition>? cosmeticPool = null,
        IReadOnlySet<CosmeticDefId>? ownedCosmeticIds = null)
    {
        ArgumentNullException.ThrowIfNull(cardPool);
        ArgumentNullException.ThrowIfNull(relicPool);

        if (Phase != RunPhase.InBattle)
        {
            return RunOperationResult.Fail($"Cannot complete battle during phase '{Phase}'.");
        }

        if (outcome == BattleOutcome.InProgress)
        {
            return RunOperationResult.Fail("Cannot complete battle while outcome is still InProgress.");
        }

        CurrentHp = Math.Clamp(remainingCommanderHp, 0, MaxHp);
        if (outcome == BattleOutcome.Defeat || CurrentHp <= 0)
        {
            CurrentHp = 0;
            Phase = RunPhase.Defeat;
            return RunOperationResult.Ok("Commander defeated. Run ended.");
        }

        BattlesWon++;

        MapNode? currentNode = CurrentNodeId.HasValue ? Map.TryGetNode(CurrentNodeId.Value) : null;
        MapNodeType nodeType = currentNode?.NodeType ?? MapNodeType.Skirmish;
        SectorModifier nodeModifier = currentNode?.Modifier ?? SectorModifier.None;
        int currentFloor = currentNode?.Floor ?? 0;

        if (nodeType == MapNodeType.Elite)
        {
            ElitesDefeated++;
        }

        if (nodeType == MapNodeType.Boss)
        {
            int bossSalvage = BossSalvageReward + ((ActNumber - 1) * 45);
            Salvage += bossSalvage;
            // Boss rewards reset rare pity timer cleanly like Slay the Spire.
            RarePityOffset = InitialRarePityOffset;

            var transitionRng = new DeterministicRng(DeriveStepSeed(0xA1B2C3D4E5F60718UL));
            CosmeticDefId? bossCosmeticReward = PickBonusCosmetic(
                cosmeticPool,
                ownedCosmeticIds,
                transitionRng,
                preferMythic: ActNumber >= TotalActs,
                isBoss: true);

            if (ActNumber < TotalActs)
            {
                const int maxHpBonus = 10;
                MaxHp += maxHpBonus;

                int hpBefore = CurrentHp;
                int targetHeal = Math.Max(30, (int)Math.Round(MaxHp * 0.50));
                CurrentHp = Math.Min(MaxHp, CurrentHp + targetHeal);
                int hpRestored = CurrentHp - hpBefore;

                IReadOnlyList<RelicDefId> relicChoiceIds = PickBossTransitionRelics(relicPool, count: 3, transitionRng);

                PendingActTransition = new ActTransitionState(
                    CompletedActNumber: ActNumber,
                    NextActNumber: ActNumber + 1,
                    SalvageAwarded: bossSalvage,
                    HpRestored: hpRestored,
                    MaxHpBonus: maxHpBonus,
                    RelicChoices: relicChoiceIds,
                    ClaimedRelicId: null,
                    CosmeticReward: bossCosmeticReward);
                Phase = RunPhase.ActTransition;
                return RunOperationResult.Ok($"Act {ActNumber} Boss defeated! Choose a Boss Relic and advance to Act {ActNumber + 1}.");
            }

            VictoryCosmeticReward = bossCosmeticReward;
            Phase = RunPhase.Victory;
            return RunOperationResult.Ok($"Final Boss defeated! Campaign Victory! Awarded {bossSalvage} Salvage.");
        }

        int baseSalvage = nodeType == MapNodeType.Elite
            ? EliteSalvageReward + ((ActNumber - 1) * 25)
            : SkirmishSalvageReward + ((ActNumber - 1) * 18);
        int floorBonus = currentFloor >= 3 ? (currentFloor - 2) * (nodeType == MapNodeType.Elite ? 4 : 3) : 0;
        int salvageReward = ApplySectorSalvageBonus(baseSalvage + floorBonus, nodeModifier);
        Salvage += salvageReward;

        var rng = new DeterministicRng(DeriveStepSeed(0x243F6A8885A308D3UL));
        bool isApex = nodeModifier == SectorModifier.Overclocked;
        List<CardDefinition> chosenCards = PickScaledRewardCards(
            cardPool,
            count: 3,
            nodeType,
            nodeModifier,
            rng,
            updatePity: true);
        var cardChoices = new CardDefId[chosenCards.Count];
        var cardUpgradeLevels = new int[chosenCards.Count];
        double preUpgradeChance = GetRewardPreUpgradeChance(nodeModifier);

        for (int i = 0; i < chosenCards.Count; i++)
        {
            cardChoices[i] = chosenCards[i].Id;
            cardUpgradeLevels[i] = preUpgradeChance >= 1.0 || (preUpgradeChance > 0.0 && rng.NextDouble() < preUpgradeChance)
                ? 1
                : 0;
        }

        RelicDefId? relicReward = null;
        if (nodeType == MapNodeType.Elite)
        {
            List<RelicDefinition> chosenRelics = PickUnownedRelics(relicPool, count: 1, rng, preferRare: ActNumber >= 2 || isApex);
            if (chosenRelics.Count > 0)
            {
                relicReward = chosenRelics[0].Id;
            }
        }

        ItemDefId? itemReward = null;
        if (itemPool is { Count: > 0 })
        {
            if (nodeType == MapNodeType.Elite || nodeModifier == SectorModifier.BountySignal)
            {
                itemReward = PickWeightedItem(itemPool, rng, preferHighRarity: true, actNumber: ActNumber, boostMythic: isApex);
            }
            else if (BattlesWon % 2 == 1 || ActNumber >= 3)
            {
                itemReward = PickWeightedItem(itemPool, rng, preferHighRarity: ActNumber >= 2, actNumber: ActNumber, boostMythic: false);
            }
        }

        // Elite battles roll a strictly cosmetic hero trophy ON TOP OF normal spoils (never competes with Relic or Gear).
        CosmeticDefId? cosmeticReward = null;
        if (nodeType == MapNodeType.Elite && cosmeticPool is { Count: > 0 })
        {
            bool rollHit = isApex || rng.NextDouble() < 0.80;
            if (rollHit)
            {
                cosmeticReward = PickBonusCosmetic(
                    cosmeticPool,
                    ownedCosmeticIds,
                    rng,
                    preferMythic: ActNumber >= 2 || isApex,
                    isBoss: false);
            }
        }

        PendingReward = new BattleRewardState(
            SalvageReward: salvageReward,
            CardChoices: cardChoices,
            RelicReward: relicReward,
            CardClaimed: false,
            RelicClaimed: false,
            ItemReward: itemReward,
            ItemClaimed: false,
            CardUpgradeLevels: cardUpgradeLevels,
            AllowBothMajorSpoils: isApex,
            CosmeticReward: cosmeticReward,
            CosmeticClaimed: false);

        Phase = RunPhase.BattleReward;
        return RunOperationResult.Ok();
    }

    public RunOperationResult ClaimRewardCard(
        CardDefId cardId,
        IReadOnlyList<RelicDefinition>? relicPool = null,
        IReadOnlyDictionary<CardDefId, CardDefinition>? cards = null)
    {
        if (Phase != RunPhase.BattleReward || PendingReward is null)
        {
            return RunOperationResult.Fail("No active battle reward to claim.");
        }

        if (PendingReward.CardClaimed)
        {
            return RunOperationResult.Fail("Battle reward card has already been claimed.");
        }

        int choiceIndex = -1;
        for (int i = 0; i < PendingReward.CardChoices.Count; i++)
        {
            if (PendingReward.CardChoices[i] == cardId)
            {
                choiceIndex = i;
                break;
            }
        }

        if (choiceIndex < 0)
        {
            return RunOperationResult.Fail($"Card '{cardId}' is not among the offered battle reward choices.");
        }

        int droppedUpgrade = PendingReward.CardUpgradeLevels is not null && choiceIndex < PendingReward.CardUpgradeLevels.Count
            ? PendingReward.CardUpgradeLevels[choiceIndex]
            : 0;
        int relicAutoUpgrade = ShouldAutoUpgradeDraftedCard(cardId, relicPool, cards) ? 1 : 0;
        int upgradeLevel = Math.Max(droppedUpgrade, relicAutoUpgrade);
        _deck.Add(new RunCardEntry(_nextRunCardId++, cardId, UpgradeLevel: upgradeLevel));
        PendingReward = PendingReward with { CardClaimed = true };
        return RunOperationResult.Ok();
    }

    public RunOperationResult ClaimRewardRelic()
    {
        if (Phase != RunPhase.BattleReward || PendingReward is null)
        {
            return RunOperationResult.Fail("No active battle reward to claim.");
        }

        if (!PendingReward.RelicReward.HasValue)
        {
            return RunOperationResult.Fail("No relic reward is available.");
        }

        if (PendingReward.RelicClaimed)
        {
            return RunOperationResult.Fail("Battle reward relic has already been claimed.");
        }

        if (PendingReward.ItemClaimed && !PendingReward.AllowBothMajorSpoils)
        {
            return RunOperationResult.Fail("Already claimed the Cybernetic Gear reward from this encounter; you may only choose one major spoil.");
        }

        AddRelicIfUnowned(PendingReward.RelicReward.Value);
        PendingReward = PendingReward with { RelicClaimed = true };
        return RunOperationResult.Ok();
    }

    public RunOperationResult ClaimRewardItem()
    {
        if (Phase != RunPhase.BattleReward || PendingReward is null)
        {
            return RunOperationResult.Fail("No active battle reward to claim.");
        }

        if (!PendingReward.ItemReward.HasValue)
        {
            return RunOperationResult.Fail("No item reward is available.");
        }

        if (PendingReward.ItemClaimed)
        {
            return RunOperationResult.Fail("Battle reward item has already been claimed.");
        }

        if (PendingReward.RelicClaimed && !PendingReward.AllowBothMajorSpoils)
        {
            return RunOperationResult.Fail("Already claimed the Elite Relic from this encounter; you may only choose one major spoil.");
        }

        _itemStash.Add(PendingReward.ItemReward.Value);
        PendingReward = PendingReward with { ItemClaimed = true };
        return RunOperationResult.Ok();
    }

    public RunOperationResult ClaimRewardCosmetic()
    {
        if (Phase != RunPhase.BattleReward || PendingReward is null)
        {
            return RunOperationResult.Fail("No active battle reward to claim.");
        }

        if (!PendingReward.CosmeticReward.HasValue)
        {
            return RunOperationResult.Fail("No bonus cosmetic reward is available.");
        }

        if (PendingReward.CosmeticClaimed)
        {
            return RunOperationResult.Fail("Bonus cosmetic reward has already been claimed.");
        }

        PendingReward = PendingReward with { CosmeticClaimed = true };
        return RunOperationResult.Ok();
    }

    public RunOperationResult FinishRewardAndReturnToMap()
    {
        if (Phase != RunPhase.BattleReward)
        {
            return RunOperationResult.Fail($"Cannot finish battle reward during phase '{Phase}'.");
        }

        PendingReward = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok();
    }

    public RunOperationResult ClaimActTransitionRelic(RelicDefId relicId)
    {
        if (Phase != RunPhase.ActTransition || PendingActTransition is null)
        {
            return RunOperationResult.Fail("No active act transition to claim a relic from.");
        }

        if (PendingActTransition.ClaimedRelicId.HasValue)
        {
            return RunOperationResult.Fail("Act transition relic has already been claimed.");
        }

        bool validChoice = false;
        for (int i = 0; i < PendingActTransition.RelicChoices.Count; i++)
        {
            if (PendingActTransition.RelicChoices[i] == relicId)
            {
                validChoice = true;
                break;
            }
        }

        if (!validChoice)
        {
            return RunOperationResult.Fail($"Relic '{relicId}' is not among the offered act transition relic choices.");
        }

        AddRelicIfUnowned(relicId);
        PendingActTransition = PendingActTransition with { ClaimedRelicId = relicId };
        return RunOperationResult.Ok();
    }

    public RunOperationResult AdvanceToNextAct(ActMap nextActMap)
    {
        ArgumentNullException.ThrowIfNull(nextActMap);

        if (Phase != RunPhase.ActTransition)
        {
            return RunOperationResult.Fail($"Cannot advance to next act during phase '{Phase}'.");
        }

        if (ActNumber >= TotalActs || nextActMap.ActNumber != ActNumber + 1)
        {
            return RunOperationResult.Fail(
                $"Cannot advance from Act {ActNumber} to Act {nextActMap.ActNumber} (TotalActs={TotalActs}).");
        }

        ActNumber = nextActMap.ActNumber;
        Map = nextActMap;
        CurrentNodeId = null;
        _visitedNodeIds.Clear();
        PendingActTransition = null;
        PendingReward = null;
        ActiveShop = null;
        ActiveEventId = null;
        ActiveVault = null;
        ActiveArmory = null;
        LastEventSummary = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok($"Entered Act {ActNumber}.");
    }

    public RunOperationResult ClaimVaultItem()
    {
        if (Phase != RunPhase.TreasureVault || ActiveVault is null)
        {
            return RunOperationResult.Fail("No active Reliquary Vault to claim from.");
        }

        if (!ActiveVault.OfferedItemId.HasValue)
        {
            return RunOperationResult.Fail("No Cybernetic Gear is available in this Reliquary Vault.");
        }

        _itemStash.Add(ActiveVault.OfferedItemId.Value);
        LastEventSummary = "Recovered Cybernetic Gear from the Reliquary Vault.";
        ActiveVault = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult ClaimVaultRelic()
    {
        if (Phase != RunPhase.TreasureVault || ActiveVault is null)
        {
            return RunOperationResult.Fail("No active Reliquary Vault to claim from.");
        }

        if (!ActiveVault.OfferedRelicId.HasValue)
        {
            return RunOperationResult.Fail("No Relic is available in this Reliquary Vault.");
        }

        AddRelicIfUnowned(ActiveVault.OfferedRelicId.Value);
        LastEventSummary = "Secured an ancient Relic from the Reliquary Vault.";
        ActiveVault = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult ClaimVaultSalvageCache()
    {
        if (Phase != RunPhase.TreasureVault || ActiveVault is null)
        {
            return RunOperationResult.Fail("No active Reliquary Vault to claim from.");
        }

        int salvageGain = ActiveVault.SalvageOffer;
        Salvage += salvageGain;
        var rng = new DeterministicRng(DeriveStepSeed(0x6A09E667F3BCC908UL));
        UpgradeRandomUnupgradedCard(rng);
        LastEventSummary = $"Extracted +{salvageGain} Salvage & calibrated a random deck schematic.";
        ActiveVault = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult ClaimArmoryGear(ItemDefId itemId)
    {
        if (Phase != RunPhase.ArmoryRelay || ActiveArmory is null)
        {
            return RunOperationResult.Fail("No active Armory Relay session.");
        }

        if (!ActiveArmory.GearChoices.Contains(itemId))
        {
            return RunOperationResult.Fail($"Item '{itemId}' is not offered at this Armory Relay.");
        }

        _itemStash.Add(itemId);
        LastEventSummary = "Requisitioned Cybernetic Gear module from Armory Relay.";
        ActiveArmory = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult ClaimArmoryCard(
        CardDefId cardId,
        IReadOnlyList<RelicDefinition>? relicPool = null,
        IReadOnlyDictionary<CardDefId, CardDefinition>? cards = null)
    {
        if (Phase != RunPhase.ArmoryRelay || ActiveArmory is null)
        {
            return RunOperationResult.Fail("No active Armory Relay session.");
        }

        if (!ActiveArmory.RequisitionCards.Contains(cardId))
        {
            return RunOperationResult.Fail($"Card '{cardId}' is not offered at this Armory Relay.");
        }

        int autoUpgrade = ShouldAutoUpgradeDraftedCard(cardId, relicPool, cards) ? 1 : 0;
        int upgradeLevel = Math.Max(ActiveArmory.RequisitionUpgradeLevel, autoUpgrade);
        _deck.Add(new RunCardEntry(_nextRunCardId++, cardId, UpgradeLevel: upgradeLevel));
        LastEventSummary = "Drafted high-tier tactical schematic at Armory Relay.";
        ActiveArmory = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult ReplicateDeckCardAtArmory(int runCardId)
    {
        if (Phase != RunPhase.ArmoryRelay || ActiveArmory is null)
        {
            return RunOperationResult.Fail("No active Armory Relay session.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        RunCardEntry source = _deck[deckIndex];
        _deck.Add(new RunCardEntry(
            RunCardId: _nextRunCardId++,
            CardDefId: source.CardDefId,
            UpgradeLevel: source.UpgradeLevel,
            EnchantmentId: source.EnchantmentId,
            EquippedItemIds: null));
        LastEventSummary = "Replicated a combat schematic at the Armory Relay.";
        ActiveArmory = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok(LastEventSummary);
    }

    public RunOperationResult LeaveArmoryRelay()
    {
        if (Phase != RunPhase.ArmoryRelay)
        {
            return RunOperationResult.Fail($"Cannot leave Armory Relay during phase '{Phase}'.");
        }

        ActiveArmory = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok();
    }

    public RunOperationResult UseForgeRest()
    {
        if (Phase != RunPhase.ForgeCamp)
        {
            return RunOperationResult.Fail($"Cannot rest at Forge Camp during phase '{Phase}'.");
        }

        int healAmount = Math.Max(15, (int)Math.Round(MaxHp * 0.30));
        CurrentHp = Math.Min(MaxHp, CurrentHp + healAmount);
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok($"Restored {healAmount} HP at the Forge Camp.");
    }

    public RunOperationResult UseForgeUpgrade(int runCardId)
    {
        if (Phase != RunPhase.ForgeCamp)
        {
            return RunOperationResult.Fail($"Cannot upgrade cards during phase '{Phase}'.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        RunCardEntry entry = _deck[deckIndex];
        if (entry.UpgradeLevel > 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} is already upgraded.");
        }

        _deck[deckIndex] = entry with { UpgradeLevel = 1 };
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok();
    }

    public RunOperationResult UseForgeEnchant(
        int runCardId,
        EnchantmentDefId enchantmentId,
        IReadOnlyDictionary<CardDefId, CardDefinition> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);

        if (Phase != RunPhase.ForgeCamp)
        {
            return RunOperationResult.Fail($"Cannot enchant cards during phase '{Phase}'.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        RunCardEntry entry = _deck[deckIndex];
        if (!cards.TryGetValue(entry.CardDefId, out CardDefinition? cardDef))
        {
            return RunOperationResult.Fail($"Card definition '{entry.CardDefId}' was not found.");
        }

        if (cardDef.CardType is not (CardType.Unit or CardType.Banner))
        {
            return RunOperationResult.Fail("Only Unit and Banner cards can receive enchantments.");
        }

        _deck[deckIndex] = entry with { EnchantmentId = enchantmentId };
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok();
    }

    public RunOperationResult BuyShopCard(
        int offerIndex,
        IReadOnlyList<RelicDefinition>? relicPool = null,
        IReadOnlyDictionary<CardDefId, CardDefinition>? cards = null)
    {
        if (Phase != RunPhase.VoidMarket || ActiveShop is null)
        {
            return RunOperationResult.Fail("No active Void Market session.");
        }

        int listIndex = FindOfferIndex(ActiveShop.Cards, offerIndex, static o => o.OfferIndex);
        if (listIndex < 0)
        {
            return RunOperationResult.Fail($"Invalid shop card offer index {offerIndex}.");
        }

        ShopCardOffer offer = ActiveShop.Cards[listIndex];
        if (offer.IsPurchased)
        {
            return RunOperationResult.Fail($"Shop card offer {offerIndex} has already been purchased.");
        }

        if (Salvage < offer.Price)
        {
            return RunOperationResult.Fail($"Insufficient Salvage: need {offer.Price}, have {Salvage}.");
        }

        Salvage -= offer.Price;
        int upgradeLevel = Math.Max(
            offer.UpgradeLevel,
            ShouldAutoUpgradeDraftedCard(offer.CardDefId, relicPool, cards) ? 1 : 0);
        _deck.Add(new RunCardEntry(_nextRunCardId++, offer.CardDefId, UpgradeLevel: upgradeLevel));

        var updatedOffers = new List<ShopCardOffer>(ActiveShop.Cards);
        updatedOffers[listIndex] = offer with { IsPurchased = true };
        ActiveShop = ActiveShop with { Cards = updatedOffers };
        return RunOperationResult.Ok();
    }

    public RunOperationResult RerollShop(
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool = null)
    {
        ArgumentNullException.ThrowIfNull(cardPool);
        ArgumentNullException.ThrowIfNull(relicPool);

        if (Phase != RunPhase.VoidMarket || ActiveShop is null)
        {
            return RunOperationResult.Fail("No active Void Market session.");
        }

        if (Salvage < ActiveShop.RerollPrice)
        {
            return RunOperationResult.Fail($"Insufficient Salvage: need {ActiveShop.RerollPrice}, have {Salvage}.");
        }

        Salvage -= ActiveShop.RerollPrice;

        var rng = new DeterministicRng(DeriveStepSeed(0x428A2F98D728AE22UL));
        double shopDiscount = GetTotalShopDiscount(relicPool);
        double priceMultiplier = BreachDepthModifiers.ForDepth(BreachDepth).ShopPriceMultiplier;

        List<ShopCardOffer> cardOffers = GenerateShopCardOffers(cardPool, rng, shopDiscount, priceMultiplier);
        List<ShopItemOffer> itemOffers = PickShopItemOffers(itemPool, rng, shopDiscount, priceMultiplier, ActNumber);
        List<ShopRelicOffer> relicOffers = RefreshShopRelicOffers(ActiveShop.Relics, relicPool, rng, shopDiscount, priceMultiplier);

        int nextRerollCount = ActiveShop.RerollCount + 1;
        int nextRerollPrice = ApplyShopPrice(
            DefaultShopRerollBasePrice + (nextRerollCount * DefaultShopRerollIncrement),
            shopDiscount,
            priceMultiplier);

        ActiveShop = ActiveShop with
        {
            Cards = cardOffers,
            Relics = relicOffers,
            Items = itemOffers,
            RerollPrice = nextRerollPrice,
            RerollCount = nextRerollCount
        };

        return RunOperationResult.Ok();
    }

    public RunOperationResult BuyShopRelic(int offerIndex)
    {
        if (Phase != RunPhase.VoidMarket || ActiveShop is null)
        {
            return RunOperationResult.Fail("No active Void Market session.");
        }

        int listIndex = FindOfferIndex(ActiveShop.Relics, offerIndex, static o => o.OfferIndex);
        if (listIndex < 0)
        {
            return RunOperationResult.Fail($"Invalid shop relic offer index {offerIndex}.");
        }

        ShopRelicOffer offer = ActiveShop.Relics[listIndex];
        if (offer.IsPurchased)
        {
            return RunOperationResult.Fail($"Shop relic offer {offerIndex} has already been purchased.");
        }

        if (Salvage < offer.Price)
        {
            return RunOperationResult.Fail($"Insufficient Salvage: need {offer.Price}, have {Salvage}.");
        }

        Salvage -= offer.Price;
        AddRelicIfUnowned(offer.RelicDefId);

        var updatedOffers = new List<ShopRelicOffer>(ActiveShop.Relics);
        updatedOffers[listIndex] = offer with { IsPurchased = true };
        ActiveShop = ActiveShop with { Relics = updatedOffers };
        return RunOperationResult.Ok();
    }

    public RunOperationResult BuyShopItem(int offerIndex)
    {
        if (Phase != RunPhase.VoidMarket || ActiveShop is null)
        {
            return RunOperationResult.Fail("No active Void Market session.");
        }

        IReadOnlyList<ShopItemOffer>? items = ActiveShop.Items;
        if (items is null || items.Count == 0)
        {
            return RunOperationResult.Fail($"Invalid shop item offer index {offerIndex}.");
        }

        int listIndex = FindOfferIndex(items, offerIndex, static o => o.OfferIndex);
        if (listIndex < 0)
        {
            return RunOperationResult.Fail($"Invalid shop item offer index {offerIndex}.");
        }

        ShopItemOffer offer = items[listIndex];
        if (offer.IsPurchased)
        {
            return RunOperationResult.Fail($"Shop item offer {offerIndex} has already been purchased.");
        }

        if (Salvage < offer.Price)
        {
            return RunOperationResult.Fail($"Insufficient Salvage: need {offer.Price}, have {Salvage}.");
        }

        Salvage -= offer.Price;
        _itemStash.Add(offer.ItemDefId);

        var updatedOffers = new List<ShopItemOffer>(items);
        updatedOffers[listIndex] = offer with { IsPurchased = true };
        ActiveShop = ActiveShop with { Items = updatedOffers };
        return RunOperationResult.Ok();
    }

    public RunOperationResult RemoveCardAtShop(int runCardId)
    {
        if (Phase != RunPhase.VoidMarket || ActiveShop is null)
        {
            return RunOperationResult.Fail("No active Void Market session.");
        }

        if (ActiveShop.CardRemovalUsed)
        {
            return RunOperationResult.Fail("Card removal has already been used in this Void Market.");
        }

        if (_deck.Count <= MinimumDeckSize)
        {
            return RunOperationResult.Fail($"Cannot remove card: deck size cannot drop below {MinimumDeckSize}.");
        }

        if (Salvage < ActiveShop.CardRemovalPrice)
        {
            return RunOperationResult.Fail(
                $"Insufficient Salvage for card removal: need {ActiveShop.CardRemovalPrice}, have {Salvage}.");
        }

        int deckIndex = FindDeckCardIndex(runCardId);
        if (deckIndex < 0)
        {
            return RunOperationResult.Fail($"Run card #{runCardId} was not found in deck.");
        }

        Salvage -= ActiveShop.CardRemovalPrice;
        ReturnEquippedItemsToStash(_deck[deckIndex]);
        _deck.RemoveAt(deckIndex);
        ActiveShop = ActiveShop with { CardRemovalUsed = true };
        return RunOperationResult.Ok();
    }

    public RunOperationResult LeaveShop()
    {
        if (Phase != RunPhase.VoidMarket)
        {
            return RunOperationResult.Fail($"Cannot leave Void Market during phase '{Phase}'.");
        }

        ActiveShop = null;
        Phase = RunPhase.MapNavigation;
        return RunOperationResult.Ok();
    }

    public RunOperationResult ResolveAnomalyChoice(
        int choiceIndex,
        AnomalyEventDefinition evt,
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool = null)
    {
        ArgumentNullException.ThrowIfNull(evt);
        ArgumentNullException.ThrowIfNull(cardPool);
        ArgumentNullException.ThrowIfNull(relicPool);

        if (Phase != RunPhase.AnomalyShrine)
        {
            return RunOperationResult.Fail($"Cannot resolve anomaly choice during phase '{Phase}'.");
        }

        if (ActiveEventId.HasValue && evt.Id != ActiveEventId.Value)
        {
            return RunOperationResult.Fail($"Expected anomaly event '{ActiveEventId.Value}', got '{evt.Id}'.");
        }

        if (choiceIndex < 0 || choiceIndex >= evt.Choices.Count)
        {
            return RunOperationResult.Fail($"Anomaly choice index {choiceIndex} is out of range.");
        }

        AnomalyChoiceDefinition choice = evt.Choices[choiceIndex];
        if (choice.SalvageDelta < 0 && Salvage < -choice.SalvageDelta)
        {
            return RunOperationResult.Fail($"Insufficient Salvage: need {-choice.SalvageDelta}, have {Salvage}.");
        }

        var rng = new DeterministicRng(DeriveStepSeed(0xA4093822299F31D0UL));

        Salvage = Math.Max(0, Salvage + choice.SalvageDelta);

        if (choice.MaxHpDelta != 0)
        {
            int previousMaxHp = MaxHp;
            MaxHp = Math.Max(20, MaxHp + choice.MaxHpDelta);
            if (choice.MaxHpDelta > 0 && choice.HpDelta == 0)
            {
                CurrentHp = Math.Min(MaxHp, CurrentHp + (MaxHp - previousMaxHp));
            }
            else if (choice.MaxHpDelta < 0)
            {
                CurrentHp = Math.Min(CurrentHp, MaxHp);
            }
        }

        if (choice.HpDelta != 0)
        {
            CurrentHp = Math.Clamp(CurrentHp + choice.HpDelta, 0, MaxHp);
        }

        if (choice.GrantRandomRelic)
        {
            List<RelicDefinition> relics = PickUnownedRelics(relicPool, count: 1, rng);
            if (relics.Count > 0)
            {
                AddRelicIfUnowned(relics[0].Id);
            }
        }

        if (choice.GrantRandomItem && itemPool is { Count: > 0 })
        {
            ItemDefId grantedItem = itemPool[rng.NextInt(itemPool.Count)].Id;
            _itemStash.Add(grantedItem);
        }

        if (choice.GrantRandomCard)
        {
            List<CardDefinition> cards = PickFactionWeightedCards(cardPool, count: 1, rng);
            if (cards.Count > 0)
            {
                _deck.Add(new RunCardEntry(_nextRunCardId++, cards[0].Id));
            }
        }

        if (choice.UpgradeRandomCard)
        {
            UpgradeRandomUnupgradedCard(rng);
        }

        if (choice.RemoveRandomCard && _deck.Count > MinimumDeckSize)
        {
            int removeIdx = rng.NextInt(_deck.Count);
            ReturnEquippedItemsToStash(_deck[removeIdx]);
            _deck.RemoveAt(removeIdx);
        }

        LastEventSummary = choice.ResultText;
        ActiveEventId = null;

        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
            Phase = RunPhase.Defeat;
        }
        else
        {
            Phase = RunPhase.MapNavigation;
        }

        return RunOperationResult.Ok(choice.ResultText);
    }

    private ShopState GenerateShopState(
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool)
    {
        var rng = new DeterministicRng(DeriveStepSeed(0x13198A2E03707344UL));
        double shopDiscount = GetTotalShopDiscount(relicPool);
        double priceMultiplier = BreachDepthModifiers.ForDepth(BreachDepth).ShopPriceMultiplier;

        List<ShopCardOffer> cardOffers = GenerateShopCardOffers(cardPool, rng, shopDiscount, priceMultiplier);

        List<RelicDefinition> chosenRelics = PickUnownedRelics(relicPool, count: 2, rng, preferRare: ActNumber >= 2);
        var relicOffers = new List<ShopRelicOffer>(chosenRelics.Count);
        for (int i = 0; i < chosenRelics.Count; i++)
        {
            relicOffers.Add(CreateShopRelicOffer(i, chosenRelics[i], rng, shopDiscount, priceMultiplier));
        }

        List<ShopItemOffer> itemOffers = PickShopItemOffers(itemPool, rng, shopDiscount, priceMultiplier, ActNumber);

        return new ShopState(
            Cards: cardOffers,
            Relics: relicOffers,
            CardRemovalPrice: ApplyShopPrice(DefaultShopCardRemovalPrice, shopDiscount, priceMultiplier),
            CardRemovalUsed: false,
            Items: itemOffers,
            RerollPrice: ApplyShopPrice(DefaultShopRerollBasePrice, shopDiscount, priceMultiplier),
            RerollCount: 0);
    }

    private List<ShopCardOffer> GenerateShopCardOffers(
        IReadOnlyList<CardDefinition> cardPool,
        DeterministicRng rng,
        double shopDiscount,
        double priceMultiplier)
    {
        if (cardPool.Count == 0)
        {
            return [];
        }

        var distinctCards = new List<CardDefinition>(cardPool.Count);
        var seenCardIds = new HashSet<CardDefId>();
        for (int i = 0; i < cardPool.Count; i++)
        {
            if (seenCardIds.Add(cardPool[i].Id))
            {
                distinctCards.Add(cardPool[i]);
            }
        }

        int targetCount = Math.Min(6, distinctCards.Count);
        var slots = new (CardDefinition Card, bool IsExotic)?[targetCount];
        var pickedIds = new HashSet<CardDefId>();

        var factionUnits = new List<CardDefinition>();
        var factionOrders = new List<CardDefinition>();
        var factionSupport = new List<CardDefinition>();
        var factionNonStarter = new List<CardDefinition>();
        var exoticNonStarter = new List<CardDefinition>();
        var allNonStarter = new List<CardDefinition>();

        for (int i = 0; i < distinctCards.Count; i++)
        {
            CardDefinition card = distinctCards[i];
            if (card.Rarity == CardRarity.Starter)
            {
                continue;
            }

            allNonStarter.Add(card);
            if (IsFactionCompatible(card.FactionTag))
            {
                factionNonStarter.Add(card);
                switch (card.CardType)
                {
                    case CardType.Unit:
                        factionUnits.Add(card);
                        break;
                    case CardType.Order:
                        factionOrders.Add(card);
                        break;
                    case CardType.Banner:
                    case CardType.Augment:
                        factionSupport.Add(card);
                        break;
                }
            }
            else if (!string.IsNullOrWhiteSpace(card.FactionTag))
            {
                exoticNonStarter.Add(card);
            }
        }

        // Shops use Act-scaled rarity odds without modifying the combat rare pity timer (StS standard).
        MapNodeType rarityProfile = ActNumber >= 2 ? MapNodeType.Elite : MapNodeType.Skirmish;

        // Pass 1: Curated slot roles (2 Units, 2 Orders, 1 Banner/Augment, 1 Cross-Faction Exotic).
        for (int i = 0; i < targetCount; i++)
        {
            (List<CardDefinition> pool, bool isExotic) = i switch
            {
                0 or 1 => (factionUnits, false),
                2 or 3 => (factionOrders, false),
                4 => (factionSupport, false),
                _ => (exoticNonStarter, true)
            };

            CardDefinition? picked = PickShopCardFromCandidates(pool, pickedIds, rarityProfile, rng);
            if (picked is not null)
            {
                slots[i] = (picked, isExotic);
                pickedIds.Add(picked.Id);
            }
        }

        // Pass 2: Graceful fallback for sparse or synthetic pools while keeping distinct offers.
        for (int i = 0; i < targetCount; i++)
        {
            if (slots[i].HasValue)
            {
                continue;
            }

            CardDefinition? fallback =
                PickShopCardFromCandidates(factionNonStarter, pickedIds, rarityProfile, rng) ??
                PickShopCardFromCandidates(allNonStarter, pickedIds, rarityProfile, rng) ??
                PickShopCardFromCandidates(distinctCards, pickedIds, rarityProfile, rng);

            if (fallback is not null)
            {
                slots[i] = (fallback, false);
                pickedIds.Add(fallback.Id);
            }
        }

        double preUpgradeChance = ActNumber switch
        {
            1 => 0.0,
            2 => 0.25,
            _ => 0.45
        };

        var cardOffers = new List<ShopCardOffer>(targetCount);
        for (int i = 0; i < targetCount; i++)
        {
            if (!slots[i].HasValue)
            {
                continue;
            }

            (CardDefinition card, bool isExotic) = slots[i]!.Value;
            int basePrice = card.Rarity switch
            {
                CardRarity.Heroic => 95 + rng.NextInt(26), // 95..120
                CardRarity.Rare => 70 + rng.NextInt(26),   // 70..95
                _ => 45 + rng.NextInt(21)                  // 45..65
            };

            int upgradeLevel = preUpgradeChance > 0.0 && rng.NextDouble() < preUpgradeChance ? 1 : 0;
            if (upgradeLevel > 0)
            {
                basePrice = (int)Math.Round(basePrice * 1.20);
            }

            cardOffers.Add(new ShopCardOffer(
                OfferIndex: cardOffers.Count,
                CardDefId: card.Id,
                Price: ApplyShopPrice(basePrice, shopDiscount, priceMultiplier),
                IsPurchased: false,
                IsExotic: isExotic,
                UpgradeLevel: upgradeLevel));
        }

        if (cardOffers.Count > 0)
        {
            RecordOfferedCards(cardOffers.Select(static o => o.CardDefId));
        }

        return cardOffers;
    }

    private CardDefinition? PickShopCardFromCandidates(
        List<CardDefinition> pool,
        HashSet<CardDefId> pickedIds,
        MapNodeType rarityProfile,
        DeterministicRng rng)
    {
        if (pool.Count == 0)
        {
            return null;
        }

        var available = new List<CardDefinition>(pool.Count);
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pickedIds.Contains(pool[i].Id))
            {
                available.Add(pool[i]);
            }
        }

        if (available.Count == 0)
        {
            return null;
        }

        CardRarity targetRarity = RollTargetRarity(rarityProfile, isGuaranteedHeroic: false, rng);
        List<CardDefinition> bucket = CollectRarityBucketWithFallback(available, targetRarity);
        return PickFactionWeightedFromBucket(bucket, rng);
    }

    private static ShopRelicOffer CreateShopRelicOffer(
        int offerIndex,
        RelicDefinition relic,
        DeterministicRng rng,
        double shopDiscount,
        double priceMultiplier)
    {
        int basePrice = relic.Rarity is RelicRarity.Rare or RelicRarity.Boss
            ? 150 + rng.NextInt(31) // 150..180
            : 120 + rng.NextInt(26); // 120..145
        return new ShopRelicOffer(
            offerIndex,
            relic.Id,
            ApplyShopPrice(basePrice, shopDiscount, priceMultiplier),
            IsPurchased: false);
    }

    private List<ShopRelicOffer> RefreshShopRelicOffers(
        IReadOnlyList<ShopRelicOffer> existingRelics,
        IReadOnlyList<RelicDefinition> relicPool,
        DeterministicRng rng,
        double shopDiscount,
        double priceMultiplier)
    {
        if (existingRelics.Count == 0)
        {
            return [];
        }

        var previousUnpurchasedIds = new HashSet<RelicDefId>();
        int unpurchasedNeeded = 0;
        for (int i = 0; i < existingRelics.Count; i++)
        {
            if (!existingRelics[i].IsPurchased)
            {
                unpurchasedNeeded++;
                previousUnpurchasedIds.Add(existingRelics[i].RelicDefId);
            }
        }

        if (unpurchasedNeeded == 0)
        {
            return [.. existingRelics];
        }

        List<RelicDefinition> freshRelics = PickUnownedRelics(
            relicPool,
            count: unpurchasedNeeded,
            rng,
            preferRare: ActNumber >= 2,
            excludeIds: previousUnpurchasedIds);

        if (freshRelics.Count < unpurchasedNeeded)
        {
            var alreadyFresh = new HashSet<RelicDefId>();
            for (int i = 0; i < freshRelics.Count; i++)
            {
                alreadyFresh.Add(freshRelics[i].Id);
            }

            List<RelicDefinition> fallbackRelics = PickUnownedRelics(
                relicPool,
                count: unpurchasedNeeded - freshRelics.Count,
                rng,
                preferRare: ActNumber >= 2,
                excludeIds: alreadyFresh);
            freshRelics.AddRange(fallbackRelics);
        }

        var updatedOffers = new List<ShopRelicOffer>(existingRelics.Count);
        int freshIndex = 0;
        for (int i = 0; i < existingRelics.Count; i++)
        {
            ShopRelicOffer existing = existingRelics[i];
            if (existing.IsPurchased || freshIndex >= freshRelics.Count)
            {
                updatedOffers.Add(existing);
            }
            else
            {
                updatedOffers.Add(CreateShopRelicOffer(
                    existing.OfferIndex,
                    freshRelics[freshIndex++],
                    rng,
                    shopDiscount,
                    priceMultiplier));
            }
        }

        return updatedOffers;
    }

    private VaultCacheState GenerateVaultCache(
        IReadOnlyList<RelicDefinition> relicPool,
        IReadOnlyList<ItemDefinition>? itemPool)
    {
        var rng = new DeterministicRng(DeriveStepSeed(0xBB67AE8584CAA73BUL));
        ItemDefId? offeredItem = itemPool is { Count: > 0 }
            ? PickWeightedItem(itemPool, rng, preferHighRarity: true, actNumber: ActNumber, boostMythic: ActNumber >= 2)
            : null;
        List<RelicDefinition> relics = PickUnownedRelics(relicPool, count: 1, rng, preferRare: ActNumber >= 2);
        RelicDefId? offeredRelic = relics.Count > 0 ? relics[0].Id : null;
        int salvageOffer = 75 + ((ActNumber - 1) * 30);

        return new VaultCacheState(offeredItem, offeredRelic, salvageOffer);
    }

    private ArmoryRelayState GenerateArmoryRelay(
        IReadOnlyList<CardDefinition> cardPool,
        IReadOnlyList<ItemDefinition>? itemPool)
    {
        var rng = new DeterministicRng(DeriveStepSeed(0x3C6EF372FE94F82BUL));

        var gearChoices = new List<ItemDefId>(2);
        if (itemPool is { Count: > 0 })
        {
            var remainingItems = new List<ItemDefinition>(itemPool);
            int targetGear = Math.Min(2, remainingItems.Count);
            for (int i = 0; i < targetGear && remainingItems.Count > 0; i++)
            {
                ItemDefId picked = PickWeightedItem(remainingItems, rng, preferHighRarity: true, actNumber: ActNumber, boostMythic: ActNumber >= 3);
                gearChoices.Add(picked);
                remainingItems.RemoveAll(item => item.Id == picked);
            }
        }

        List<CardDefinition> highTierCards = PickScaledRewardCards(
            cardPool,
            count: 3,
            nodeType: MapNodeType.Elite,
            modifier: ActNumber >= 2 ? SectorModifier.Overclocked : SectorModifier.None,
            rng: rng,
            updatePity: false);
        var cardIds = new CardDefId[highTierCards.Count];
        for (int i = 0; i < highTierCards.Count; i++)
        {
            cardIds[i] = highTierCards[i].Id;
        }

        int upgradeLevel = ActNumber >= 2 ? 1 : 0;
        return new ArmoryRelayState(gearChoices, cardIds, upgradeLevel);
    }

    private static int ApplySectorSalvageBonus(int baseSalvage, SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => (int)Math.Round(baseSalvage * 1.50),
        SectorModifier.ReinforcedPerimeter => (int)Math.Round(baseSalvage * 1.25),
        SectorModifier.GravityWell => (int)Math.Round(baseSalvage * 1.20),
        SectorModifier.IonStorm => (int)Math.Round(baseSalvage * 1.15),
        SectorModifier.BountySignal => baseSalvage + 45,
        _ => baseSalvage
    };

    private double GetRewardPreUpgradeChance(SectorModifier modifier)
    {
        if (modifier == SectorModifier.FluxSurge)
        {
            return 1.0;
        }

        return ActNumber switch
        {
            1 => 0.0,
            2 => 0.25,
            _ => 0.50
        };
    }

    private double GetTotalShopDiscount(IReadOnlyList<RelicDefinition>? relicPool)
    {
        if (relicPool is null || relicPool.Count == 0 || _relics.Count == 0)
        {
            return 0.0;
        }

        double totalDiscount = 0.0;
        for (int i = 0; i < _relics.Count; i++)
        {
            RelicDefId ownedId = _relics[i];
            for (int j = 0; j < relicPool.Count; j++)
            {
                if (relicPool[j].Id == ownedId)
                {
                    totalDiscount += relicPool[j].Modifiers?.ShopDiscountPercent ?? 0.0;
                    break;
                }
            }
        }

        return Math.Clamp(totalDiscount, 0.0, 0.5);
    }

    private static int ApplyShopPrice(int basePrice, double shopDiscount, double priceMultiplier) =>
        (int)Math.Max(10, Math.Round(basePrice * priceMultiplier * (1.0 - shopDiscount)));

    private static List<ShopItemOffer> PickShopItemOffers(
        IReadOnlyList<ItemDefinition>? itemPool,
        DeterministicRng rng,
        double shopDiscount,
        double priceMultiplier,
        int actNumber)
    {
        if (itemPool is null || itemPool.Count == 0)
        {
            return [];
        }

        var distinctItems = new List<ItemDefinition>(itemPool.Count);
        var seenIds = new HashSet<ItemDefId>();
        for (int i = 0; i < itemPool.Count; i++)
        {
            if (seenIds.Add(itemPool[i].Id))
            {
                distinctItems.Add(itemPool[i]);
            }
        }

        int desiredCount = actNumber >= 2 ? 3 : 2;
        int offerCount = Math.Min(desiredCount, distinctItems.Count);
        var offers = new List<ShopItemOffer>(offerCount);

        for (int i = 0; i < offerCount && distinctItems.Count > 0; i++)
        {
            ItemDefId pickedId = PickWeightedItem(distinctItems, rng, preferHighRarity: actNumber >= 2, actNumber: actNumber, boostMythic: false);
            int idx = distinctItems.FindIndex(it => it.Id == pickedId);
            if (idx < 0)
            {
                break;
            }

            ItemDefinition item = distinctItems[idx];
            distinctItems.RemoveAt(idx);

            int basePrice = item.Rarity switch
            {
                ItemRarity.Mythic => 125 + rng.NextInt(31), // 125..155
                ItemRarity.Rare => 85 + rng.NextInt(26),    // 85..110
                _ => 55 + rng.NextInt(21)                   // 55..75
            };
            offers.Add(new ShopItemOffer(i, item.Id, ApplyShopPrice(basePrice, shopDiscount, priceMultiplier), IsPurchased: false));
        }

        return offers;
    }

    private static ItemDefId PickWeightedItem(
        IReadOnlyList<ItemDefinition> itemPool,
        DeterministicRng rng,
        bool preferHighRarity,
        int actNumber = 1,
        bool boostMythic = false)
    {
        List<ItemDefinition> candidates;
        if (!preferHighRarity && actNumber <= 1)
        {
            candidates = new List<ItemDefinition>(itemPool.Count);
            for (int i = 0; i < itemPool.Count; i++)
            {
                if (itemPool[i].Rarity is ItemRarity.Common or ItemRarity.Rare)
                {
                    candidates.Add(itemPool[i]);
                }
            }

            if (candidates.Count == 0)
            {
                candidates.AddRange(itemPool);
            }
        }
        else
        {
            candidates = [.. itemPool];
        }

        int totalWeight = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            totalWeight += GetItemRewardWeight(candidates[i], preferHighRarity, actNumber, boostMythic);
        }

        int roll = rng.NextInt(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            cumulative += GetItemRewardWeight(candidates[i], preferHighRarity, actNumber, boostMythic);
            if (roll < cumulative)
            {
                return candidates[i].Id;
            }
        }

        return candidates[^1].Id;
    }

    private static int GetItemRewardWeight(ItemDefinition item, bool preferHighRarity, int actNumber, bool boostMythic)
    {
        int clampedAct = Math.Max(1, actNumber);
        int mythicBonus = boostMythic ? 4 : 0;

        if (preferHighRarity)
        {
            return clampedAct switch
            {
                1 => item.Rarity switch
                {
                    ItemRarity.Mythic => 3 + mythicBonus,
                    ItemRarity.Rare => 5,
                    _ => 1
                },
                2 => item.Rarity switch
                {
                    ItemRarity.Mythic => 5 + mythicBonus,
                    ItemRarity.Rare => 5,
                    _ => 1
                },
                _ => item.Rarity switch
                {
                    ItemRarity.Mythic => 7 + mythicBonus,
                    ItemRarity.Rare => 4,
                    _ => 1
                }
            };
        }

        return clampedAct switch
        {
            1 => item.Rarity switch
            {
                ItemRarity.Common => 6,
                ItemRarity.Rare => 3,
                _ => 1
            },
            2 => item.Rarity switch
            {
                ItemRarity.Common => 3,
                ItemRarity.Rare => 5,
                _ => 2
            },
            _ => item.Rarity switch
            {
                ItemRarity.Common => 1,
                ItemRarity.Rare => 5,
                _ => 4
            }
        };
    }

    private List<CardDefinition> PickScaledRewardCards(
        IReadOnlyList<CardDefinition> cardPool,
        int count,
        MapNodeType nodeType,
        SectorModifier modifier,
        DeterministicRng rng,
        bool updatePity,
        bool preferTypeDiversity = true,
        bool recordRecency = true)
    {
        if (cardPool.Count == 0 || count <= 0)
        {
            return [];
        }

        var candidates = new List<CardDefinition>();
        for (int i = 0; i < cardPool.Count; i++)
        {
            CardDefinition card = cardPool[i];
            if (card.Rarity != CardRarity.Starter && IsFactionCompatible(card.FactionTag))
            {
                candidates.Add(card);
            }
        }

        if (candidates.Count < count)
        {
            AddMissingCandidates(candidates, cardPool, static c => c.Rarity != CardRarity.Starter);
        }

        if (candidates.Count == 0)
        {
            AddMissingCandidates(candidates, cardPool, static _ => true);
        }

        int pickCount = Math.Min(count, candidates.Count);
        var picked = new List<CardDefinition>(pickCount);
        bool guaranteeHeroicFirst = modifier == SectorModifier.Overclocked;

        for (int k = 0; k < pickCount && candidates.Count > 0; k++)
        {
            bool isGuaranteedHeroic = k == 0 &&
                                      guaranteeHeroicFirst &&
                                      candidates.Any(static c => c.Rarity == CardRarity.Heroic);
            CardRarity targetRarity = RollTargetRarity(nodeType, isGuaranteedHeroic, rng);

            List<CardDefinition> bucket = CollectRarityBucketWithFallback(candidates, targetRarity);
            if (preferTypeDiversity && count >= 3 && picked.Count >= 2 && AllSameCardType(picked))
            {
                CardType repeatedType = picked[0].CardType;
                List<CardDefinition> diverseBucket = FilterExcludingCardType(bucket, repeatedType);
                if (diverseBucket.Count > 0)
                {
                    bucket = diverseBucket;
                }
                else
                {
                    List<CardDefinition> diversePool = FilterExcludingCardType(candidates, repeatedType);
                    if (diversePool.Count > 0)
                    {
                        bucket = CollectRarityBucketWithFallback(diversePool, targetRarity);
                    }
                }
            }

            CardDefinition chosen = PickFactionWeightedFromBucket(bucket, rng);
            picked.Add(chosen);
            candidates.Remove(chosen);

            if (updatePity)
            {
                if (chosen.Rarity == CardRarity.Heroic)
                {
                    RarePityOffset = InitialRarePityOffset;
                }
                else
                {
                    RarePityOffset = Math.Min(MaxRarePityOffset, RarePityOffset + 2);
                }
            }
        }

        if (recordRecency && picked.Count > 0)
        {
            RecordOfferedCards(picked.Select(static c => c.Id));
        }

        return picked;
    }

    private CardRarity RollTargetRarity(
        MapNodeType nodeType,
        bool isGuaranteedHeroic,
        DeterministicRng rng)
    {
        if (isGuaranteedHeroic)
        {
            return CardRarity.Heroic;
        }

        int baseHeroicChance = ActNumber switch
        {
            1 => 3,
            2 => 10,
            _ => 20
        };
        int baseRareChance = ActNumber switch
        {
            1 => 25,
            2 => 38,
            _ => 46
        };

        if (nodeType == MapNodeType.Elite)
        {
            baseHeroicChance += 8;
            baseRareChance += 12;
        }

        int effectiveHeroic = Math.Clamp(baseHeroicChance + RarePityOffset, 1, 65);
        int pityRareLift = RarePityOffset > 0 ? RarePityOffset / 2 : 0;
        int effectiveRare = Math.Clamp(baseRareChance + pityRareLift, 10, 95 - effectiveHeroic);
        int roll = rng.NextInt(100);

        if (roll < effectiveHeroic)
        {
            return CardRarity.Heroic;
        }

        return roll < effectiveHeroic + effectiveRare
            ? CardRarity.Rare
            : CardRarity.Common;
    }

    private static bool AllSameCardType(List<CardDefinition> cards)
    {
        if (cards.Count < 2)
        {
            return false;
        }

        CardType firstType = cards[0].CardType;
        for (int i = 1; i < cards.Count; i++)
        {
            if (cards[i].CardType != firstType)
            {
                return false;
            }
        }

        return true;
    }

    private static List<CardDefinition> FilterExcludingCardType(List<CardDefinition> source, CardType excludedType)
    {
        var filtered = new List<CardDefinition>(source.Count);
        for (int i = 0; i < source.Count; i++)
        {
            if (source[i].CardType != excludedType)
            {
                filtered.Add(source[i]);
            }
        }

        return filtered;
    }

    private void RecordOfferedCards(IEnumerable<CardDefId> cardIds)
    {
        foreach (CardDefId cardId in cardIds)
        {
            _recentlyOfferedCardIds.Remove(cardId);
            _recentlyOfferedCardIds.Add(cardId);
        }

        if (_recentlyOfferedCardIds.Count > MaxRecentOfferedCards)
        {
            _recentlyOfferedCardIds.RemoveRange(0, _recentlyOfferedCardIds.Count - MaxRecentOfferedCards);
        }
    }

    private static List<CardDefinition> CollectRarityBucketWithFallback(
        List<CardDefinition> candidates,
        CardRarity desiredRarity)
    {
        var bucket = new List<CardDefinition>(candidates.Count);
        for (int i = 0; i < candidates.Count; i++)
        {
            if (candidates[i].Rarity == desiredRarity)
            {
                bucket.Add(candidates[i]);
            }
        }

        if (bucket.Count > 0)
        {
            return bucket;
        }

        // Graceful fallback downward: Heroic -> Rare -> Common -> any remaining.
        CardRarity fallback = desiredRarity == CardRarity.Heroic
            ? CardRarity.Rare
            : CardRarity.Common;
        for (int i = 0; i < candidates.Count; i++)
        {
            if (candidates[i].Rarity == fallback)
            {
                bucket.Add(candidates[i]);
            }
        }

        return bucket.Count > 0 ? bucket : candidates;
    }

    private CardDefinition PickFactionWeightedFromBucket(List<CardDefinition> bucket, DeterministicRng rng)
    {
        int totalWeight = 0;
        for (int i = 0; i < bucket.Count; i++)
        {
            totalWeight += GetCardOfferWeight(bucket[i]);
        }

        int roll = rng.NextInt(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < bucket.Count; i++)
        {
            cumulative += GetCardOfferWeight(bucket[i]);
            if (roll < cumulative)
            {
                return bucket[i];
            }
        }

        return bucket[^1];
    }

    private int GetCardOfferWeight(CardDefinition card)
    {
        int baseWeight = GetCardFactionWeight(card);
        int recencyMultiplier = _recentlyOfferedCardIds.Contains(card.Id) ? 1 : 5;
        return baseWeight * recencyMultiplier;
    }

    private int GetCardFactionWeight(CardDefinition card) =>
        string.Equals(card.FactionTag, Commander.FactionTag, StringComparison.OrdinalIgnoreCase)
            ? 3
            : string.Equals(card.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase)
                ? 2
                : 1;

    private List<CardDefinition> PickFactionWeightedCards(
        IReadOnlyList<CardDefinition> cardPool,
        int count,
        DeterministicRng rng) =>
        PickScaledRewardCards(cardPool, count, MapNodeType.Skirmish, SectorModifier.None, rng, updatePity: false);

    private List<RelicDefinition> PickUnownedRelics(
        IReadOnlyList<RelicDefinition> relicPool,
        int count,
        DeterministicRng rng,
        bool preferRare = false,
        HashSet<RelicDefId>? excludeIds = null)
    {
        if (relicPool.Count == 0 || count <= 0)
        {
            return [];
        }

        var owned = new HashSet<RelicDefId>(_relics);
        if (excludeIds is not null)
        {
            owned.UnionWith(excludeIds);
        }
        var candidates = new List<RelicDefinition>();

        for (int i = 0; i < relicPool.Count; i++)
        {
            RelicDefinition relic = relicPool[i];
            if (!owned.Contains(relic.Id) &&
                relic.Rarity is not (RelicRarity.Starter or RelicRarity.Boss) &&
                IsFactionCompatible(relic.FactionTag))
            {
                candidates.Add(relic);
            }
        }

        if (candidates.Count < count)
        {
            for (int i = 0; i < relicPool.Count; i++)
            {
                RelicDefinition relic = relicPool[i];
                if (!owned.Contains(relic.Id) &&
                    relic.Rarity != RelicRarity.Starter &&
                    !ContainsRelicId(candidates, relic.Id))
                {
                    candidates.Add(relic);
                }
            }
        }

        if (candidates.Count < count)
        {
            for (int i = 0; i < relicPool.Count; i++)
            {
                RelicDefinition relic = relicPool[i];
                if (!owned.Contains(relic.Id) && !ContainsRelicId(candidates, relic.Id))
                {
                    candidates.Add(relic);
                }
            }
        }

        if (preferRare)
        {
            var picked = new List<RelicDefinition>(Math.Min(count, candidates.Count));
            int toPick = Math.Min(count, candidates.Count);
            for (int k = 0; k < toPick && candidates.Count > 0; k++)
            {
                int totalW = 0;
                for (int i = 0; i < candidates.Count; i++)
                {
                    totalW += candidates[i].Rarity == RelicRarity.Rare ? 3 : 1;
                }

                int roll = rng.NextInt(totalW);
                int cum = 0;
                int idx = candidates.Count - 1;
                for (int i = 0; i < candidates.Count; i++)
                {
                    cum += candidates[i].Rarity == RelicRarity.Rare ? 3 : 1;
                    if (roll < cum)
                    {
                        idx = i;
                        break;
                    }
                }

                picked.Add(candidates[idx]);
                candidates.RemoveAt(idx);
            }

            return picked;
        }

        rng.Shuffle(candidates);
        int pickCount = Math.Min(count, candidates.Count);
        return candidates.GetRange(0, pickCount);
    }

    private RelicDefId[] PickBossTransitionRelics(
        IReadOnlyList<RelicDefinition> relicPool,
        int count,
        DeterministicRng rng)
    {
        if (relicPool.Count == 0 || count <= 0)
        {
            return [];
        }

        var owned = new HashSet<RelicDefId>(_relics);
        var chosen = new List<RelicDefinition>(count);

        AppendRelicTier(relicPool, owned, chosen, count, rng, static r => r.Rarity == RelicRarity.Boss);
        AppendRelicTier(relicPool, owned, chosen, count, rng, static r => r.Rarity == RelicRarity.Rare);
        AppendRelicTier(relicPool, owned, chosen, count, rng, static r => r.Rarity != RelicRarity.Starter);

        var ids = new RelicDefId[chosen.Count];
        for (int i = 0; i < chosen.Count; i++)
        {
            ids[i] = chosen[i].Id;
        }

        return ids;
    }

    private static void AppendRelicTier(
        IReadOnlyList<RelicDefinition> relicPool,
        HashSet<RelicDefId> owned,
        List<RelicDefinition> chosen,
        int targetCount,
        DeterministicRng rng,
        Func<RelicDefinition, bool> predicate)
    {
        if (chosen.Count >= targetCount)
        {
            return;
        }

        var tierCandidates = new List<RelicDefinition>();
        for (int i = 0; i < relicPool.Count; i++)
        {
            RelicDefinition relic = relicPool[i];
            if (!owned.Contains(relic.Id) &&
                !ContainsRelicId(chosen, relic.Id) &&
                !ContainsRelicId(tierCandidates, relic.Id) &&
                predicate(relic))
            {
                tierCandidates.Add(relic);
            }
        }

        if (tierCandidates.Count == 0)
        {
            return;
        }

        rng.Shuffle(tierCandidates);
        int needed = targetCount - chosen.Count;
        int take = Math.Min(needed, tierCandidates.Count);
        for (int i = 0; i < take; i++)
        {
            chosen.Add(tierCandidates[i]);
        }
    }

    private void UpgradeRandomUnupgradedCard(DeterministicRng rng)
    {
        var unupgradedIndices = new List<int>();
        for (int i = 0; i < _deck.Count; i++)
        {
            if (_deck[i].UpgradeLevel == 0)
            {
                unupgradedIndices.Add(i);
            }
        }

        if (unupgradedIndices.Count == 0)
        {
            return;
        }

        int deckIndex = unupgradedIndices[rng.NextInt(unupgradedIndices.Count)];
        _deck[deckIndex] = _deck[deckIndex] with { UpgradeLevel = 1 };
    }

    private void ReturnEquippedItemsToStash(RunCardEntry entry)
    {
        if (entry.EquippedItemIds is { Count: > 0 })
        {
            _itemStash.AddRange(entry.EquippedItemIds);
        }
    }

    private bool IsFactionCompatible(string factionTag)
    {
        return string.Equals(factionTag, Commander.FactionTag, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(factionTag, "neutral", StringComparison.OrdinalIgnoreCase);
    }

    private void AddRelicIfUnowned(RelicDefId relicId)
    {
        if (!_relics.Contains(relicId))
        {
            _relics.Add(relicId);
        }
    }

    private int FindDeckCardIndex(int runCardId)
    {
        for (int i = 0; i < _deck.Count; i++)
        {
            if (_deck[i].RunCardId == runCardId)
            {
                return i;
            }
        }

        return -1;
    }

    private static int FindOfferIndex<T>(IReadOnlyList<T> offers, int offerIndex, Func<T, int> selector)
    {
        for (int i = 0; i < offers.Count; i++)
        {
            if (selector(offers[i]) == offerIndex)
            {
                return i;
            }
        }

        return -1;
    }

    private static void AddMissingCandidates(
        List<CardDefinition> target,
        IReadOnlyList<CardDefinition> source,
        Func<CardDefinition, bool> predicate)
    {
        for (int i = 0; i < source.Count; i++)
        {
            CardDefinition candidate = source[i];
            if (!predicate(candidate))
            {
                continue;
            }

            bool exists = false;
            for (int j = 0; j < target.Count; j++)
            {
                if (target[j].Id == candidate.Id)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                target.Add(candidate);
            }
        }
    }

    private static bool ContainsRelicId(List<RelicDefinition> relics, RelicDefId id)
    {
        for (int i = 0; i < relics.Count; i++)
        {
            if (relics[i].Id == id)
            {
                return true;
            }
        }

        return false;
    }

    private static CosmeticDefId? PickBonusCosmetic(
        IReadOnlyList<HeroCosmeticDefinition>? cosmeticPool,
        IReadOnlySet<CosmeticDefId>? ownedCosmeticIds,
        DeterministicRng rng,
        bool preferMythic,
        bool isBoss)
    {
        if (cosmeticPool is null || cosmeticPool.Count == 0)
        {
            return null;
        }

        var unowned = new List<HeroCosmeticDefinition>();
        for (int i = 0; i < cosmeticPool.Count; i++)
        {
            HeroCosmeticDefinition c = cosmeticPool[i];
            if (ownedCosmeticIds is null || !ownedCosmeticIds.Contains(c.Id))
            {
                unowned.Add(c);
            }
        }

        if (unowned.Count == 0)
        {
            return null;
        }

        int totalWeight = 0;
        for (int i = 0; i < unowned.Count; i++)
        {
            totalWeight += GetCosmeticDropWeight(unowned[i].Rarity, preferMythic, isBoss);
        }

        int roll = rng.NextInt(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < unowned.Count; i++)
        {
            cumulative += GetCosmeticDropWeight(unowned[i].Rarity, preferMythic, isBoss);
            if (roll < cumulative)
            {
                return unowned[i].Id;
            }
        }

        return unowned[^1].Id;
    }

    private static int GetCosmeticDropWeight(CosmeticRarity rarity, bool preferMythic, bool isBoss)
    {
        if (preferMythic)
        {
            return rarity switch
            {
                CosmeticRarity.Mythic => isBoss ? 8 : 5,
                CosmeticRarity.Rare => 4,
                _ => 1
            };
        }

        if (isBoss)
        {
            return rarity switch
            {
                CosmeticRarity.Mythic => 4,
                CosmeticRarity.Rare => 5,
                _ => 2
            };
        }

        return rarity switch
        {
            CosmeticRarity.Mythic => 2,
            CosmeticRarity.Rare => 4,
            _ => 5
        };
    }
}
