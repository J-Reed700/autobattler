using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ShopRelicOffer(int OfferIndex, RelicDefId RelicDefId, int Price, bool IsPurchased);
