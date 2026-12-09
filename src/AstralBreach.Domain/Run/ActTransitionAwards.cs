namespace AstralBreach.Domain.Run;

/// <summary>What finishing an act awards the run: Salvage, HP back, more max HP, and an awakened boss's bounty.</summary>
/// <param name="SalvageAwarded">The Salvage awarded.</param>
/// <param name="HpRestored">The HP restored.</param>
/// <param name="MaxHpBonus">The max HP added.</param>
/// <param name="AwakenedBounty">What the boss's bounty paid; null when the boss was not awakened.</param>
public sealed record ActTransitionAwards(int SalvageAwarded, int HpRestored, int MaxHpBonus, AwakenedBossBounty? AwakenedBounty);
