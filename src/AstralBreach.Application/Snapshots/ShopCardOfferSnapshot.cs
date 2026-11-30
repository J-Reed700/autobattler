using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card for sale at the upgrade level it comes with, and the Energy it would cost to play; an exotic card comes from
/// outside the commander's faction.
/// </summary>
public sealed record ShopCardOfferSnapshot(
    int OfferIndex,
    CardDefId CardDefId,
    int Price,
    bool IsPurchased,
    bool IsExotic,
    int UpgradeLevel,
    EnergyCostSnapshot Cost);
