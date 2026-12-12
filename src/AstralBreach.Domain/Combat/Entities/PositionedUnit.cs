using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>A unit together with the anchor hex it stands on.</summary>
public readonly record struct PositionedUnit(Unit Unit, HexCoord Pos)
{
    public Unit Unit { get; } = Unit ?? throw new ArgumentNullException(nameof(Unit));

    public UnitFootprint Footprint => Unit.Definition.Profile.Footprint;

    public ImmutableArray<HexCoord> OccupiedHexes => UnitFootprints.OccupiedHexes(Footprint, Pos);

    /// <summary>Minimum hex distance from any occupied hex of this unit to <paramref name="hex"/>.</summary>
    public int DistanceTo(HexCoord hex) => UnitFootprints.DistanceToHex(Footprint, Pos, hex);

    /// <summary>Minimum hex distance between any pair of occupied hexes of this unit and <paramref name="other"/>.</summary>
    public int DistanceTo(PositionedUnit other) => UnitFootprints.DistanceBetween(Footprint, Pos, other.Footprint, other.Pos);

    /// <summary>Whether <paramref name="other"/> stands within this unit's attack range.</summary>
    public bool CanReach(PositionedUnit other) => DistanceTo(other) <= Unit.Stats.Range;
}
