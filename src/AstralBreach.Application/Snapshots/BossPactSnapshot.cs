namespace AstralBreach.Application.Snapshots;

/// <summary>The act's Awakened Boss pact: whether the player can strike it now, whether it is struck, and its terms.</summary>
/// <param name="CanAwaken">Whether the player can awaken the act's boss now.</param>
/// <param name="IsAwakened">Whether the act's boss is awakened.</param>
/// <param name="Terms">What the pact does to the boss and pays for beating it.</param>
public sealed record BossPactSnapshot(bool CanAwaken, bool IsAwakened, BossPactTermsSnapshot Terms);
