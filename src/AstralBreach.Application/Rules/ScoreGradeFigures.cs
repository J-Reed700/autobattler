namespace AstralBreach.Application.Rules;

/// <summary>Minimum total score thresholds for grades C through S+.</summary>
public sealed record ScoreGradeFigures(
    int SPlusMin,
    int SMin,
    int AMin,
    int BMin,
    int CMin);
