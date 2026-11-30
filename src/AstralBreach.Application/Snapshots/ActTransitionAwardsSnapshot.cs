namespace AstralBreach.Application.Snapshots;

/// <summary>What clearing an act granted the commander.</summary>
public sealed record ActTransitionAwardsSnapshot(int SalvageAwarded, int HpRestored, int MaxHpBonus);
