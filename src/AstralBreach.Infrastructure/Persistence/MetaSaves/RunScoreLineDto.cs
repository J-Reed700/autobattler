using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of one itemized line inside <see cref="RunScoreBreakdownDto"/>.</summary>
internal sealed class RunScoreLineDto
{
    public required RunScoreLineKind Kind { get; init; }
    public required int Count { get; init; }
    public required int Points { get; init; }

    public static RunScoreLineDto FromDomain(RunScoreLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RunScoreLineDto { Kind = line.Kind, Count = line.Count, Points = line.Points };
    }

    public RunScoreLine ToDomain() => new(Kind, Count, Points);
}
