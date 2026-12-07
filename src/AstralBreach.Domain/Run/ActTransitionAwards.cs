using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>What finishing an act awards the run: Salvage, HP back, more max HP, and any bonus relic from an Awakened Boss.</summary>
/// <param name="SalvageAwarded">The Salvage awarded.</param>
/// <param name="HpRestored">The HP restored.</param>
/// <param name="MaxHpBonus">The max HP added.</param>
/// <param name="BonusRelicId">The bonus relic granted for defeating an Awakened (Overclocked) Boss; null otherwise.</param>
public sealed record ActTransitionAwards(int SalvageAwarded, int HpRestored, int MaxHpBonus, RelicDefId? BonusRelicId);
