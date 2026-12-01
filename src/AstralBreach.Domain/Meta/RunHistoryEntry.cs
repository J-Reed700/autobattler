using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Immutable summary of a single completed campaign run for meta-progression history.
/// </summary>
/// <param name="Identity">Which run it was.</param>
/// <param name="CommanderName">The name of the commander that led the run, as it was shown then.</param>
/// <param name="Outcome">How the run ended.</param>
/// <param name="CompletedAtUtc">When the run ended.</param>
public sealed record RunHistoryEntry(RunIdentity Identity, string CommanderName, RunOutcome Outcome, DateTimeOffset CompletedAtUtc);
