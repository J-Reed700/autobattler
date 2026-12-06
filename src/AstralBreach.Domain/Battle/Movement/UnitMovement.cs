using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>Moves units across the board: a step, a blink, a swap, a dash or a pull.</summary>
internal sealed class UnitMovement(BattleRoster roster, UnitShifts shifts, BattleTimeline timeline, IDomainEventBus bus)
{
    /// <summary>A unit's own move onto <paramref name="destination"/>.</summary>
    public bool TryMove(UnitId unitId, HexCoord destination)
    {
        HexCoord? origin = roster.PositionOf(unitId);
        if (roster.FindLiving(unitId) is not { IsImmovable: false } || !origin.HasValue || !roster.Grid.TryMove(unitId, destination))
        {
            return false;
        }

        bus.Publish(new UnitMovedEvent(timeline.CurrentTick, unitId, origin.Value, destination));
        return true;
    }

    public bool TryBlink(UnitId unitId, HexCoord destination)
    {
        HexCoord? origin = roster.PositionOf(unitId);
        if (roster.FindLiving(unitId) is not { IsImmovable: false } || !origin.HasValue || !roster.Grid.TryMove(unitId, destination))
        {
            return false;
        }

        bus.Publish(new UnitBlinkedEvent(timeline.CurrentTick, unitId, origin.Value, destination));
        return true;
    }

    /// <summary>Two living units on the board trade hexes, and each has shifted.</summary>
    public bool TrySwap(UnitId unitA, UnitId unitB)
    {
        if (unitA == unitB)
        {
            return false;
        }

        HexCoord? hexA = roster.PositionOf(unitA);
        HexCoord? hexB = roster.PositionOf(unitB);
        if (roster.FindLiving(unitA) is not { IsImmovable: false } ||
            roster.FindLiving(unitB) is not { IsImmovable: false } ||
            !hexA.HasValue || !hexB.HasValue ||
            !roster.Grid.TrySwap(unitA, unitB))
        {
            return false;
        }

        shifts.Notify(unitA, hexA.Value, hexB.Value, wasForced: false);
        shifts.Notify(unitB, hexB.Value, hexA.Value, wasForced: false);
        return true;
    }

    /// <summary>A unit dashes up to <paramref name="maxSteps"/> open hexes toward <paramref name="towardHex"/> of its own accord.</summary>
    public bool TryDashToward(UnitId unitId, HexCoord towardHex, int maxSteps) => StepToward(unitId, towardHex, maxSteps, wasForced: false);

    /// <summary>A unit is pulled up to <paramref name="distance"/> open hexes toward <paramref name="towardHex"/>.</summary>
    public bool TryPullToward(UnitId unitId, HexCoord towardHex, int distance) => StepToward(unitId, towardHex, distance, wasForced: true);

    /// <summary>Steps a living unit closer one open hex at a time, stopping when it arrives or no open hex is closer.</summary>
    private bool StepToward(UnitId unitId, HexCoord towardHex, int steps, bool wasForced)
    {
        HexCoord? origin = roster.PositionOf(unitId);
        if (roster.FindLiving(unitId) is not { IsImmovable: false } || !origin.HasValue || steps <= 0)
        {
            return false;
        }

        HexCoord current = origin.Value;
        for (int step = 0; step < steps && current != towardHex; step++)
        {
            HexCoord? next = DashPath.BestOpenStepToward(current, towardHex, roster.Grid.IsInBounds, roster.Grid.IsOccupied);
            if (!next.HasValue || !roster.Grid.TryMove(unitId, next.Value))
            {
                break;
            }

            current = next.Value;
        }

        if (current == origin.Value)
        {
            return false;
        }

        shifts.Notify(unitId, origin.Value, current, wasForced);
        return true;
    }
}
