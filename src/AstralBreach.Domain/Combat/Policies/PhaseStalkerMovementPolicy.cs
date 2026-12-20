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
            return PickMinAnchor(pool, e => (e.DistanceTo(commander), e.Unit.Id));
        }

        return priority == TargetingPriority.LowestHp
            ? PickMinAnchor(pool, static e => (e.Unit.CurrentHp + e.Unit.Shield, e.Unit.Id))
            : PickMinAnchor(pool, e => (-actor.DistanceTo(e), e.Unit.Id));
    }

    private static PositionedUnit PickMinAnchor(
        IReadOnlyList<PositionedUnit> pool,
        Func<PositionedUnit, (int Score, UnitId Id)> keyOf)
    {
        PositionedUnit best = pool[0];
        (int Score, UnitId Id) bestKey = keyOf(best);
        for (int i = 1; i < pool.Count; i++)
        {
            PositionedUnit candidate = pool[i];
            (int Score, UnitId Id) key = keyOf(candidate);
            if (key.CompareTo(bestKey) < 0)
            {
                best = candidate;
                bestKey = key;
            }
        }

        return best;
    }

    private static HexCoord? ChooseBlinkHex(
        PositionedUnit actor,
        PositionedUnit anchor,
        IReadOnlyList<PositionedUnit> enemies,
        IHexGridReadOnly grid)
    {
        List<PositionedUnit>? bulwarks = Bulwarks(enemies);
        IEnumerable<HexCoord> candidates = grid.GetUnitPosition(anchor.Unit.Id).HasValue
            ? grid.NeighborsOf(anchor.Unit.Id)
            : grid.GetValidNeighbors(anchor.Pos);

        HexCoord? best = null;
        (int TauntRank, int NegBulwarkDist, int NegForwardCol, HexCoord Hex) bestKey = default;
        foreach (HexCoord hex in candidates)
        {
            if (grid.IsOccupied(hex))
            {
                continue;
            }

            // With no Bulwark on the field every hex is unguarded and equally far from one.
            int minBulwarkDist = bulwarks is null ? int.MaxValue : NearestUnitDistance.From(hex, bulwarks);
            int tauntRank = minBulwarkDist > ThreatTuning.BulwarkTauntRadius ? 0 : 1;
            var key = (tauntRank, -minBulwarkDist, -actor.Unit.Faction.ForwardColumn(hex), hex);
            if (!best.HasValue || key.CompareTo(bestKey) < 0)
            {
                best = hex;
                bestKey = key;
            }
        }

        return best;
    }

    private static List<PositionedUnit>? Bulwarks(IReadOnlyList<PositionedUnit> enemies)
    {
        List<PositionedUnit>? bulwarks = null;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].Unit.MovementArchetype == MovementArchetype.Bulwark)
            {
                bulwarks ??= [];
                bulwarks.Add(enemies[i]);
            }
        }

        return bulwarks;
    }
}
