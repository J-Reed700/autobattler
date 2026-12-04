using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// Progress no quick run reaches, made from the player's real progress by changing only what the state needs: a won
/// expedition takes a whole run of three acts.
/// </summary>
internal static class TitleSnapshots
{
    private static readonly CommanderDefId Selene = new("selene");
    private static readonly CommanderDefId Solarius = new("solarius");

    /// <summary>
    /// Two expeditions won before the latest of <paramref name="meta"/>'s: Selene's in Real-Time Blitz at breach depth 3
    /// and Solarius's in Tactical Clash at depth 1. That makes three expeditions and two victories, so the codex rounds a
    /// win rate of two in three and shows depth 3 as the best cleared, and each winner's card shows the depth it cleared.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="meta"/> holds no expedition.</exception>
    public static MetaSnapshot TwoVictories(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        RunHistorySnapshot latest = meta.RecentRuns.Count > 0
            ? meta.RecentRuns[0]
            : throw new ArgumentException("The progress holds no expedition to keep.", nameof(meta));
        RunHistorySnapshot seleneWin = Won(
            catalog.GetCommander(Selene),
            new RunSettingsSnapshot(new RunId("made-selene-victory"), Seed: 777, BattleModeKind.RealtimeBlitz, BreachDepth: 3),
            new RunOutcomeSnapshot(Victory: true, meta.TotalActs, BattlesWon: 15, ElitesDefeated: 4),
            new DateTimeOffset(2026, 10, 27, 9, 0, 0, TimeSpan.Zero));
        RunHistorySnapshot solariusWin = Won(
            catalog.GetCommander(Solarius),
            new RunSettingsSnapshot(new RunId("made-solarius-victory"), Seed: 31337, BattleModeKind.TacticalClash, BreachDepth: 1),
            new RunOutcomeSnapshot(Victory: true, meta.TotalActs, BattlesWon: 13, ElitesDefeated: 3),
            new DateTimeOffset(2026, 10, 20, 9, 0, 0, TimeSpan.Zero));
        return meta with
        {
            Records = new RunRecordsSnapshot(
                TotalRuns: 3,
                TotalVictories: 2,
                HighestBreachDepthCleared: 3,
                new Dictionary<CommanderDefId, int> { [Selene] = 3, [Solarius] = 1 }.ToFrozenDictionary()),
            RecentRuns = [latest, seleneWin, solariusWin],
        };
    }

    private static RunHistorySnapshot Won(
        CommanderDefinition commander, RunSettingsSnapshot settings, RunOutcomeSnapshot outcome, DateTimeOffset completedAt) =>
        new(settings, commander.Id, commander.Name, outcome, completedAt);
}
