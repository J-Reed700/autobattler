using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Aggregate Root for a multi-act roguelite run: the one way to read and change a run's state.
/// </summary>
/// <remarks>
/// The run holds its <see cref="RunState"/> and the content it was started or restored with. Each command hands both
/// to the collaborator that owns its rule and moves to the state that comes back, or stays put when it is refused.
/// The rules themselves live in those collaborators, not here.
/// </remarks>
public sealed class RunAggregate
{
    private readonly RunContent _content;
    private RunState _state;

    internal RunAggregate(RunState state, RunContent content)
    {
        _state = state;
        _content = content;
    }

    public RunId RunId => _state.Setup.RunId;
    public ulong Seed => _state.Setup.Seed;
    public CommanderDefinition Commander => _state.Setup.Commander;
    public BattleModeKind Mode => _state.Setup.Mode;
    public int ActNumber => _state.ActNumber;
    public int CurrentHp => _state.Resources.CurrentHp;
    public int MaxHp => _state.Resources.MaxHp;
    public int Salvage => _state.Resources.Salvage;
    public int BreachDepth => _state.Setup.BreachDepth;
    public int RarePityOffset => _state.Offers.RarePityOffset;
    public IReadOnlyList<RunCardEntry> Deck => _state.Deck.Cards;
    public IReadOnlyList<RelicDefId> Relics => _state.Loadout.Relics;
    public IReadOnlyList<ItemDefId> ItemStash => _state.Loadout.ItemStash;
    public IReadOnlyList<ItemDefId> CommanderEquippedItemIds => _state.Loadout.CommanderItems;
    public IReadOnlyList<CardDefId> RecentlyOfferedCardIds => _state.Offers.RecentlyOffered;
    public ActMap Map => _state.Position.Map;
    public MapNodeId? CurrentNodeId => _state.Position.CurrentNodeId;
    public IReadOnlySet<MapNodeId> VisitedNodeIds => _state.Position.VisitedNodeIds;
    public RunPhase Phase => _state.Position.Phase;
    public BattleRewardState? PendingReward => _state.Position.PendingReward;
    public ShopState? ActiveShop => _state.Position.ActiveShop;
    public AnomalyEventDefId? ActiveEventId => _state.Position.ActiveEventId;
    public VaultCacheState? ActiveVault => _state.Position.ActiveVault;
    public ArmoryRelayState? ActiveArmory => _state.Position.ActiveArmory;
    public ForgeCampState? ActiveForge => _state.Position.ActiveForge;
    public RoomOutcome? LastOutcome => _state.Position.LastOutcome;
    public ActTransitionState? PendingActTransition => _state.Position.PendingActTransition;
    public CosmeticDefId? VictoryCosmeticReward => _state.Position.VictoryCosmeticReward;
    public RunVictoryTier VictoryTier => _state.Position.VictoryTier;
    public CosmeticDefId? CosmeticDrop => _state.Position.CosmeticDrop;
    public int BattlesWon => _state.Progress.BattlesWon;
    public int ElitesDefeated => _state.Progress.ElitesDefeated;
    public int StepCounter => _state.Progress.StepCounter;

    /// <summary>
    /// How many floors the run has cleared across its acts. A node's floor is cleared once its battle is won or its room
    /// is left for the map, so the node the commander fell on doesn't count.
    /// </summary>
    public int FloorsCleared => _state.Position.FloorsCleared;

    /// <summary>The open forge camp's tributes, priced for the run as it stands.</summary>
    /// <exception cref="InvalidOperationException">The run isn't at a forge camp.</exception>
    public IReadOnlyList<ForgeAscensionOffer> OpenForgeAscensionOffers() => ForgeAscensionOffers.Of(
        _state,
        _content,
        _state.Position.ActiveForge ?? throw new InvalidOperationException("The run isn't at a forge camp."));

    /// <summary>The open anomaly shrine's choices with each choice's eligibility for the run as it stands.</summary>
    /// <exception cref="InvalidOperationException">The run isn't at an anomaly shrine.</exception>
    public IReadOnlyList<ShrineChoiceAvailability> OpenShrineChoices() => ShrineResolution.ChoicesOf(_state, _content);

    /// <summary>Whether the deck is above its minimum size, so a card can still leave it.</summary>
    public bool DeckCanLoseCard => _state.Deck.CanLoseCard;

    /// <summary>
    /// How the Void Market prices its stock for the run as it stands: the breach depth's multiplier, less the discount
    /// the owned relics give.
    /// </summary>
    public ShopPricing ShopPricing => ShopStock.Pricing(_state, _content);

    /// <summary>
    /// Starts a run on the first act's <paramref name="map"/>, drawing from <paramref name="content"/>, with an ID that
    /// <paramref name="runStamp"/> tells from every other run's.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is not a depth a run is played at.</exception>
    /// <exception cref="UnknownContentException">
    /// The commander, its unit, starter deck or starting relic, or an encounter or event on <paramref name="map"/>, is
    /// one <paramref name="content"/> doesn't define.
    /// </exception>
    public static RunAggregate StartNew(
        CommanderDefinition commander,
        BattleModeKind mode,
        ulong seed,
        int breachDepth,
        ActMap map,
        IContentDefinitions content,
        Guid runStamp)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(content);
        if (map.ActNumber != RunActs.First)
        {
            throw new ArgumentOutOfRangeException(
                nameof(map), map.ActNumber, $"A new run starts in Act {RunActs.First}, not Act {map.ActNumber}.");
        }

        RunSetup setup = RunSetup.Starting(commander, mode, seed, breachDepth, runStamp);
        RunContentReferences.CheckStart(commander, map, content);
        var runContent = RunContent.From(content);
        return new RunAggregate(RunStart.State(setup, content.Units[commander.UnitDefId], map, runContent), runContent);
    }

    /// <summary>Restores the run a memento holds, on the map it is played on.</summary>
    /// <exception cref="UnreachableStateException">The memento holds a state no run can reach.</exception>
    /// <exception cref="UnknownContentException">The memento refers to content <paramref name="content"/> doesn't define.</exception>
    public static RunAggregate FromMemento(RunMemento memento, ActMap map, IContentDefinitions content)
    {
        RunRoom room = RunRestoreRules.CheckedRoom(memento, map, content);
        RunState state = RunMementoMapping.ToState(memento, map, room, content.Commanders[memento.Identity.CommanderId]);
        return new RunAggregate(state, RunContent.From(content));
    }

    public RunMemento ToMemento() => RunMementoMapping.ToMemento(_state);

    /// <summary>Whether the run's Salvage covers <paramref name="price"/>.</summary>
    public bool CanAfford(int price) => _state.Resources.CanAfford(price);

    /// <summary>Whether the run can strike the <see cref="BossPact"/> now, awakening its act's boss.</summary>
    public bool CanAwakenActBoss() => BossPact.CanAwaken(_state);

    /// <summary>Strikes the <see cref="BossPact"/>, awakening the act's boss.</summary>
    public RunOperationError AwakenActBoss() => Apply(BossPact.Awaken(_state));

    public RunOperationError SetMode(BattleModeKind mode) => Apply(BattleModeChoice.Choose(_state, mode));

    public RunOperationError EquipItemOnCard(RunCardId runCardId, ItemDefId itemId) =>
        Apply(LoadoutActions.EquipOnCard(_state, _content, runCardId, itemId));

    public RunOperationError UnequipItemFromCard(RunCardId runCardId, ItemDefId itemId) =>
        Apply(LoadoutActions.UnequipFromCard(_state, runCardId, itemId));

    public RunOperationError EquipItemOnCommander(ItemDefId itemId) => Apply(LoadoutActions.EquipOnCommander(_state, _content, itemId));

    public RunOperationError UnequipItemFromCommander(ItemDefId itemId) => Apply(LoadoutActions.UnequipFromCommander(_state, itemId));

    /// <exception cref="ArgumentOutOfRangeException">The node's type leads to no room.</exception>
    /// <exception cref="ArgumentException">The node is a shrine that names no event.</exception>
    public RunOperationError SelectNode(MapNodeId nodeId) => Apply(NodeSelection.Select(_state, _content, nodeId));

    /// <param name="outcome">How the battle ended.</param>
    /// <param name="remainingCommanderHp">The commander's HP when it ended.</param>
    /// <param name="ownedCosmeticIds">The cosmetics the player already owns; the spoils never drop one of them.</param>
    public RunOperationError CompleteBattle(BattleOutcome outcome, int remainingCommanderHp, IReadOnlySet<CosmeticDefId> ownedCosmeticIds) =>
        Apply(BattleCompletion.Complete(_state, _content, outcome, remainingCommanderHp, ownedCosmeticIds));

    public RunOperationError ClaimRewardCard(CardDefId cardId) => Apply(RewardClaims.ClaimCard(_state, _content, cardId));

    public RunOperationError ClaimRewardRelic() => Apply(RewardClaims.ClaimRelic(_state));

    public RunOperationError ClaimRewardItem() => Apply(RewardClaims.ClaimItem(_state));

    public RunOperationError FinishRewardAndReturnToMap() => Apply(RewardClaims.Finish(_state));

    public RunOperationError ClaimActTransitionRelic(RelicDefId relicId) => Apply(ActTransitions.ClaimRelic(_state, relicId));

    /// <summary>
    /// The act the run moves on to from its act transition, in <paramref name="actNumber"/>, or the refusal that says why
    /// it can't. The map for that act is made before <see cref="AdvanceToNextAct"/> is asked to start it.
    /// </summary>
    public RunOperationError NextAct(out int actNumber) => ActTransitions.NextAct(_state, out actNumber);

    /// <exception cref="UnknownContentException">An encounter or event on <paramref name="nextActMap"/> is one the run's content doesn't define.</exception>
    public RunOperationError AdvanceToNextAct(ActMap nextActMap)
    {
        ArgumentNullException.ThrowIfNull(nextActMap);
        RunContentReferences.CheckNextAct(nextActMap, _content);
        return Apply(ActTransitions.Advance(_state, nextActMap));
    }

    /// <summary>Extracts at a threshold that offers extraction, winning the run with the tier the act it follows earns.</summary>
    public RunOperationError ExtractForVictory() => Apply(ActTransitions.Extract(_state));

    public RunOperationError ClaimVaultItem() => Apply(VaultClaims.ClaimItem(_state));

    public RunOperationError ClaimVaultRelic() => Apply(VaultClaims.ClaimRelic(_state));

    public RunOperationError ClaimVaultSalvageCache() => Apply(VaultClaims.ClaimSalvageCache(_state));

    public RunOperationError ClaimArmoryGear(ItemDefId itemId) => Apply(ArmoryClaims.ClaimGear(_state, itemId));

    public RunOperationError ClaimArmoryCard(CardDefId cardId) => Apply(ArmoryClaims.ClaimCard(_state, _content, cardId));

    public RunOperationError ReplicateDeckCardAtArmory(RunCardId runCardId) => Apply(ArmoryClaims.Replicate(_state, runCardId));

    public RunOperationError LeaveArmoryRelay() => Apply(ArmoryClaims.Leave(_state));

    public RunOperationError UseForgeRest() => Apply(ForgeActions.Rest(_state));

    public RunOperationError UseForgeUpgrade(RunCardId runCardId) => Apply(ForgeActions.Upgrade(_state, runCardId));

    public RunOperationError UseForgeEnchant(RunCardId runCardId, EnchantmentDefId enchantmentId) =>
        Apply(ForgeActions.Enchant(_state, _content, runCardId, enchantmentId));

    public RunOperationError UseForgeAscend(RunCardId runCardId, ForgeAscensionPayment payment) =>
        Apply(ForgeActions.Ascend(_state, _content, runCardId, payment));

    public RunOperationError BuyShopCard(int offerIndex) => Apply(ShopTransactions.BuyCard(_state, _content, offerIndex));

    public RunOperationError RerollShop() => Apply(ShopTransactions.Reroll(_state, _content));

    public RunOperationError BuyShopRelic(int offerIndex) => Apply(ShopTransactions.BuyRelic(_state, offerIndex));

    public RunOperationError BuyShopItem(int offerIndex) => Apply(ShopTransactions.BuyItem(_state, offerIndex));

    public RunOperationError RemoveCardAtShop(RunCardId runCardId) => Apply(ShopTransactions.RemoveCard(_state, runCardId));

    public RunOperationError LeaveShop() => Apply(ShopTransactions.Leave(_state));

    /// <summary>Answers the shrine's event with the choice at <paramref name="choiceIndex"/>.</summary>
    public RunOperationError ResolveAnomalyChoice(int choiceIndex) => Apply(ShrineResolution.Resolve(_state, _content, choiceIndex));

    private RunOperationError Apply(RunChange change)
    {
        if (change.Next is { } next)
        {
            _state = next;
        }

        return change.Error;
    }
}
