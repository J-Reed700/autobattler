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
        return priority switch
        {
            TargetingPriority.CommanderHunter when CommanderScreening.FindCommander(enemies) is { } commander
                => PickClosestTo(pool, commander),
            TargetingPriority.LowestHp => PickLowestEffectiveHp(pool),
            TargetingPriority.Nearest or TargetingPriority.Furthest or TargetingPriority.HighestMana or TargetingPriority.CommanderHunter
                => PickFurthestFrom(pool, actor),
            _ => throw new ArgumentOutOfRangeException(nameof(actor), priority, "Unhandled targeting priority.")
        };
    }

    private static PositionedUnit PickClosestTo(IReadOnlyList<PositionedUnit> pool, PositionedUnit commander)
    {
        PositionedUnit best = pool[0];
        (int Dist, UnitId Id) bestKey = (best.DistanceTo(commander), best.Unit.Id);
        for (int i = 1; i < pool.Count; i++)
        {
            PositionedUnit candidate = pool[i];
            var key = (candidate.DistanceTo(commander), candidate.Unit.Id);
            if (key.CompareTo(bestKey) < 0)
            {
                best = candidate;
                bestKey = key;
            }
        }

        return best;
    }

    private static PositionedUnit PickLowestEffectiveHp(IReadOnlyList<PositionedUnit> pool)
    {
        PositionedUnit best = pool[0];
        (int Hp, UnitId Id) bestKey = (best.Unit.EffectiveHp, best.Unit.Id);
        for (int i = 1; i < pool.Count; i++)
        {
            PositionedUnit candidate = pool[i];
            var key = (candidate.Unit.EffectiveHp, candidate.Unit.Id);
            if (key.CompareTo(bestKey) < 0)
            {
                best = candidate;
                bestKey = key;
            }
        }

        return best;
    }

    private static PositionedUnit PickFurthestFrom(IReadOnlyList<PositionedUnit> pool, PositionedUnit actor)
    {
        PositionedUnit best = pool[0];
        (int NegDist, UnitId Id) bestKey = (-actor.DistanceTo(best), best.Unit.Id);
        for (int i = 1; i < pool.Count; i++)
        {
            PositionedUnit candidate = pool[i];
            var key = (-actor.DistanceTo(candidate), candidate.Unit.Id);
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
        IReadOnlyList<HexCoord> candidates = UnitNeighbors.Around(grid, anchor);

        HexCoord? best = null;
        (int TauntRank, int NegBulwarkDist, int NegForwardCol, HexCoord Hex) bestKey = default;
        for (int i = 0; i < candidates.Count; i++)
        {
            HexCoord hex = candidates[i];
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
