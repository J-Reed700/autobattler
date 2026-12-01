using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's telemetry grid: six stats of the finished run, three to a row.</summary>
internal static class RunEndStats
{
    /// <summary>The stats of <paramref name="run"/>, the act reached in the outcome's <paramref name="accent"/>.</summary>
    public static IReadOnlyList<RunEndStatModel> For(RunSnapshot run, RunEndTone accent)
    {
        ArgumentNullException.ThrowIfNull(run);
        return
        [
            new("ACT REACHED", string.Create(CultureInfo.InvariantCulture, $"{run.Progress.ActNumber} / {run.Progress.TotalActs}"), accent),
            new("FLOORS CLEARED", FloorsCleared(run).ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("ENCOUNTERS WON", run.Progress.BattlesWon.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("FINAL SALVAGE", run.Inventory.Salvage.ToString(CultureInfo.InvariantCulture), RunEndTone.AccentBrass),
            new("DECK SIZE", run.Inventory.Deck.Count.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("RELICS", run.Inventory.Relics.Count.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
        ];
    }

    // Counts every act before this one as all its floors cleared, taking this act's map as the size of each.
    private static int FloorsCleared(RunSnapshot run) =>
        ((Math.Max(1, run.Progress.ActNumber) - 1) * run.Map.TotalFloors) + run.Map.Route.VisitedNodeIds.Count;
}
