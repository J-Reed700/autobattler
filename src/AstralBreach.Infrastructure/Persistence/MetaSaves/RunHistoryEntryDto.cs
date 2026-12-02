using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of one finished run in the meta profile's history (<see cref="RunHistoryEntry"/>).</summary>
internal sealed class RunHistoryEntryDto
{
    public required string RunId { get; init; }
    public required ulong Seed { get; init; }
    public required CommanderDefId CommanderId { get; init; }
    public required string CommanderName { get; init; }
    public required BattleModeKind Mode { get; init; }
    public required int BreachDepth { get; init; }
    public required bool Victory { get; init; }
    public required int ActReached { get; init; }
    public required int BattlesWon { get; init; }
    public required int ElitesDefeated { get; init; }
    public required DateTimeOffset CompletedAtUtc { get; init; }

    public static RunHistoryEntryDto FromDomain(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new RunHistoryEntryDto
        {
            RunId = entry.RunId,
            Seed = entry.Seed,
            CommanderId = entry.CommanderId,
            CommanderName = entry.CommanderName,
            Mode = entry.Mode,
            BreachDepth = entry.BreachDepth,
            Victory = entry.Victory,
            ActReached = entry.ActReached,
            BattlesWon = entry.BattlesWon,
            ElitesDefeated = entry.ElitesDefeated,
            CompletedAtUtc = entry.CompletedAtUtc
        };
    }

    public RunHistoryEntry ToDomain() => new(
        RunId,
        Seed,
        CommanderId,
        CommanderName,
        Mode,
        BreachDepth,
        Victory,
        ActReached,
        BattlesWon,
        ElitesDefeated,
        CompletedAtUtc);
}
