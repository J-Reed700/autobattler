using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A won battle's relic and item while the player claims them, each null when the battle didn't drop it. The player may
/// take only one of them unless <see cref="AllowBoth"/> is set. <see cref="Offer"/> says which choice the two make, and
/// <see cref="Settled"/> says that neither can still be claimed: each was claimed, forfeited to the other or never dropped.
/// </summary>
/// <param name="Relic">The relic the battle dropped, and whether it was claimed or forfeited; null when it dropped none.</param>
/// <param name="Item">The item the battle dropped, and whether it was claimed or forfeited; null when it dropped none.</param>
/// <param name="AllowBoth">Whether the battle lets the player take both, as an apex battle does; <see cref="Offer"/> already weighs it.</param>
/// <param name="Offer">The choice the two spoils make.</param>
/// <param name="Settled">Whether neither spoil can still be claimed.</param>
public sealed record MajorSpoilsSnapshot(
    ClaimableRewardSnapshot<RelicDefId>? Relic,
    ClaimableRewardSnapshot<ItemDefId>? Item,
    bool AllowBoth,
    MajorSpoilsOffer Offer,
    bool Settled);
