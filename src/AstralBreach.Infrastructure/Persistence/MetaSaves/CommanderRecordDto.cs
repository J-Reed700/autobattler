using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="CommanderRecord"/>.</summary>
internal sealed class CommanderRecordDto
{
    public required int Runs { get; init; }
    public required int Victories { get; init; }
    public required IReadOnlyList<int> ClearedDepths { get; init; }
    public required int BestScore { get; init; }
    public required RunGrade BestGrade { get; init; }
    public required int TotalBattlesWon { get; init; }
    public required int TotalElitesDefeated { get; init; }

    public static CommanderRecordDto FromDomain(CommanderRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new CommanderRecordDto
        {
            Runs = record.Runs,
            Victories = record.Victories,
            ClearedDepths = record.ClearedDepths,
            BestScore = record.Best.Score,
            BestGrade = record.Best.Grade,
            TotalBattlesWon = record.TotalBattlesWon,
            TotalElitesDefeated = record.TotalElitesDefeated
        };
    }

    public CommanderRecord ToDomain() => new(
        Runs,
        Victories,
        [.. ClearedDepths],
        new CommanderScoreBest(BestScore, BestGrade),
        TotalBattlesWon,
        TotalElitesDefeated);
}
