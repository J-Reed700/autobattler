namespace AstralBreach.Application.Rules;

/// <summary>The expedition scoring weights, feat thresholds, grade cutoffs, and depth multipliers.</summary>
public sealed record ScoreFigures(
    ScoreBaseFigures Base,
    ScoreMasteryFigures Mastery,
    ScoreFeatFigures Feats,
    ScoreBonusFeatFigures BonusFeats,
    ScoreGradeFigures Grades,
    IReadOnlyList<int> DepthMultiplierPercents);
