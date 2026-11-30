using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Everything a run holds between steps, for a save. An empty list means none; a null member means the run has no
/// such state in its phase (no current node yet, no reward pending, no open shop).
/// </summary>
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
    IReadOnlyList<ItemDefId> ItemStash,
    IReadOnlyList<ItemDefId> CommanderEquippedItemIds,
    ActTransitionState? PendingActTransition,
    int BreachDepth,
    int RarePityOffset,
    VaultCacheState? ActiveVault,
    ArmoryRelayState? ActiveArmory,
    IReadOnlyList<CardDefId> RecentlyOfferedCardIds);
