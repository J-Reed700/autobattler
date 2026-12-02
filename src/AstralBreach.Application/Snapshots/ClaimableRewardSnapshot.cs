namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A reward a battle dropped, whether the player has taken it, and whether it was forfeited: given up because the player
/// took the other major spoil, which excludes it.
/// </summary>
public sealed record ClaimableRewardSnapshot<TId>(TId Id, bool Claimed, bool Forfeited);
