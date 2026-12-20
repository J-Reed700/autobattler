using System.Collections.Immutable;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The battle's units and where they stand: every unit the battle has placed, in the order it arrived, and the board
/// they stand on. A unit keeps its id and its place in the roster after it dies; it leaves the board when its death
/// is handled.
/// </summary>
internal sealed class BattleRoster(BattlefieldGrid grid)
{
    private readonly Dictionary<UnitId, Unit> _units = [];
    private readonly List<Unit> _roster = [];
    private int _nextUnitIdValue = 1;

    public BattlefieldGrid Grid { get; } = grid;

    /// <summary>The unit with <paramref name="id"/>, alive or dead.</summary>
    /// <exception cref="KeyNotFoundException">The battle never gave out <paramref name="id"/>.</exception>
    public Unit Get(UnitId id) =>
        _units.TryGetValue(id, out Unit? unit) ? unit : throw new KeyNotFoundException($"The battle has no unit {id.Value}.");

    /// <summary>The unit with <paramref name="id"/> while it is alive; null for a dead unit.</summary>
    /// <exception cref="KeyNotFoundException">The battle never gave out <paramref name="id"/>.</exception>
    public Unit? FindLiving(UnitId id)
    {
        Unit unit = Get(id);
        return unit.IsAlive ? unit : null;
    }

    /// <summary>
    /// The living units of <paramref name="faction"/> on the six hexes around <paramref name="hex"/>, in id order.
    /// </summary>
    public IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction) => FactionNeighbours.Living(Grid, Get, hex, faction);

    /// <summary>
    /// Every unit the battle has placed so far, alive or dead, in id (arrival) order: a copy, so a unit placed later is
    /// not added to a list already handed out.
    /// </summary>
    public IReadOnlyList<Unit> GetAll() => [.. _roster];

    /// <summary>The living units of <paramref name="faction"/>, or of both sides when it is null, in arrival (id) order.</summary>
    public IReadOnlyList<Unit> GetAlive(Faction? faction)
    {
        var list = new List<Unit>(_roster.Count);
        for (int i = 0; i < _roster.Count; i++)
        {
            Unit unit = _roster[i];
            if (unit.IsAlive && (!faction.HasValue || unit.Faction == faction.Value))
            {
                list.Add(unit);
            }
        }

        return list;
    }

    /// <summary>
    /// The living units of <paramref name="faction"/> standing on the board, optionally excluding one unit, in id order.
    /// A living unit off the board is left out; <see cref="GetPlacedAlive"/> is for callers to whom that is a fault.
    /// </summary>
    public List<PositionedUnit> GetPositionedAlive(Faction faction, UnitId? excluding = null)
    {
        var list = new List<PositionedUnit>(_roster.Count);
        for (int i = 0; i < _roster.Count; i++)
        {
            Unit unit = _roster[i];
            if (unit.IsAlive &&
                unit.Faction == faction &&
                unit.Id != excluding &&
                Grid.GetUnitPosition(unit.Id) is { } pos)
            {
                list.Add(new PositionedUnit(unit, pos));
            }
        }

        return list;
    }

    /// <summary>
    /// The living units of <paramref name="faction"/> with the hexes they stand on, in id order. Every living unit
    /// stands on the board (see <see cref="PositionOfPlaced"/>), so one that does not is a fault, not left out.
    /// </summary>
    /// <exception cref="InvalidOperationException">A living unit of <paramref name="faction"/> is not on the board.</exception>
    public List<PositionedUnit> GetPlacedAlive(Faction faction)
    {
        var list = new List<PositionedUnit>(_roster.Count);
        for (int i = 0; i < _roster.Count; i++)
        {
            Unit unit = _roster[i];
            if (unit.IsAlive && unit.Faction == faction)
            {
                list.Add(new PositionedUnit(unit, PositionOfPlaced(unit)));
            }
        }

        return list;
    }

    /// <summary>The enemy's leader: its first living boss or commander; null when none lives.</summary>
    public Unit? EnemyLeader()
    {
        for (int i = 0; i < _roster.Count; i++)
        {
            Unit unit = _roster[i];
            if (unit.IsAlive && unit.Faction == Faction.Enemy && unit.IsLeader)
            {
                return unit;
            }
        }

        return null;
    }

    public HexCoord? PositionOf(UnitId id) => Grid.GetUnitPosition(id);

    /// <summary>Whether any hex occupied by <paramref name="unit"/> stands on the frontline.</summary>
    public bool IsOnFrontline(Unit unit)
    {
        if (Grid.GetUnitPosition(unit.Id) is not { } anchor)
        {
            return false;
        }

        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(Grid.FootprintOf(unit.Id));
        for (int i = 0; i < offsets.Length; i++)
        {
            if (Grid.IsOnFrontline(anchor.Add(offsets[i])))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The hex <paramref name="unit"/> stands on. A unit stands on the board from its arrival until its death is
    /// handled, and nothing asks this of a unit whose death has been handled, so a unit that is missing is a fault.
    /// </summary>
    public HexCoord PositionOfPlaced(Unit unit) =>
        Grid.GetUnitPosition(unit.Id) ?? throw new InvalidOperationException($"Unit {unit.Id.Value} ({unit.Definition.Id}) is not on the board.");

    /// <summary>
    /// Places a new unit on <paramref name="arrival"/>'s hex with <paramref name="stats"/>, the stats it enters with, and
    /// returns it; returns null when the hex is off the board or taken. An id is issued only to a unit that is placed.
    /// </summary>
    public Unit? TryPlace(UnitArrival arrival, UnitStats stats)
    {
        var unitId = new UnitId(_nextUnitIdValue);
        if (!Grid.TryPlace(unitId, arrival.Position, arrival.Definition.Profile.Footprint))
        {
            return null;
        }

        _nextUnitIdValue++;

        var unit = new Unit(unitId, arrival.Definition, arrival.Faction, arrival.SourceCardId, arrival.StartingHp, stats);
        _units[unitId] = unit;
        _roster.Add(unit);
        return unit;
    }

    /// <summary>Takes a dead unit off the board, freeing its hex.</summary>
    public void RemoveFromBoard(UnitId id) => Grid.Remove(id);
}
