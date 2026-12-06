using AstralBreach.Domain.Meta;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="CommanderRecord"/>.</summary>
internal sealed class CommanderRecordDto
{
    public required int Runs { get; init; }
    public required int Victories { get; init; }
    public required int? HighestDepthCleared { get; init; }
    public required int BestScore { get; init; }
    public required int TotalBattlesWon { get; init; }
    public required int TotalElitesDefeated { get; init; }

    public static CommanderRecordDto FromDomain(CommanderRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new CommanderRecordDto
        {
            Runs = record.Runs,
            Victories = record.Victories,
            HighestDepthCleared = record.HighestDepthCleared,
            BestScore = record.BestScore,
            TotalBattlesWon = record.TotalBattlesWon,
            TotalElitesDefeated = record.TotalElitesDefeated
        };
    }

    public CommanderRecord ToDomain() => new(
        Runs,
        Victories,
        HighestDepthCleared,
        BestScore,
        TotalBattlesWon,
        TotalElitesDefeated);
}
