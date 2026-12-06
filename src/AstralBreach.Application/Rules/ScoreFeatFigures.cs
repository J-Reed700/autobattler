namespace AstralBreach.Application.Rules;

/// <summary>Bonus points and thresholds for tactical feats.</summary>
public sealed record ScoreFeatFigures(
    int ApexDepthClearBonus,
    int UnbrokenHullBonus,
    int EliteHunterThreshold,
    int EliteHunterBonus,
    int LeanDoctrineMaxDeckSize,
    int LeanDoctrineBonus);
