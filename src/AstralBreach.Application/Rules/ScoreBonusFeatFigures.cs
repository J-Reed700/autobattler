namespace AstralBreach.Application.Rules;

/// <summary>Bonus points and thresholds for build, tempo, and economy feats.</summary>
public sealed record ScoreBonusFeatFigures(
    int RelicSovereignThreshold,
    int RelicSovereignBonus,
    int MasterForgedThreshold,
    int MasterForgedBonus,
    int BlitzCommanderBonus,
    int VaultTycoonThreshold,
    int VaultTycoonBonus);
