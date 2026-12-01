using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// Turns the player's progress into the run codex: its button's tally, its lifetime figures, and a row for each of the
/// latest expeditions.
/// </summary>
internal static class RunCodexMapper
{
    /// <summary>What the RUN CODEX button reads: the victories and runs once there is a run, e.g. "RUN CODEX (2W / 3)".</summary>
    public static string ButtonText(RunRecordsSnapshot records)
    {
        ArgumentNullException.ThrowIfNull(records);
        return records.TotalRuns > 0
            ? $"RUN CODEX ({records.TotalVictories}W / {records.TotalRuns})"
            : "RUN CODEX";
    }

    /// <summary>What the codex shows of <paramref name="meta"/>.</summary>
    public static RunCodexModel Map(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        return new RunCodexModel(
            Figures(meta.Records),
            $"RECENT EXPEDITIONS (UP TO {meta.MaxRecentRuns})",
            [.. meta.RecentRuns.Select(run => Row(run, meta.TotalActs))]);
    }

    private static CodexKpisModel Figures(RunRecordsSnapshot records) => new(
        records.TotalRuns.ToString(),
        records.TotalVictories.ToString(),
        $"{WinPercent(records)}%",
        records.HighestBreachDepthCleared is int bestDepth ? $"DEPTH {bestDepth}" : "NONE");

    // The share of runs won, rounded to the nearest whole percent (a half to the even one).
    private static int WinPercent(RunRecordsSnapshot records) => records.TotalRuns > 0
        ? (int)Math.Round(records.TotalVictories * 100.0 / records.TotalRuns)
        : 0;

    private static CodexRunRowModel Row(RunHistorySnapshot run, int totalActs) => new(
        run.Outcome.Victory,
        run.Outcome.Victory ? "VICTORY" : "DEFEAT",
        run.CommanderName,
        new CodexRunFiguresModel(
            $"DEPTH {run.Settings.BreachDepth}",
            $"ACT {run.Outcome.ActReached}/{totalActs}",
            run.Settings.Mode == BattleModeKind.TacticalClash ? "TACTICAL" : "BLITZ",
            $"{run.Outcome.BattlesWon}W ({run.Outcome.ElitesDefeated}E)",
            $"SEED {run.Settings.Seed}"));
}
