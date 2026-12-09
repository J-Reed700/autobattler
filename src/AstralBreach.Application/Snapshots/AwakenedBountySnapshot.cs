using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What an awakened boss's bounty paid: a relic, or Salvage in its place.</summary>
/// <param name="RelicId">The relic the bounty granted; null when it paid Salvage in the relic's place.</param>
/// <param name="Salvage">The Salvage the bounty paid; none when it granted a relic.</param>
public sealed record AwakenedBountySnapshot(RelicDefId? RelicId, int Salvage);
