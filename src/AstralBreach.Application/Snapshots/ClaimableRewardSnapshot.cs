namespace AstralBreach.Application.Snapshots;

/// <summary>A reward a battle dropped and whether the player has taken it.</summary>
public sealed record ClaimableRewardSnapshot<TId>(TId Id, bool Claimed);
