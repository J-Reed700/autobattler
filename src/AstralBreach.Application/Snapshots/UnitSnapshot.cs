using System.Collections.Immutable;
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
    UnitLoadoutSnapshot Loadout)
{
    /// <summary>How many hexes the unit occupies, anchored at <see cref="Position"/>.</summary>
    public UnitFootprint Footprint { get; init; } = UnitFootprint.Single;

    /// <summary>Every board hex occupied by this unit.</summary>
    public ImmutableArray<HexCoord> OccupiedHexes => UnitFootprints.OccupiedHexes(Footprint, Position);
}
