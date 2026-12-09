namespace AstralBreach.Application.Snapshots;

/// <summary>What clearing an act granted the commander, with what an awakened boss's bounty paid.</summary>
/// <param name="SalvageAwarded">The Salvage the boss paid.</param>
/// <param name="HpRestored">The HP restored.</param>
/// <param name="MaxHpBonus">The max HP added.</param>
/// <param name="AwakenedBounty">What the boss's bounty paid; null when the boss was not awakened.</param>
public sealed record ActTransitionAwardsSnapshot(int SalvageAwarded, int HpRestored, int MaxHpBonus, AwakenedBountySnapshot? AwakenedBounty);
