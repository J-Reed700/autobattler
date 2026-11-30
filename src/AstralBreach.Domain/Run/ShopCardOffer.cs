using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ShopCardOffer(
    int OfferIndex,
    CardDefId CardDefId,
    int Price,
    bool IsPurchased,
    bool IsExotic = false,
    int UpgradeLevel = 0);
