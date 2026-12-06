using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Deployment;

/// <summary>
/// The player's second thoughts in a Command Phase: until the clash begins, a unit deployed in this phase may move to
/// another hex of the deploy zone, or trade hexes with another unit deployed in this phase.
/// </summary>
internal sealed class Repositioning(BattleRoster roster, PlayerDeployZone zone, BattleTimeline timeline, IDomainEventBus bus)
{
    private readonly HashSet<UnitId> _deployedThisPhase = [];

    /// <summary>Notes a player unit that has just arrived, which may be repositioned when it arrived in a Command Phase.</summary>
    public void Track(Unit unit)
    {
        if (!unit.IsCommander && timeline.IsCommandPhaseInProgress)
        {
            _deployedThisPhase.Add(unit.Id);
        }
    }

    public void Forget(UnitId unitId) => _deployedThisPhase.Remove(unitId);

    public void ClearPhase() => _deployedThisPhase.Clear();

    public bool CanReposition(UnitId unitId)
    {
        if (!timeline.IsCommandPhaseInProgress || !_deployedThisPhase.Contains(unitId))
        {
            return false;
        }

        Unit? unit = roster.FindLiving(unitId);
        return unit is not null &&
               unit.Faction == Faction.Player &&
               !unit.IsCommander &&
               !unit.IsImmovable &&
               roster.PositionOf(unitId).HasValue;
    }

    /// <summary>
    /// Whether <paramref name="unitId"/> may move to <paramref name="destination"/>: an open hex of the zone, or the hex
    /// of another repositionable unit when each hex stays in the zone once the two have traded.
    /// </summary>
    public bool IsValidDestination(UnitId unitId, HexCoord destination)
    {
        if (!CanReposition(unitId) || !roster.Grid.IsInBounds(destination))
        {
            return false;
        }

        HexCoord? origin = roster.PositionOf(unitId);
        if (!origin.HasValue || origin.Value == destination)
        {
            return false;
        }

        UnitId? occupantId = roster.Grid.GetOccupant(destination);
        if (!occupantId.HasValue)
        {
            return zone.Contains(destination, ignoringUnitId: unitId);
        }

        return occupantId.Value != unitId &&
               CanReposition(occupantId.Value) &&
               zone.Contains(destination, ignoringUnitId: unitId) &&
               zone.Contains(origin.Value, ignoringUnitId: occupantId.Value);
    }

    /// <summary>Moves or trades the unit as <see cref="IsValidDestination"/> allows and reports each move; the caller delivers the reports.</summary>
    public bool TryReposition(UnitId unitId, HexCoord destination)
    {
        if (!IsValidDestination(unitId, destination))
        {
            return false;
        }

        HexCoord origin = roster.PositionOf(unitId)!.Value;
        UnitId? occupantId = roster.Grid.GetOccupant(destination);
        if (!occupantId.HasValue)
        {
            return roster.Grid.TryMove(unitId, destination) && Moved(unitId, origin, destination);
        }

        UnitId otherId = occupantId.Value;
        return roster.Grid.TrySwap(unitId, otherId) && Moved(unitId, origin, destination) && Moved(otherId, destination, origin);
    }

    private bool Moved(UnitId unitId, HexCoord from, HexCoord to)
    {
        bus.Publish(new UnitMovedEvent(timeline.CurrentTick, unitId, from, to));
        return true;
    }
}
