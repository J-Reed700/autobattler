using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Phase-Stalkers teleport behind high-value backliners on their opening pulse, avoiding Bulwark-guarded flanks when
/// an unguarded side exists. While non-Commander defenders survive, even CommanderHunters blink behind the defender
/// standing closest to the Commander rather than directly onto the Commander.
/// </summary>
public sealed class PhaseStalkerMovementPolicy(IMovementPolicy approach) : IMovementPolicy
{
    /// <summary>How long a Phase-Stalker stabilizes after its opening blink before moving, attacking, or casting.</summary>
    public static readonly int BlinkRecoveryTicks = BattleTempo.Ticks(1.5);

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        if (!actor.Unit.HasPerformedOpeningBlink && situation.Enemies.Count > 0)
        {
            PositionedUnit anchor = ChooseAnchor(actor, situation.Enemies);
            if (ChooseBlinkHex(actor, anchor, situation.Enemies, situation.Grid) is { } blinkDest)
            {
                return MovementDecision.BlinkTo(blinkDest);
            }
        }

        return approach.DecideMove(situation);
    }

    private static PositionedUnit ChooseAnchor(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        IReadOnlyList<PositionedUnit> pool = CommanderScreening.FilterNonCommanders(enemies);
        TargetingPriority priority = actor.Unit.TargetingPriority;
        if (priority == TargetingPriority.CommanderHunter &&
            CommanderScreening.FindCommander(enemies) is { } commander)
        {
            return pool
                .OrderBy(e => e.DistanceTo(commander))
                .ThenBy(e => e.Unit.Id)
                .First();
        }

        return priority == TargetingPriority.LowestHp
            ? pool.OrderBy(e => e.Unit.CurrentHp + e.Unit.Shield).ThenBy(e => e.Unit.Id).First()
            : pool.OrderByDescending(e => actor.DistanceTo(e)).ThenBy(e => e.Unit.Id).First();
    }

    private static HexCoord? ChooseBlinkHex(
        PositionedUnit actor,
        PositionedUnit anchor,
        IReadOnlyList<PositionedUnit> enemies,
        IHexGridReadOnly grid)
    {
        List<PositionedUnit> bulwarks = enemies
            .Where(e => e.Unit.MovementArchetype == MovementArchetype.Bulwark)
            .ToList();

        IEnumerable<HexCoord> candidates = grid.GetUnitPosition(anchor.Unit.Id).HasValue
            ? grid.NeighborsOf(anchor.Unit.Id)
            : grid.GetValidNeighbors(anchor.Pos);

        return candidates
            .Where(h => !grid.IsOccupied(h))
            .OrderByDescending(h => IsOutsideBulwarkTaunt(h, bulwarks) ? 1 : 0)
            .ThenByDescending(h => MinBulwarkDistance(h, bulwarks))
            .ThenByDescending(h => actor.Unit.Faction == Faction.Player ? h.ToOffset().Col : -h.ToOffset().Col)
            .ThenBy(h => h)
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }

    private static bool IsOutsideBulwarkTaunt(HexCoord hex, List<PositionedUnit> bulwarks) =>
        bulwarks.All(b => b.DistanceTo(hex) > ThreatTuning.BulwarkTauntRadius);

    private static int MinBulwarkDistance(HexCoord hex, List<PositionedUnit> bulwarks) =>
        bulwarks.Count == 0 ? int.MaxValue : bulwarks.Min(b => b.DistanceTo(hex));
}
