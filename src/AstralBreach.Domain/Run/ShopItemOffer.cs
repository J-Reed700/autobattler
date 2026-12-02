using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ShopItemOffer(int OfferIndex, ItemDefId ItemDefId, int Price, bool IsPurchased);
