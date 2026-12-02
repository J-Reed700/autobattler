using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Turns the run the act map was last asked to show into what it shows: the act's backdrop, the header bar, the toast of
/// the run's last event and the star chart.
/// </summary>
internal static class ActMapMapper
{
    /// <summary>What the act map shows of the run <paramref name="state"/> holds.</summary>
    /// <exception cref="InvalidOperationException">The map hasn't been asked to show a run yet.</exception>
    public static ActMapModel Map(ActMapState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        ActMapSource source = state.Source;
        RunProgressSnapshot progress = source.Run.Progress;
        return new ActMapModel(
            StarChartTheme.GetActBackdropKey(progress.ActNumber),
            HudMapper.Map(source.Run),
            Toast(progress.LastEventSummary, state.DismissedSummary),
            state.ShowsNewAct,
            ChartMapper.Map(source));
    }

    private static string? Toast(string? summary, string? dismissed) =>
        string.IsNullOrWhiteSpace(summary) || string.Equals(summary, dismissed, StringComparison.Ordinal) ? null : summary;
}
