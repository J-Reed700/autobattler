using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The state of the rooms and screens the run passes through: the battle's spoils, the shop, the anomaly event,
/// the vault, the armory, the act transition, and the cosmetic a victory awards. A part is null while the run has
/// none.
/// </summary>
public sealed record RunPhaseStateSnapshot(
    BattleRewardSnapshot? PendingReward,
    ShopSnapshot? ActiveShop,
    AnomalyEventDefinition? ActiveEvent,
    VaultCacheSnapshot? ActiveVault,
    ArmoryRelaySnapshot? ActiveArmory,
    ActTransitionSnapshot? PendingActTransition,
    CosmeticDefId? VictoryCosmeticReward);
