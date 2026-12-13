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
    private readonly List<UnitId> _arrivalOrder = [];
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

    /// <summary>Every unit the battle has placed, alive or dead, in id order.</summary>
    public IReadOnlyList<Unit> GetAll() => [.. _units.Values.OrderBy(unit => unit.Id)];

    /// <summary>The living units of <paramref name="faction"/>, or of both sides when it is null, in arrival order.</summary>
    public IReadOnlyList<Unit> GetAlive(Faction? faction)
    {
        var list = new List<Unit>(_arrivalOrder.Count);
        foreach (UnitId id in _arrivalOrder)
        {
            Unit unit = _units[id];
            if (unit.IsAlive && (!faction.HasValue || unit.Faction == faction.Value))
            {
                list.Add(unit);
            }
        }

        return list;
    }

    /// <summary>The living units of <paramref name="faction"/> paired with the hex each currently stands on.</summary>
    public IReadOnlyList<PositionedUnit> PositionedAlive(Faction faction) =>
        [.. GetAlive(faction).Where(unit => PositionOf(unit.Id).HasValue).Select(unit => new PositionedUnit(unit, PositionOf(unit.Id)!.Value))];

    /// <summary>The enemy's leader: its first living boss or commander; null when none lives.</summary>
    public Unit? EnemyLeader() => GetAlive(Faction.Enemy).FirstOrDefault(unit => unit.IsLeader);

    public HexCoord? PositionOf(UnitId id) => Grid.GetUnitPosition(id);

    /// <summary>Whether any hex occupied by <paramref name="unit"/> stands on the frontline.</summary>
    public bool IsOnFrontline(Unit unit) =>
        PositionOf(unit.Id).HasValue && Grid.OccupiedHexesOf(unit.Id).Any(Grid.IsOnFrontline);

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
        _arrivalOrder.Add(unitId);
        return unit;
    }

    /// <summary>Takes a dead unit off the board, freeing its hex.</summary>
    public void RemoveFromBoard(UnitId id) => Grid.Remove(id);
}
