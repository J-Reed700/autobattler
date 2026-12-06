using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Rules;

/// <summary>Minimum score cutoff for one expedition rank band.</summary>
public sealed record ScoreGradeBandFigure(RunGrade Grade, int MinScore);
