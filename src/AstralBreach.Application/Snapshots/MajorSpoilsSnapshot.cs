using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A won battle's relic and item while the player claims them, each null when the battle didn't drop it.
/// <see cref="Offer"/> says which choice the two make, and <see cref="Settled"/> says that neither can still be claimed:
/// each was claimed, forfeited to the other or never dropped.
/// </summary>
/// <param name="Relic">The relic the battle dropped, and whether it was claimed or forfeited; null when it dropped none.</param>
/// <param name="Item">The item the battle dropped, and whether it was claimed or forfeited; null when it dropped none.</param>
/// <param name="Offer">The choice the two spoils make.</param>
/// <param name="Settled">Whether neither spoil can still be claimed.</param>
public sealed record MajorSpoilsSnapshot(
    ClaimableRewardSnapshot<RelicDefId>? Relic,
    ClaimableRewardSnapshot<ItemDefId>? Item,
    MajorSpoilsOffer Offer,
    bool Settled);
