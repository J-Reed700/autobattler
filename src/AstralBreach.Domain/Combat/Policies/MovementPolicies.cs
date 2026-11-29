using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

public enum MovementActionType
{
    Stay = 0,
    Step = 1,
    Blink = 2
}

public readonly record struct MovementDecision(MovementActionType Action, HexCoord? Destination = null)
{
    public static MovementDecision Stay => new(MovementActionType.Stay);
    public static MovementDecision StepTo(HexCoord hex) => new(MovementActionType.Step, hex);
    public static MovementDecision BlinkTo(HexCoord hex) => new(MovementActionType.Blink, hex);
}

public interface IMovementPolicy
{
    MovementArchetype Archetype { get; }
    MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null);
}

public interface IMovementPolicyResolver
{
    MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null);
}

public sealed class VanguardMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Vanguard;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}

public sealed class BulwarkMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Bulwark;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}

public sealed class SwarmMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Swarm;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}

public sealed class AnchorMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Anchor;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null) => MovementDecision.Stay;
}

/// <summary>
/// Phase-Stalkers teleport behind the furthest enemy backliner at the start of their first active pulse.
/// </summary>
public sealed class PhaseStalkerMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.PhaseStalker;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        if (!actor.HasPerformedOpeningBlink && enemies.Count > 0)
        {
            (Unit _, HexCoord anchorPos) = enemies
                .OrderByDescending(e => actorPos.DistanceTo(e.Pos))
                .ThenBy(e => e.Unit.Id)
                .First();

            // Prefer an open hex adjacent to the backline target on the far side (highest col for player, lowest for enemy).
            HexCoord? blinkDest = grid.GetValidNeighbors(anchorPos)
                .Where(h => !grid.IsOccupied(h))
                .OrderByDescending(h => actor.Faction == Faction.Player ? h.ToOffset().Col : -h.ToOffset().Col)
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (blinkDest.HasValue)
            {
                return MovementDecision.BlinkTo(blinkDest.Value);
            }
        }

        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}

/// <summary>
/// Skirmishers fight at range and sidestep 1 hex away if an enemy enters melee distance (1) when dash is off cooldown.
/// </summary>
public sealed class SkirmisherMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Skirmisher;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        bool threatenedInMelee = enemies.Any(e => actorPos.DistanceTo(e.Pos) == 1);
        if (threatenedInMelee && actor.SkirmishDashCooldownTicks <= 0)
        {
            HexCoord? retreatHex = grid.GetValidNeighbors(actorPos)
                .Where(h => !grid.IsOccupied(h))
                .OrderByDescending(h => enemies.Min(e => h.DistanceTo(e.Pos)))
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (retreatHex.HasValue && enemies.Min(e => retreatHex.Value.DistanceTo(e.Pos)) > 1)
            {
                return MovementDecision.StepTo(retreatHex.Value);
            }
        }

        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}

/// <summary>
/// Commanders anchor in the backline while allies survive, kite away from nearby threats,
/// and cautiously edge into max attack range only when no allied frontline remains.
/// </summary>
public sealed class CommanderBacklineMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Skirmisher;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(enemies);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(pathfinder);

        if (enemies.Count == 0)
        {
            return MovementDecision.Stay;
        }

        int nearestEnemyDist = enemies.Min(e => actorPos.DistanceTo(e.Pos));

        // Step 1 — Self-Preservation Kiting (Threatened)
        int dangerRadius = (actor.CurrentHp * 100 <= actor.Stats.MaxHp * 60) ? 2 : 1;
        if (nearestEnemyDist <= dangerRadius)
        {
            var openNeighbors = grid.GetValidNeighbors(actorPos)
                .Where(h => !grid.IsOccupied(h))
                .Select(h => (Hex: h, MinDist: enemies.Min(e => h.DistanceTo(e.Pos))))
                .OrderByDescending(candidate => candidate.MinDist)
                .ThenByDescending(candidate => actor.Faction == Faction.Player ? -candidate.Hex.ToOffset().Col : candidate.Hex.ToOffset().Col)
                .ThenBy(candidate => candidate.Hex)
                .ToList();

            if (openNeighbors.Count > 0 && openNeighbors[0].MinDist > nearestEnemyDist)
            {
                return MovementDecision.StepTo(openNeighbors[0].Hex);
            }
        }

        // Step 2 — Hold Position When Already In Attack Range
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        // Step 3 — NEVER Charge Ahead of Surviving Allies / Stay in Backline
        bool hasAlliedFrontline = allies is { Count: > 0 } &&
            allies.Any(a => a.Unit.Id != actor.Id && a.Unit.IsAlive && a.Unit.Definition.UnitClass != UnitClass.Banner);

        if (hasAlliedFrontline)
        {
            return MovementDecision.Stay;
        }

        if (nearestEnemyDist > actor.Stats.Range)
        {
            HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
            if (next.HasValue && enemies.Min(e => next.Value.DistanceTo(e.Pos)) >= Math.Max(2, actor.Stats.Range))
            {
                return MovementDecision.StepTo(next.Value);
            }
        }

        return MovementDecision.Stay;
    }
}

public sealed class MovementPolicyResolver : IMovementPolicyResolver
{
    private readonly IHexPathfinder _pathfinder;
    private readonly Dictionary<MovementArchetype, IMovementPolicy> _policies;
    private readonly IMovementPolicy _fallback = new VanguardMovementPolicy();
    private readonly CommanderBacklineMovementPolicy _commanderPolicy = new();

    public MovementPolicyResolver(IHexPathfinder pathfinder, IEnumerable<IMovementPolicy>? policies = null)
    {
        _pathfinder = pathfinder ?? throw new ArgumentNullException(nameof(pathfinder));

        IEnumerable<IMovementPolicy> source = policies ??
        [
            new VanguardMovementPolicy(),
            new BulwarkMovementPolicy(),
            new SwarmMovementPolicy(),
            new AnchorMovementPolicy(),
            new PhaseStalkerMovementPolicy(),
            new SkirmisherMovementPolicy()
        ];

        _policies = source.ToDictionary(p => p.Archetype);
    }

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (actor.IsImmobile || actor.Statuses.IsFrozen)
        {
            return MovementDecision.Stay;
        }

        if (actor.IsCommander)
        {
            return _commanderPolicy.DecideMove(actor, actorPos, target, targetPos, enemies, grid, _pathfinder, allies);
        }

        IMovementPolicy policy = _policies.TryGetValue(actor.Definition.MovementArchetype, out IMovementPolicy? found)
            ? found
            : _fallback;

        return policy.DecideMove(actor, actorPos, target, targetPos, enemies, grid, _pathfinder, allies);
    }
}
