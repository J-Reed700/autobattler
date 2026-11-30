using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record ShopRelicOfferSnapshot(int OfferIndex, RelicDefId RelicDefId, int Price, bool IsPurchased);
