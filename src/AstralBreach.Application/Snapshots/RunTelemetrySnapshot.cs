namespace AstralBreach.Application.Snapshots;

/// <summary>Combined performance metrics and carried build of a finished expedition.</summary>
public sealed record RunTelemetrySnapshot(
    RunPerformanceSnapshot Performance,
    RunBuildSnapshot Build);
