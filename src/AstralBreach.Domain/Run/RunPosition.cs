using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Where the run stands: the act's map, the node it is on (none before the act's first selection), the nodes it has
/// visited in this act, and the room it is in.
/// </summary>
internal sealed record RunPosition(ActMap Map, MapNodeId? CurrentNodeId, ImmutableSortedSet<MapNodeId> VisitedNodeIds, RunRoom Room)
{
    /// <summary>The start of an act: on its map, on no node yet.</summary>
    public static RunPosition StartOf(ActMap map) => new(map, CurrentNodeId: null, [], MapRoom.Quiet);

    public int ActNumber => Map.ActNumber;

    /// <summary>The node the run is on; only the map before an act's first selection is on none.</summary>
    /// <exception cref="InvalidOperationException">The run is on no node.</exception>
    public MapNode CurrentNode => CurrentNodeId is { } nodeId
        ? Map.GetNode(nodeId)
        : throw new InvalidOperationException($"The run is in the {Room.Phase} phase on no map node.");

    public RunPhase Phase => Room.Phase;

    /// <summary>Whether the run has ended, won or lost; an ended run's loadout no longer changes.</summary>
    public bool IsOver => Room is VictoryRoom or DefeatRoom;

    /// <summary>
    /// How many floors the run has cleared across its acts: all of each act before this one, which ended when the boss on
    /// its last floor fell, and a floor for each node of this act the run has visited, as it visits one a floor, except
    /// the node it stands on until it wins that node's battle or leaves its room for the map. The node the commander fell
    /// on stays uncleared.
    /// </summary>
    public int FloorsCleared => ActMapLayout.FloorsBeforeAct(ActNumber) + VisitedNodeIds.Count - (OnUnclearedNode ? 1 : 0);

    public BattleRewardState? PendingReward => (Room as RewardRoom)?.Reward;

    public ShopState? ActiveShop => (Room as ShopRoom)?.Shop;

    public AnomalyEventDefId? ActiveEventId => (Room as ShrineRoom)?.EventId;

    public VaultCacheState? ActiveVault => (Room as VaultRoom)?.Vault;

    public ArmoryRelayState? ActiveArmory => (Room as ArmoryRoom)?.Armory;

    public ForgeCampState? ActiveForge => (Room as ForgeRoom)?.Forge;

    public ActTransitionState? PendingActTransition => (Room as ActTransitionRoom)?.Transition;

    public CosmeticDefId? VictoryCosmeticReward => (Room as VictoryRoom)?.CosmeticReward;

    public RunVictoryTier VictoryTier => RunActs.VictoryTierOf(Room is VictoryRoom, ActNumber);

    /// <summary>
    /// The cosmetic the battle just won dropped, whichever room it led to: an elite's trophy on its reward, a boss's on the
    /// act transition, or the final boss's on the victory. A fight drops one at most, so it needs no choosing.
    /// </summary>
    public CosmeticDefId? CosmeticDrop => Room switch
    {
        RewardRoom reward => reward.Reward.CosmeticReward,
        ActTransitionRoom transition => transition.Transition.CosmeticReward,
        VictoryRoom victory => victory.CosmeticReward,
        _ => null
    };

    public RoomOutcome? LastOutcome => Room switch
    {
        MapRoom map => map.LastOutcome,
        DefeatRoom defeat => defeat.LastOutcome,
        _ => null
    };

    // Whether the run stands on a node it hasn't cleared: one whose battle or room is still open, or on which the
    // commander fell. On the map, choosing a won battle's reward, at an act's end and at the run's victory, it has.
    private bool OnUnclearedNode => Room is not (MapRoom or RewardRoom or ActTransitionRoom or VictoryRoom);

    /// <summary>The run moves onto <paramref name="node"/>, which counts as visited, and enters <paramref name="room"/>.</summary>
    public RunPosition Entering(MapNode node, RunRoom room) =>
        this with { CurrentNodeId = node.Id, VisitedNodeIds = VisitedNodeIds.Add(node.Id), Room = room };

    public RunPosition In(RunRoom room) => this with { Room = room };
}
