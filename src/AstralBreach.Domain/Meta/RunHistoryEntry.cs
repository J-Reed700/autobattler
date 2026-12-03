using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Immutable summary of a single completed campaign run for meta-progression history.
/// </summary>
/// <param name="Identity">Which run it was.</param>
/// <param name="Outcome">How the run ended.</param>
/// <param name="CompletedAtUtc">When the run ended.</param>
public sealed record RunHistoryEntry(RunIdentity Identity, RunOutcome Outcome, DateTimeOffset CompletedAtUtc);
