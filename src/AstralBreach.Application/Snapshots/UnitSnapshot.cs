using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A living unit on the board: who it is, where it stands, its current condition, its stats and its loadout.</summary>
public sealed record UnitSnapshot(
    UnitId Id,
    Faction Faction,
    HexCoord Position,
    UnitProfileSnapshot Profile,
    UnitConditionSnapshot Condition,
    UnitStatsSnapshot Stats,
    UnitLoadoutSnapshot Loadout);
