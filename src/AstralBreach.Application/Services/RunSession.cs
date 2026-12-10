using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Application.Services;

/// <summary>
/// Application Facade orchestrating a complete roguelike run across map navigation, battles, rewards, forges, shops, events, and persistence.
/// </summary>
public sealed class RunSession
{
    private readonly BattleFactory _battleFactory;
    private readonly IActMapGenerator _mapGenerator;
    private readonly IRunRepository _repository;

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
    }

    private RunAggregate Run { get; }
    public BattleSession? ActiveBattle { get; private set; }
    public IContentCatalog Catalog { get; }

    /// <summary>
    /// The cosmetic the battle just won dropped, in whichever room it led to: an elite's trophy on the reward, a boss's on
    /// the act transition, the final boss's on the victory. Null after a loss or a fight that dropped none.
    /// </summary>
    internal CosmeticDefId? CosmeticDrop => Run.CosmeticDrop;

    /// <summary>Starts a run under an ID no other run has, a replay of the same seed and commander included.</summary>
    public static RunSession StartNewRun(NewRunRequest request, IContentCatalog catalog, BattleFactory battleFactory, IRunRepository repository) =>
        StartNewRun(request, catalog, battleFactory, repository, new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()), Guid.NewGuid());

    /// <summary>
    /// Starts a run whose acts come from <paramref name="mapGenerator"/> and whose ID carries <paramref name="runStamp"/>,
    /// so tests can pin the map and the ID.
    /// </summary>
    internal static RunSession StartNewRun(
        NewRunRequest request,
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        IActMapGenerator mapGenerator,
        Guid runStamp)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(battleFactory);
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(mapGenerator);

        CommanderDefinition commander = catalog.GetCommander(request.CommanderId);
        ActMap map = GenerateActMap(mapGenerator, RunActs.First, request.Seed, catalog);
        RunAggregate run = RunAggregate.StartNew(commander, request.Mode, request.Seed, request.BreachDepth, map, catalog, runStamp);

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

    internal Domain.Meta.RunHistoryEntry ToHistoryEntry(DateTimeOffset completedAtUtc) =>
        Domain.Meta.RunHistoryEntry.FromRun(Run, completedAtUtc);

    public RunOperationResult SetMode(BattleModeKind mode)
    {
        BattleModeKind previousMode = Run.Mode;
        RunOperationResult result = new(Run.SetMode(mode));
        if (!result.Succeeded || mode == previousMode)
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
        RunOperationResult result = new(Run.SelectNode(nodeId));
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

    /// <summary>Strikes the act's boss pact, awakening its boss, and saves the run.</summary>
    public RunOperationResult AwakenActBoss() => ExecuteAndPersist(Run.AwakenActBoss);

    /// <summary>
    /// Settles the finished battle into the run and rolls its spoils. The game completes a battle through
    /// <see cref="BattleCompleter"/>, which also collects the fight's cosmetic drop; tests that play a run without a
    /// meta profile complete it here.
    /// </summary>
    /// <param name="ownedCosmeticIds">The cosmetics the player already owns; the spoils never drop one of them.</param>
    internal RunOperationResult CompleteActiveBattle(IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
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

        RunOperationResult result = new(Run.CompleteBattle(battleEnd.Flow.Outcome, battleEnd.Commander.CurrentHp, ownedCosmeticIds));
        if (!result.Succeeded)
        {
            return result;
        }

        ActiveBattle = null;
        Save();
        return result;
    }

    public RunOperationResult ClaimRewardCard(CardDefId cardId) =>
        ExecuteAndPersist(() => Run.ClaimRewardCard(cardId));

    public RunOperationResult ClaimRewardRelic() =>
        ExecuteAndPersist(Run.ClaimRewardRelic);

    public RunOperationResult ClaimRewardItem() =>
        ExecuteAndPersist(Run.ClaimRewardItem);

    public RunOperationResult FinishReward() =>
        ExecuteAndPersist(Run.FinishRewardAndReturnToMap);

    public RunOperationResult ClaimActTransitionRelic(RelicDefId relicId) =>
        ExecuteAndPersist(() => Run.ClaimActTransitionRelic(relicId));

    public RunOperationResult ProceedToNextAct()
    {
        RunOperationError refusal = Run.NextAct(out int nextActNumber);
        if (refusal != RunOperationError.None)
        {
            return new RunOperationResult(refusal);
        }

        ActMap nextMap = GenerateActMap(_mapGenerator, nextActNumber, Run.Seed, Catalog);
        return ExecuteAndPersist(() => Run.AdvanceToNextAct(nextMap));
    }

    public RunOperationResult ExtractForVictory() =>
        ExecuteAndPersist(Run.ExtractForVictory);

    public RunOperationResult UseForgeRest() =>
        ExecuteAndPersist(Run.UseForgeRest);

    public RunOperationResult UseForgeUpgrade(RunCardId runCardId) =>
        ExecuteAndPersist(() => Run.UseForgeUpgrade(runCardId));

    public RunOperationResult UseForgeEnchant(RunCardId runCardId, EnchantmentDefId enchantmentId) =>
        ExecuteAndPersist(() => Run.UseForgeEnchant(runCardId, enchantmentId));

    public RunOperationResult UseForgeAscend(RunCardId runCardId, ForgeAscensionPayment payment) =>
        ExecuteAndPersist(() => Run.UseForgeAscend(runCardId, payment));

    public RunOperationResult BuyShopCard(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopCard(offerIndex));

    public RunOperationResult BuyShopRelic(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopRelic(offerIndex));

    public RunOperationResult BuyShopItem(int offerIndex) =>
        ExecuteAndPersist(() => Run.BuyShopItem(offerIndex));

    public RunOperationResult EquipItemOnCard(RunCardId runCardId, ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.EquipItemOnCard(runCardId, itemId));

    public RunOperationResult UnequipItemFromCard(RunCardId runCardId, ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.UnequipItemFromCard(runCardId, itemId));

    public RunOperationResult EquipItemOnCommander(ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.EquipItemOnCommander(itemId));

    public RunOperationResult UnequipItemFromCommander(ItemDefId itemId) =>
        ExecuteAndPersist(() => Run.UnequipItemFromCommander(itemId));

    public RunOperationResult RemoveShopCard(RunCardId runCardId) =>
        ExecuteAndPersist(() => Run.RemoveCardAtShop(runCardId));

    public RunOperationResult RerollShop() =>
        ExecuteAndPersist(Run.RerollShop);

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
        ExecuteAndPersist(() => Run.ClaimArmoryCard(cardId));

    public RunOperationResult ReplicateDeckCardAtArmory(RunCardId runCardId) =>
        ExecuteAndPersist(() => Run.ReplicateDeckCardAtArmory(runCardId));

    public RunOperationResult LeaveArmoryRelay() =>
        ExecuteAndPersist(Run.LeaveArmoryRelay);

    public RunOperationResult ResolveAnomalyChoice(int choiceIndex) =>
        ExecuteAndPersist(() => Run.ResolveAnomalyChoice(choiceIndex));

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

        var config = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(
                currentNode.EncounterId.Value,
                Run.ActNumber,
                currentNode.Placement.Floor,
                Run.BreachDepth,
                currentNode.Modifier),
            Commander: new BattleCommanderSetup(Run.Commander.UnitDefId, Run.CurrentHp, Run.MaxHp, Run.CommanderEquippedItemIds),
            Deck: Run.Deck.Select(c => new BattleDeckCard(c.CardDefId, c.UpgradeLevel, c.StartingTier, c.EnchantmentId, c.EquippedItemIds)).ToList(),
            RelicIds: Run.Relics,
            Mode: Run.Mode,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: RunSeeds.ForBattle(Run, currentNode));

        ActiveBattle = _battleFactory.CreateBattle(config);
    }

    private static ActMap GenerateActMap(IActMapGenerator generator, int actNumber, ulong seed, IContentCatalog catalog)
    {
        return generator.Generate(
            actNumber,
            seed,
            ContentOrder.ById(catalog.Encounters.Values, static encounter => encounter.Id.Value),
            ContentOrder.ById(catalog.AnomalyEvents.Values, static anomalyEvent => anomalyEvent.Id.Value),
            catalog.Units);
    }
}
