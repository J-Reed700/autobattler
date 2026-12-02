using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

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
            RunId = entry.Identity.RunId,
            Seed = entry.Identity.Seed,
            CommanderId = entry.Identity.CommanderId,
            CommanderName = entry.CommanderName,
            Mode = entry.Identity.Mode,
            BreachDepth = entry.Identity.BreachDepth,
            Victory = entry.Outcome.Victory,
            ActReached = entry.Outcome.ActReached,
            BattlesWon = entry.Outcome.BattlesWon,
            ElitesDefeated = entry.Outcome.ElitesDefeated,
            CompletedAtUtc = entry.CompletedAtUtc
        };
    }

    public RunHistoryEntry ToDomain() => new(
        new RunIdentity(RunId, Seed, CommanderId, Mode, BreachDepth),
        CommanderName,
        new RunOutcome(Victory, ActReached, BattlesWon, ElitesDefeated),
        CompletedAtUtc);
}
