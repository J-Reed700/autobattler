using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The state of the room a saved run is in, for a save: at most the one member its phase has is set, and every other
/// is null.
/// </summary>
/// <param name="PendingReward">The battle reward waiting to be claimed.</param>
/// <param name="ActiveEventId">The anomaly the run is at.</param>
/// <param name="LastOutcome">What the room the run last left did.</param>
/// <param name="PendingActTransition">The pause between two acts.</param>
/// <param name="Stops">The open stop room, when the run is at a Void Market, Reliquary Vault, Armory Relay, or Forge Camp.</param>
public sealed record RunRoomMemento(
    BattleRewardState? PendingReward,
    AnomalyEventDefId? ActiveEventId,
    RoomOutcome? LastOutcome,
    ActTransitionState? PendingActTransition,
    RunRoomStops Stops)
{
    public ShopState? ActiveShop => Stops.Shop;

    public VaultCacheState? ActiveVault => Stops.Vault;

    public ArmoryRelayState? ActiveArmory => Stops.Armory;

    public ForgeCampState? ActiveForge => Stops.Forge;
}
