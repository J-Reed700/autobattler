using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record VaultCacheState(
    ItemDefId? OfferedItemId,
    RelicDefId? OfferedRelicId,
    int SalvageOffer);
