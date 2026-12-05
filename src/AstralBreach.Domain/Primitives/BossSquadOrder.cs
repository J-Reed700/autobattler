namespace AstralBreach.Domain.Primitives;

/// <summary>The tactical focus order a boss broadcasts to its allies when entering a new phase.</summary>
public enum BossSquadOrder
{
    None = 0,
    FocusAggressor = 1,
    FocusWeakest = 2,
    FocusCaster = 3
}
