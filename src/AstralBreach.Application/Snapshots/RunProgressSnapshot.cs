using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// How far the run has come: the act it is in, the floors it has cleared across its acts (a node's floor once its battle
/// is won or its room is left for the map, so not the one the commander fell on), the battles it has won, what its
/// last room did, and its victory tier once won.
/// </summary>
public sealed record RunProgressSnapshot(
    int ActNumber,
    int TotalActs,
    int FloorsCleared,
    int BattlesWon,
    int ElitesDefeated,
    RoomOutcomeSnapshot? LastOutcome,
    RunVictoryTier VictoryTier);
