using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees;

/// <summary>The units the board shows, as effects and the overlay find them: the roster's standees and the units just removed.</summary>
internal sealed class ShownUnits : IBoardUnits
{
    private readonly StandeeRoster _roster;
    private readonly RemovedUnits _removed;

    public ShownUnits(StandeeRoster roster, RemovedUnits removed)
    {
        _roster = roster;
        _removed = removed;
    }

    public IEnumerable<BoardUnit> Standees => _roster.Units;

    public bool TryGetStandee(UnitId id, out BoardUnit unit) => _roster.TryGetUnit(id, out unit);

    public Vector3 HeadOf(UnitId id) => _roster.StandeeOf(id).HeadWorldPosition;

    public bool TryGetRemoved(UnitId id, out RemovedUnit unit) => _removed.TryGet(id, out unit);
}
