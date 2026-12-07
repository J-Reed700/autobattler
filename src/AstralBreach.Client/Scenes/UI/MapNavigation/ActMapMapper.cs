using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Turns the run the act map was last asked to show into what it shows: the act's backdrop, the header bar, the toast of
/// what the run's last room did and the star chart.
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
        CommanderCosmeticLook cosmetics = CommanderCosmeticLook.From(
            state.Cosmetics,
            source.Run.Commander.Definition.Id,
            source.Catalog);
        return new ActMapModel(
            StarChartTheme.GetActBackdropKey(progress.ActNumber),
            HudMapper.Map(source.Run, cosmetics),
            Toast(progress.LastOutcome, state.DismissedOutcome),
            state.ShowsNewAct,
            ChartMapper.Map(source, cosmetics));
    }

    private static string? Toast(RoomOutcomeSnapshot? outcome, RoomOutcomeSnapshot? dismissed)
    {
        if (outcome is null || outcome == dismissed)
        {
            return null;
        }

        return RoomOutcomeText.Of(outcome);
    }
}
