using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Phase-Stalkers teleport behind high-value backliners on their opening pulse, with CommanderHunters diving the
/// Commander while avoiding Bulwark-guarded flanks when an unguarded side exists.
/// </summary>
public sealed class PhaseStalkerMovementPolicy(IMovementPolicy approach) : IMovementPolicy
{
    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        if (!actor.Unit.HasPerformedOpeningBlink && situation.Enemies.Count > 0)
        {
            HexCoord anchorPos = ChooseAnchor(actor, situation.Enemies);
            if (ChooseBlinkHex(actor, anchorPos, situation.Enemies, situation.Grid) is { } blinkDest)
            {
                return MovementDecision.BlinkTo(blinkDest);
            }
        }

        return approach.DecideMove(situation);
    }

    private static HexCoord ChooseAnchor(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        TargetingPriority priority = actor.Unit.Definition.Profile.TargetingPriority;
        if (priority == TargetingPriority.CommanderHunter)
        {
            PositionedUnit? commander = enemies.Where(e => e.Unit.IsCommander).OrderBy(e => e.Unit.Id).Cast<PositionedUnit?>().FirstOrDefault();
            if (commander.HasValue)
            {
                return commander.Value.Pos;
            }
        }

        IReadOnlyList<PositionedUnit> pool = CommanderScreening.Filter(actor.Unit, enemies);
        return priority == TargetingPriority.LowestHp
            ? pool.OrderBy(e => e.Unit.CurrentHp + e.Unit.Shield).ThenBy(e => e.Unit.Id).First().Pos
            : pool.OrderByDescending(e => actor.Pos.DistanceTo(e.Pos)).ThenBy(e => e.Unit.Id).First().Pos;
    }

    private static HexCoord? ChooseBlinkHex(
        PositionedUnit actor,
        HexCoord anchorPos,
        IReadOnlyList<PositionedUnit> enemies,
        IHexGridReadOnly grid)
    {
        List<PositionedUnit> bulwarks = enemies
            .Where(e => e.Unit.Definition.Profile.MovementArchetype == MovementArchetype.Bulwark)
            .ToList();

        return grid.GetValidNeighbors(anchorPos)
            .Where(h => !grid.IsOccupied(h))
            .OrderByDescending(h => IsOutsideBulwarkTaunt(h, bulwarks) ? 1 : 0)
            .ThenByDescending(h => MinBulwarkDistance(h, bulwarks))
            .ThenByDescending(h => actor.Unit.Faction == Faction.Player ? h.ToOffset().Col : -h.ToOffset().Col)
            .ThenBy(h => h)
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }

    private static bool IsOutsideBulwarkTaunt(HexCoord hex, List<PositionedUnit> bulwarks) =>
        bulwarks.All(b => hex.DistanceTo(b.Pos) > ThreatTuning.BulwarkTauntRadius);

    private static int MinBulwarkDistance(HexCoord hex, List<PositionedUnit> bulwarks) =>
        bulwarks.Count == 0 ? int.MaxValue : bulwarks.Min(b => hex.DistanceTo(b.Pos));
}
