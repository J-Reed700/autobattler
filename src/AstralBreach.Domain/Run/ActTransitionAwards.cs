namespace AstralBreach.Domain.Run;

/// <summary>What finishing an act awards the run: Salvage, HP back, and more max HP.</summary>
/// <param name="SalvageAwarded">The Salvage awarded.</param>
/// <param name="HpRestored">The HP restored.</param>
/// <param name="MaxHpBonus">The max HP added.</param>
public sealed record ActTransitionAwards(int SalvageAwarded, int HpRestored, int MaxHpBonus);
