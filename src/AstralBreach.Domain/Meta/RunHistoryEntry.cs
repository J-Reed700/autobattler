using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Immutable summary of a single completed campaign run for meta-progression history and the Breach Leaderboard.
/// </summary>
/// <param name="Identity">Which run it was.</param>
/// <param name="Outcome">How the run ended.</param>
/// <param name="Performance">Final hull, Salvage, and deck forging metrics.</param>
/// <param name="Build">Relics and final deck cards carried when the run ended.</param>
/// <param name="CompletedAtUtc">When the run ended.</param>
public sealed record RunHistoryEntry(
    RunIdentity Identity,
    RunOutcome Outcome,
    RunPerformance Performance,
    RunBuildSummary Build,
    DateTimeOffset CompletedAtUtc);
