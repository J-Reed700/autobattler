namespace AstralBreach.Application.Snapshots;

/// <summary>Outcome, performance, build, and timestamp inputs of a recorded expedition fixture.</summary>
public sealed record RecordedRunDetailsInput(
    RunOutcomeInput Outcome,
    RunPerformanceInput Performance,
    RunBuildSnapshot Build,
    DateTimeOffset CompletedAtUtc);
