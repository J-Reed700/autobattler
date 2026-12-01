using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The state of the room a saved run is in, for a save: at most the one member its phase has is set, and every other
/// is null.
/// </summary>
/// <param name="PendingReward">The battle reward waiting to be claimed.</param>
/// <param name="ActiveShop">The Void Market's stock.</param>
/// <param name="ActiveEventId">The anomaly the run is at.</param>
/// <param name="LastEventSummary">What the room the run last left did, in words.</param>
/// <param name="PendingActTransition">The pause between two acts.</param>
/// <param name="ActiveVault">The vault cache's offer.</param>
/// <param name="ActiveArmory">The armory relay's offer.</param>
public sealed record RunRoomMemento(
    BattleRewardState? PendingReward,
    ShopState? ActiveShop,
    AnomalyEventDefId? ActiveEventId,
    string? LastEventSummary,
    ActTransitionState? PendingActTransition,
    VaultCacheState? ActiveVault,
    ArmoryRelayState? ActiveArmory);
