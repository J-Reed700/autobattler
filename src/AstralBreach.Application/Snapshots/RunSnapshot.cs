using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Snapshots;

public sealed record RunSnapshot(
    string RunId,
    ulong Seed,
    CommanderDefId CommanderId,
    string CommanderName,
    string CommanderTitle,
    string FactionTag,
    BattleModeKind Mode,
    int ActNumber,
    int CurrentHp,
    int MaxHp,
    int Salvage,
    RunPhase Phase,
    MapNodeId? CurrentNodeId,
    IReadOnlyList<MapNodeId> VisitedNodeIds,
    IReadOnlyList<MapNodeId> ReachableNodeIds,
    ActMap Map,
    IReadOnlyList<RunCardSnapshot> Deck,
    IReadOnlyList<RelicDefinition> Relics,
    BattleRewardState? PendingReward,
    ShopState? ActiveShop,
    AnomalyEventDefinition? ActiveEvent,
    string? LastEventSummary,
    int BattlesWon,
    int ElitesDefeated,
    IReadOnlyList<ItemDefId>? ItemStash = null,
    IReadOnlyList<ItemDefId>? CommanderEquippedItemIds = null,
    ActTransitionState? PendingActTransition = null,
    int TotalActs = RunAggregate.TotalActs,
    int BreachDepth = 0,
    VaultCacheState? ActiveVault = null,
    ArmoryRelayState? ActiveArmory = null,
    CosmeticDefId? VictoryCosmeticReward = null);
