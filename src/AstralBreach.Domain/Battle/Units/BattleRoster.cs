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
    /// <summary>The frontline is the board's middle columns, where the lines first meet.</summary>
    private const int FrontlineFirstColumn = 2;

    private const int FrontlineLastColumn = 4;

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

    /// <summary>The enemy's leader: its first living boss or commander; null when none lives.</summary>
    public Unit? EnemyLeader() => GetAlive(Faction.Enemy).FirstOrDefault(unit => unit.IsBoss || unit.IsCommander);

    public HexCoord? PositionOf(UnitId id) => Grid.GetUnitPosition(id);

    /// <summary>Whether <paramref name="unit"/> stands on the frontline.</summary>
    public bool IsOnFrontline(Unit unit) =>
        PositionOf(unit.Id) is HexCoord hex && hex.ToOffset().Col is >= FrontlineFirstColumn and <= FrontlineLastColumn;

    /// <summary>
    /// The hex <paramref name="unit"/> stands on. A unit stands on the board from its arrival until its death is
    /// handled, and nothing asks this of a unit whose death has been handled, so a unit that is missing is a fault.
    /// </summary>
    public HexCoord PositionOfPlaced(Unit unit) =>
        Grid.GetUnitPosition(unit.Id) ?? throw new InvalidOperationException($"Unit {unit.Id.Value} ({unit.Definition.Id}) is not on the board.");

    /// <summary>
    /// Places a new unit on <paramref name="arrival"/>'s hex with <paramref name="stats"/>, the stats it enters with, and
    /// returns it; returns null when the hex is off the board or taken. The id is spent even when the hex is refused, so
    /// the ids of later units, which battle records and replays carry, stay as they have always been numbered.
    /// </summary>
    public Unit? TryPlace(UnitArrival arrival, UnitStats stats)
    {
        var unitId = new UnitId(_nextUnitIdValue++);
        if (!Grid.TryPlace(unitId, arrival.Position))
        {
            return null;
        }

        var unit = new Unit(unitId, arrival.Definition, arrival.Faction, arrival.SourceCardId, arrival.StartingHp, stats);
        _units[unitId] = unit;
        _arrivalOrder.Add(unitId);
        return unit;
    }

    /// <summary>Takes a dead unit off the board, freeing its hex.</summary>
    public void RemoveFromBoard(UnitId id) => Grid.Remove(id);
}
