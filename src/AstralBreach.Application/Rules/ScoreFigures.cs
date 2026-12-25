using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Rules;

/// <summary>The expedition scoring weights, feat thresholds, feat order, grade cutoffs, and depth multipliers.</summary>
public sealed record ScoreFigures(
    ScoreBaseFigures Base,
    ScoreMasteryFigures Mastery,
    ScoreFeatFigures Feats,
    ScoreBonusFeatFigures BonusFeats,
    IReadOnlyList<RunScoreFeatKind> FeatOrder,
    IReadOnlyList<ScoreGradeBandFigure> GradeBands,
    IReadOnlyList<DepthScoreMultiplierFigure> DepthMultipliers);
