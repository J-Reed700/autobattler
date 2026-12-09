namespace AstralBreach.Application.Snapshots;

/// <summary>A boss fight, and the pact that awakened its boss, which changes what beating it pays.</summary>
/// <param name="AwakenedBy">The terms of the pact that awakened the boss; null when the boss was not awakened.</param>
public sealed record BossFightSnapshot(BossPactTermsSnapshot? AwakenedBy);
