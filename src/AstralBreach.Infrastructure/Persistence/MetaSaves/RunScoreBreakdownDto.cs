using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="RunScoreBreakdown"/>.</summary>
internal sealed class RunScoreBreakdownDto
{
    public required int BaseAndMasteryPoints { get; init; }
    public required int FeatPoints { get; init; }
    public required int DepthMultiplierPercent { get; init; }
    public required int TotalScore { get; init; }
    public required RunGrade Grade { get; init; }
    public required IReadOnlyList<RunScoreLineDto?> Lines { get; init; }
    public required IReadOnlyList<RunScoreFeatDto?> Feats { get; init; }

    public static RunScoreBreakdownDto FromDomain(RunScoreBreakdown breakdown)
    {
        ArgumentNullException.ThrowIfNull(breakdown);
        return new RunScoreBreakdownDto
        {
            BaseAndMasteryPoints = breakdown.BaseAndMasteryPoints,
            FeatPoints = breakdown.FeatPoints,
            DepthMultiplierPercent = breakdown.DepthMultiplierPercent,
            TotalScore = breakdown.TotalScore,
            Grade = breakdown.Grade,
            Lines = [.. breakdown.Lines.Select(RunScoreLineDto.FromDomain)],
            Feats = [.. breakdown.Feats.Select(RunScoreFeatDto.FromDomain)]
        };
    }

    public RunScoreBreakdown ToDomain() => new(
        BaseAndMasteryPoints,
        FeatPoints,
        DepthMultiplierPercent,
        TotalScore,
        Grade,
        SaveDtoLists.ToDomain(Lines, static line => line.ToDomain(), "score lines"),
        SaveDtoLists.ToDomain(Feats, static feat => feat.ToDomain(), "score feats"));
}
