using AstralBreach.Domain.Meta;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="ModeRecord"/>.</summary>
internal sealed class ModeRecordDto
{
    public required int Runs { get; init; }
    public required int Victories { get; init; }
    public required int? HighestDepthCleared { get; init; }
    public required int BestScore { get; init; }

    public static ModeRecordDto FromDomain(ModeRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new ModeRecordDto
        {
            Runs = record.Runs,
            Victories = record.Victories,
            HighestDepthCleared = record.HighestDepthCleared,
            BestScore = record.BestScore
        };
    }

    public ModeRecord ToDomain() => new(Runs, Victories, HighestDepthCleared, BestScore);
}
