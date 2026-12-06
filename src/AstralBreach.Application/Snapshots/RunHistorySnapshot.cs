using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A finished run in the player's history or leaderboard: setup, commander, outcome, telemetry, score, and completion time.</summary>
public sealed record RunHistorySnapshot(
    RunSettingsSnapshot Settings,
    CommanderDefId CommanderId,
    string CommanderName,
    RunOutcomeSnapshot Outcome,
    RunTelemetrySnapshot Telemetry,
    RunScoreSnapshot Score,
    DateTimeOffset CompletedAtUtc);
