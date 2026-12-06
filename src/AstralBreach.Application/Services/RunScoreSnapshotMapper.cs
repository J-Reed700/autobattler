using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;

namespace AstralBreach.Application.Services;

/// <summary>Projects a Domain <see cref="RunScoreBreakdown"/> onto <see cref="RunScoreSnapshot"/> without re-scoring.</summary>
internal static class RunScoreSnapshotMapper
{
    public static RunScoreSnapshot ToSnapshot(RunScoreBreakdown breakdown)
    {
        ArgumentNullException.ThrowIfNull(breakdown);
        return new RunScoreSnapshot(
            breakdown.BaseAndMasteryPoints,
            breakdown.FeatPoints,
            breakdown.DepthMultiplierPercent,
            breakdown.TotalScore,
            breakdown.Grade,
            [.. breakdown.Lines.Select(static line => new RunScoreLineSnapshot(line.Kind, line.Count, line.Points))],
            [.. breakdown.Feats.Select(static feat => new RunScoreFeatSnapshot(feat.Kind, feat.Points))]);
    }
}
