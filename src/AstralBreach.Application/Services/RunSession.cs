using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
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
    private readonly IRunRepository _repository;
    private readonly List<CardDefinition> _cardPool;
    private readonly List<RelicDefinition> _relicPool;
    private readonly List<ItemDefinition> _itemPool;
    private readonly List<HeroCosmeticDefinition> _cosmeticPool;

    private RunSession(
        RunAggregate run,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IActMapGenerator mapGenerator,
        IRunRepository repository)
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

    private RunAggregate Run { get; }
    public BattleSession? ActiveBattle { get; private set; }
    public IContentCatalog Catalog { get; }

    public static RunSession StartNewRun(NewRunRequest request, IContentCatalog catalog, BattleFactory battleFactory, IRunRepository repository) =>
        StartNewRun(request, catalog, battleFactory, repository, new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()));

    /// <summary>Starts a run whose acts come from <paramref name="mapGenerator"/>, so tests can pin the map.</summary>
    internal static RunSession StartNewRun(
        NewRunRequest request,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        IActMapGenerator mapGenerator)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(battleFactory);
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(mapGenerator);

        CommanderDefinition commander = catalog.GetCommander(request.CommanderId);
        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);

        ActMap map = GenerateActMap(mapGenerator, actNumber: 1, request.Seed, catalog);

        RunAggregate run = RunAggregate.StartNew(
            commander,
            commanderUnit,
            request.Mode,
            request.Seed,
            map,
            itemPool: [.. catalog.Items.Values],
            breachDepth: request.BreachDepth);

        var session = new RunSession(run, catalog, battleFactory, mapGenerator, repository);
        session.Save();
        return session;
    }

    /// <summary>
    /// Rebuilds a session from a save, starting the battle when it was saved mid-battle, exactly as
    /// <see cref="SavedRunResumer"/> both inspects and resumes it.
    /// </summary>
    /// <exception cref="UnreachableStateException">The save holds a state no run can reach.</exception>
    /// <exception cref="UnknownContentException">The save refers to content <paramref name="catalog"/> doesn't define.</exception>
    internal static RunSession Restore(
        SavedRun savedRun,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IActMapGenerator mapGenerator,
        IRunRepository repository)
    {
        RunAggregate run = RunAggregate.FromMemento(savedRun.Memento, savedRun.Map, catalog);
        var session = new RunSession(run, catalog, battleFactory, mapGenerator, repository);
        if (run.Phase == RunPhase.InBattle)
        {
            session.CreateBattleForCurrentNode();
        }

        return session;
    }

    public RunSnapshot GetSnapshot() => RunSnapshotBuilder.Build(Run, Catalog);

    public RunOperationResult SetMode(BattleModeKind mode)
    {
        RunOperationResult result = new(Run.SetMode(mode));
        if (!result.Succeeded)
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
        RunOperationResult result = new(Run.SelectNode(nodeId, _cardPool, _relicPool, _itemPool));
        if (!result.Succeeded)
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

    /// <summary>Settles the finished battle into the run and rolls its spoils.</summary>
    /// <param name="ownedCosmeticIds">The cosmetics the player already owns; the spoils never drop one of them.</param>
    public RunOperationResult CompleteActiveBattle(IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        if (ActiveBattle is null)
        {
            return new RunOperationResult(RunOperationError.NoActiveBattle);
        }

        BattleSnapshot battleEnd = ActiveBattle.GetSnapshot();
        if (battleEnd.Flow.Outcome == BattleOutcome.InProgress)
        {
            return new RunOperationResult(RunOperationError.BattleStillInProgress);
        }

        RunOperationResult result = new(Run.CompleteBattle(
            battleEnd.Flow.Outcome,
            battleEnd.Commander.CurrentHp,
            _cardPool,
            _relicPool,
            _itemPool,
            _cosmeticPool,
            ownedCosmeticIds));
        if (!result.Succeeded)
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
            return new RunOperationResult(RunOperationError.WrongPhase);
        }

        if (Run.ActNumber >= RunAggregate.TotalActs)
        {
            return new RunOperationResult(RunOperationError.InvalidNextAct);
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
            return new RunOperationResult(RunOperationError.UnknownEnchantment);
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
            return new RunOperationResult(RunOperationError.UnknownItem);
        }

        return ExecuteAndPersist(() => Run.EquipItemOnCard(runCardId, itemId, Catalog.Cards));
    }

    public RunOperationResult UnequipItemFromCard(int runCardId, ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.UnequipItemFromCard(runCardId, itemId));

    public RunOperationResult EquipItemOnCommander(ItemDefId itemId)
    {
        if (!Catalog.Items.ContainsKey(itemId))
        {
            return new RunOperationResult(RunOperationError.UnknownItem);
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
            return new RunOperationResult(RunOperationError.WrongPhase);
        }

        if (!Catalog.AnomalyEvents.TryGetValue(Run.ActiveEventId.Value, out AnomalyEventDefinition? evt))
        {
            return new RunOperationResult(RunOperationError.UnknownAnomalyEvent);
        }

        return ExecuteAndPersist(() => Run.ResolveAnomalyChoice(choiceIndex, evt, _cardPool, _relicPool, _itemPool));
    }

    public void Save()
    {
        if (Run.Phase is RunPhase.Victory or RunPhase.Defeat)
        {
            _repository.DeleteSave();
            return;
        }

        _repository.Save(ToSavedRun());
    }

    /// <summary>The run as a save holds it, whatever its phase; <see cref="Save"/> writes it only while the run goes on.</summary>
    private SavedRun ToSavedRun() => new(Run.ToMemento(), Run.Map);

    private RunOperationResult ExecuteAndPersist(Func<RunOperationError> action)
    {
        RunOperationResult result = new(action());
        if (result.Succeeded)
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

        var config = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(
                currentNode.EncounterId.Value,
                Run.ActNumber,
                currentNode.Floor,
                Run.BreachDepth,
                currentNode.Modifier),
            Commander: new BattleCommanderSetup(Run.Commander.UnitDefId, Run.CurrentHp, Run.MaxHp, Run.CommanderEquippedItemIds),
            Deck: Run.Deck.Select(c => new BattleDeckCard(c.CardDefId, c.UpgradeLevel, c.EnchantmentId, c.EquippedItemIds)).ToList(),
            RelicIds: Run.Relics,
            Mode: Run.Mode,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: battleSeed);

        ActiveBattle = _battleFactory.CreateBattle(config);
    }

    private static ActMap GenerateActMap(IActMapGenerator generator, int actNumber, ulong seed, IContentCatalog catalog)
    {
        var encounters = catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();
        var events = catalog.AnomalyEvents.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList();
        return generator.Generate(actNumber, seed, encounters, events);
    }
}
