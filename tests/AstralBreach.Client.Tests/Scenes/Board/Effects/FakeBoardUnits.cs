using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

/// <summary>
/// The units a test puts on a board, the standard one unless the test names another: standing ones, on the floor of
/// their hex unless placed elsewhere, with their head <see cref="HeadHeight"/> above it, and removed ones where they
/// fell.
/// </summary>
internal sealed class FakeBoardUnits : IBoardUnits
{
    public const float HeadHeight = 1.5f;

    private readonly Dictionary<UnitId, BoardUnit> _standees = [];
    private readonly Dictionary<UnitId, RemovedUnit> _removed = [];

    public FakeBoardUnits()
        : this(BoardGeometry.Standard)
    {
    }

    public FakeBoardUnits(BoardSpace space)
    {
        Space = space;
    }

    public BoardSpace Space { get; }

    public IEnumerable<BoardUnit> Standees => _standees.Values;

    /// <summary>Stands <paramref name="unit"/> on its hex and returns where it stands.</summary>
    public Vector3 Stand(UnitSnapshot unit) => StandAt(unit, Space.FloorOf(unit.Position));

    /// <summary>Stands <paramref name="unit"/>'s standee at <paramref name="position"/>, as one still moving to its hex does.</summary>
    public Vector3 StandAt(UnitSnapshot unit, Vector3 position)
    {
        _standees[unit.Id] = new BoardUnit(unit.Id, position, unit);
        return position;
    }

    public void Remove(UnitId unit, Vector3 position, bool isHighValue) => _removed[unit] = new RemovedUnit(isHighValue, position, UnitFootprint.Single);

    public bool TryGetStandee(UnitId id, out BoardUnit unit) => _standees.TryGetValue(id, out unit);

    public Vector3 HeadOf(UnitId id) => BoardGeometry.Above(_standees[id].Position, HeadHeight);

    public bool TryGetRemoved(UnitId id, out RemovedUnit unit) => _removed.TryGetValue(id, out unit);
}
