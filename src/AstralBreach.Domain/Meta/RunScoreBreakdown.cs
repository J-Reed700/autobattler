using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Complete itemized score evaluation for a completed expedition.</summary>
public sealed record RunScoreBreakdown(
    int BaseAndMasteryPoints,
    int FeatPoints,
    int DepthMultiplierPercent,
    int TotalScore,
    RunGrade Grade,
    IReadOnlyList<RunScoreLine> Lines,
    IReadOnlyList<RunScoreFeat> Feats)
{
    public bool Equals(RunScoreBreakdown? other) =>
        other is not null &&
        BaseAndMasteryPoints == other.BaseAndMasteryPoints &&
        FeatPoints == other.FeatPoints &&
        DepthMultiplierPercent == other.DepthMultiplierPercent &&
        TotalScore == other.TotalScore &&
        Grade == other.Grade &&
        Lines.SequenceEqual(other.Lines) &&
        Feats.SequenceEqual(other.Feats);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(BaseAndMasteryPoints);
        hash.Add(FeatPoints);
        hash.Add(DepthMultiplierPercent);
        hash.Add(TotalScore);
        hash.Add(Grade);
        foreach (RunScoreLine line in Lines)
        {
            hash.Add(line);
        }

        foreach (RunScoreFeat feat in Feats)
        {
            hash.Add(feat);
        }

        return hash.ToHashCode();
    }
}
