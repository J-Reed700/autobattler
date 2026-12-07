using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The state of the rooms and screens the run passes through: the battle's spoils, the anomaly event, the act
/// transition, the cosmetic a victory awards, and the open non-combat stop room (shop, vault, armory, or forge camp).
/// </summary>
public sealed record RunPhaseStateSnapshot(
    BattleRewardSnapshot? PendingReward,
    AnomalyEventDefinition? ActiveEvent,
    ActTransitionSnapshot? PendingActTransition,
    CosmeticDefId? VictoryCosmeticReward,
    RunStopRoomsSnapshot Stops)
{
    public ShopSnapshot? ActiveShop => Stops.ActiveShop;

    public VaultCacheSnapshot? ActiveVault => Stops.ActiveVault;

    public ArmoryRelaySnapshot? ActiveArmory => Stops.ActiveArmory;

    public ForgeCampSnapshot? ActiveForge => Stops.ActiveForge;
}
