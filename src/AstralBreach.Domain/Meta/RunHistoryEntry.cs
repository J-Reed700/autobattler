using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Immutable summary of a single completed campaign run for meta-progression history.
/// </summary>
public sealed record RunHistoryEntry(
    string RunId,
    ulong Seed,
    CommanderDefId CommanderId,
    string CommanderName,
    BattleModeKind Mode,
    int BreachDepth,
    bool Victory,
    int ActReached,
    int BattlesWon,
    int ElitesDefeated,
    DateTimeOffset CompletedAtUtc);
