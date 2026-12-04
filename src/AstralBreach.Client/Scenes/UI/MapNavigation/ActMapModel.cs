namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What the act map shows of a run.</summary>
/// <param name="Backdrop">The key of the act's painted backdrop.</param>
/// <param name="Hud">The header bar.</param>
/// <param name="Toast">
/// The toast's text: the run's last event. Null when no toast shows, because the run reports no event or reports the one
/// the player dismissed.
/// </param>
/// <param name="ClearsSketch">Whether the chart wipes the strokes sketched over it: the run has moved on to another act.</param>
/// <param name="Chart">The star chart.</param>
internal sealed record ActMapModel(string Backdrop, HudModel Hud, string? Toast, bool ClearsSketch, ChartModel Chart);
