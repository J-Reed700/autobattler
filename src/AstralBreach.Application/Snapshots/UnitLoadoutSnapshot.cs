using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// How a unit has been built up: its promotion tier (with the bonuses that tier unlocked and the stats it gives),
/// augments and items.
/// </summary>
public sealed record UnitLoadoutSnapshot(
    int Tier,
    UnlockedTierBonuses UnlockedTierBonuses,
    UnitTierBaselineSnapshot TierBaseline,
    IReadOnlyList<AugmentDefId> AttachedAugments,
    IReadOnlyList<ItemDefId> EquippedItemIds);
