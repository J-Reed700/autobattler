using System.Collections.Immutable;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>
/// Relocates a unit (including multi-hex immovable units) to a valid anchor hex chosen by strategy, displacing any
/// single-hex occupants on the destination footprint to their nearest valid open hexes deterministically.
/// </summary>
internal sealed class UnitRelocation(
    BattleRoster roster,
    UnitShifts shifts,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public bool TryRelocate(UnitId targetId, RelocateStrategy strategy)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null || !roster.PositionOf(targetId).HasValue)
        {
            return false;
        }

        HexCoord? chosen = ChooseAnchor(target, strategy);
        return chosen.HasValue && RelocateTo(target, chosen.Value);
    }

    private HexCoord? ChooseAnchor(Unit target, RelocateStrategy strategy) => strategy switch
    {
        RelocateStrategy.DensestEnemyRow => ChooseDensestEnemyRow(target),
        RelocateStrategy.FurthestFromEnemies => ChooseFurthestFromEnemies(target),
        _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "Unknown relocate strategy.")
    };

    private HexCoord? ChooseDensestEnemyRow(Unit target)
    {
        List<PositionedUnit> enemies = LivingEnemiesOf(target);
        HexCoord current = roster.PositionOfPlaced(target);
        UnitFootprint footprint = target.Definition.Profile.Footprint;

        return CandidateAnchorsOnOwnSide(target)
            .OrderByDescending(anchor => EnemyRowOverlapCount(footprint, anchor, enemies))
            .ThenBy(anchor => TotalDistanceToEnemies(footprint, anchor, enemies))
            .ThenBy(anchor => anchor == current ? 1 : 0)
            .ThenBy(anchor => anchor)
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }

    private HexCoord? ChooseFurthestFromEnemies(Unit target)
    {
        List<PositionedUnit> enemies = LivingEnemiesOf(target);
        HexCoord current = roster.PositionOfPlaced(target);
        UnitFootprint footprint = target.Definition.Profile.Footprint;

        return CandidateAnchorsOnOwnSide(target)
            .OrderByDescending(anchor => DistanceToNearestEnemy(footprint, anchor, enemies))
            .ThenBy(anchor => anchor == current ? 1 : 0)
            .ThenBy(anchor => anchor)
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }

    private IEnumerable<HexCoord> CandidateAnchorsOnOwnSide(Unit target) =>
        roster.Grid.AllHexes.Where(anchor =>
            roster.Grid.IsInStartingZone(target.Faction, anchor) &&
            CanOccupyWithoutImmovable(target, anchor) &&
            TryPlanDisplacements(target, anchor, out _));

    private bool RelocateTo(Unit target, HexCoord destination)
    {
        HexCoord origin = roster.PositionOfPlaced(target);
        if (destination == origin ||
            !CanOccupyWithoutImmovable(target, destination) ||
            !TryPlanDisplacements(target, destination, out List<(UnitId Id, HexCoord From, HexCoord To)> moves))
        {
            return false;
        }

        CommitRelocation(target, origin, destination, moves);
        return true;
    }

    private void CommitRelocation(
        Unit target,
        HexCoord origin,
        HexCoord destination,
        List<(UnitId Id, HexCoord From, HexCoord To)> moves)
    {
        UnitFootprint footprint = target.Definition.Profile.Footprint;
        roster.Grid.Remove(target.Id);
        foreach ((UnitId id, _, HexCoord to) in moves)
        {
            roster.Grid.RelocateUnit(id, to);
        }

        roster.Grid.PlaceUnit(target.Id, destination, footprint);
        foreach ((UnitId id, HexCoord from, HexCoord to) in moves)
        {
            bus.Publish(new UnitMovedEvent(timeline.CurrentTick, id, from, to));
            shifts.Notify(id, from, to, wasForced: true);
        }

        bus.Publish(new UnitBlinkedEvent(timeline.CurrentTick, target.Id, origin, destination));
        shifts.Notify(target.Id, origin, destination, wasForced: false);
    }

    private bool CanOccupyWithoutImmovable(Unit target, HexCoord anchor)
    {
        ImmutableArray<HexCoord> hexes = UnitFootprints.OccupiedHexes(target.Definition.Profile.Footprint, anchor);
        for (int i = 0; i < hexes.Length; i++)
        {
            HexCoord hex = hexes[i];
            if (!roster.Grid.IsInBounds(hex))
            {
                return false;
            }

            if (roster.Grid.GetOccupant(hex) is UnitId occupant &&
                occupant != target.Id &&
                roster.Get(occupant).IsImmovable)
            {
                return false;
            }
        }

        return true;
    }

    private bool TryPlanDisplacements(
        Unit target,
        HexCoord destination,
        out List<(UnitId Id, HexCoord From, HexCoord To)> moves)
    {
        ImmutableArray<HexCoord> destHexes = UnitFootprints.OccupiedHexes(target.Definition.Profile.Footprint, destination);
        List<UnitId> displaced = DisplacedUnitsAt(target.Id, destHexes);
        moves = new List<(UnitId, HexCoord, HexCoord)>(displaced.Count);
        var reserved = new HashSet<HexCoord>(destHexes);

        foreach (UnitId occupantId in displaced)
        {
            HexCoord from = roster.PositionOfPlaced(roster.Get(occupantId));
            HexCoord? openHex = FindNearestOpenDisplacementHex(from, target.Id, reserved);
            if (!openHex.HasValue)
            {
                return false;
            }

            reserved.Add(openHex.Value);
            moves.Add((occupantId, from, openHex.Value));
        }

        return true;
    }

    private List<UnitId> DisplacedUnitsAt(UnitId relocatingId, ImmutableArray<HexCoord> destHexes)
    {
        var seen = new HashSet<UnitId>();
        var list = new List<UnitId>();
        for (int i = 0; i < destHexes.Length; i++)
        {
            if (roster.Grid.GetOccupant(destHexes[i]) is UnitId occ && occ != relocatingId && seen.Add(occ))
            {
                list.Add(occ);
            }
        }

        list.Sort();
        return list;
    }

    private HexCoord? FindNearestOpenDisplacementHex(HexCoord origin, UnitId vacatingUnitId, HashSet<HexCoord> reserved)
    {
        HexCoord? best = null;
        int bestDist = int.MaxValue;

        foreach (HexCoord hex in roster.Grid.AllHexes)
        {
            if (reserved.Contains(hex))
            {
                continue;
            }

            if (roster.Grid.GetOccupant(hex) is UnitId occupant && occupant != vacatingUnitId)
            {
                continue;
            }

            int dist = origin.DistanceTo(hex);
            if (dist < bestDist || (dist == bestDist && best.HasValue && hex.CompareTo(best.Value) < 0))
            {
                best = hex;
                bestDist = dist;
            }
        }

        return best;
    }

    private List<PositionedUnit> LivingEnemiesOf(Unit target) =>
        roster.GetAlive(target.Faction.Opposing())
            .Select(unit => (Unit: unit, Pos: roster.PositionOf(unit.Id)))
            .Where(pair => pair.Pos.HasValue)
            .Select(pair => new PositionedUnit(pair.Unit, pair.Pos!.Value))
            .ToList();

    private static int EnemyRowOverlapCount(UnitFootprint footprint, HexCoord anchor, List<PositionedUnit> enemies)
    {
        var rows = new HashSet<int>();
        foreach (HexCoord hex in UnitFootprints.OccupiedHexes(footprint, anchor))
        {
            rows.Add(hex.ToOffset().Row);
        }

        return enemies.Count(enemy => enemy.OccupiedHexes.Any(hex => rows.Contains(hex.ToOffset().Row)));
    }

    private static int TotalDistanceToEnemies(UnitFootprint footprint, HexCoord anchor, List<PositionedUnit> enemies)
    {
        int sum = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            sum += UnitFootprints.DistanceBetween(footprint, anchor, enemies[i].Footprint, enemies[i].Pos);
        }

        return sum;
    }

    // With no living enemy every anchor is equally far from one, so the anchor order alone decides.
    private static int DistanceToNearestEnemy(UnitFootprint footprint, HexCoord anchor, List<PositionedUnit> enemies)
    {
        int nearest = int.MaxValue;
        for (int i = 0; i < enemies.Count; i++)
        {
            nearest = Math.Min(nearest, UnitFootprints.DistanceBetween(footprint, anchor, enemies[i].Footprint, enemies[i].Pos));
        }

        return nearest;
    }
}
