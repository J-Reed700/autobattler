using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What a Reliquary Vault offers; the player takes one of the three.</summary>
public sealed record VaultCacheSnapshot(ItemDefId? OfferedItemId, RelicDefId? OfferedRelicId, int SalvageOffer);
