using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of one tactical feat inside <see cref="RunScoreBreakdownDto"/>.</summary>
internal sealed class RunScoreFeatDto
{
    public required RunScoreFeatKind Kind { get; init; }
    public required int Points { get; init; }

    public static RunScoreFeatDto FromDomain(RunScoreFeat feat)
    {
        ArgumentNullException.ThrowIfNull(feat);
        return new RunScoreFeatDto { Kind = feat.Kind, Points = feat.Points };
    }

    public RunScoreFeat ToDomain() => new(Kind, Points);
}
