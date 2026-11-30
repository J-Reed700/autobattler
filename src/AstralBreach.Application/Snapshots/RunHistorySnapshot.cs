using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A finished run in the player's history: how it was set up, who led it (named as when it finished), and how it ended.</summary>
public sealed record RunHistorySnapshot(
    RunSettingsSnapshot Settings,
    CommanderDefId CommanderId,
    string CommanderName,
    RunOutcomeSnapshot Outcome,
    DateTimeOffset CompletedAtUtc);
