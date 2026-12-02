using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record ShopItemOfferSnapshot(int OfferIndex, ItemDefId ItemDefId, int Price, bool IsPurchased);
