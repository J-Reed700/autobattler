using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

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
            new("FLOORS CLEARED", run.Progress.FloorsCleared.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("ENCOUNTERS WON", run.Progress.BattlesWon.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("FINAL SALVAGE", SalvageAmountText.For(run.Inventory.Salvage), RunEndTone.AccentBrass),
            new("DECK SIZE", run.Inventory.Deck.Count.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
            new("RELICS", run.Inventory.Relics.Count.ToString(CultureInfo.InvariantCulture), RunEndTone.TextPrimary),
        ];
    }
}
