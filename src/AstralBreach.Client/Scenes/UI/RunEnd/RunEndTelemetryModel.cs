namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>Grouped score summary and six-cell telemetry grid for a finished expedition.</summary>
internal sealed record RunEndTelemetryModel(
    RunEndScoreModel Score,
    IReadOnlyList<RunEndStatModel> Stats);
