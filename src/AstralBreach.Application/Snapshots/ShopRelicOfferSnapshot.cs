using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record ShopRelicOfferSnapshot(int OfferIndex, RelicDefId RelicDefId, ShopPriceSnapshot Price, bool IsPurchased);
