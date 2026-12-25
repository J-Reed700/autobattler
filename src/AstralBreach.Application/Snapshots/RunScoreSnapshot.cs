using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Complete itemized score breakdown, Breach Depth multiplier, and grade for a completed run.</summary>
public sealed record RunScoreSnapshot(
    int DepthMultiplierPercent,
    int TotalScore,
    RunGrade Grade,
    IReadOnlyList<RunScoreLineSnapshot> Lines,
    IReadOnlyList<RunScoreFeatSnapshot> Feats);
