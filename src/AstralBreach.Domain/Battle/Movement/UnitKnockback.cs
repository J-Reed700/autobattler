using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>
/// Knocks a unit back across the board until it has gone its distance or hits a wall or a unit. A collision hurts the
/// knocked unit and the unit it hits, more under the player's Kinetic synergy when the player caused it.
/// </summary>
internal sealed class UnitKnockback(
    BattleRoster roster,
    PlayerSynergies synergies,
    UnitShifts shifts,
    UnitEffects effects,
    DamageResolver damage)
{
    /// <summary>Knocks a living unit back away from <paramref name="awayFromHex"/>; returns 1 when it collided, else 0.</summary>
    public int Knockback(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusType? collisionStatus,
        int collisionStatusStacks)
    {
        Unit? target = roster.FindLiving(targetId);
        HexCoord? origin = roster.PositionOf(targetId);
        if (target is null || !origin.HasValue || distance <= 0)
        {
            return 0;
        }

        HexCoord direction = PushDirection(awayFromHex, origin.Value, target.Faction);
        (HexCoord stoppedAt, bool collided, UnitId? blockerId) = Slide(targetId, origin.Value, direction, distance);
        shifts.Notify(targetId, origin.Value, stoppedAt, wasForced: true);
        if (!collided)
        {
            return 0;
        }

        int damageEach = CollisionDamage(sourceId, target, collisionDamage);
        Collide(sourceId, target, damageEach, collisionStatus, collisionStatusStacks);
        if (blockerId.HasValue && roster.FindLiving(blockerId.Value) is Unit blocker)
        {
            Collide(sourceId, blocker, damageEach, collisionStatus, collisionStatusStacks);
        }

        return 1;
    }

    /// <summary>Slides the unit hex by hex; it stops short of a wall or a unit, which it has collided with.</summary>
    private (HexCoord StoppedAt, bool Collided, UnitId? BlockerId) Slide(UnitId unitId, HexCoord origin, HexCoord direction, int distance)
    {
        HexCoord current = origin;
        for (int step = 0; step < distance; step++)
        {
            HexCoord next = current.Add(direction);
            if (!roster.Grid.IsInBounds(next))
            {
                return (current, true, null);
            }

            UnitId? occupantId = roster.Grid.GetOccupant(next);
            if (occupantId.HasValue)
            {
                return (current, true, occupantId);
            }

            if (!roster.Grid.TryMove(unitId, next))
            {
                return (current, true, null);
            }

            current = next;
        }

        return (current, false, null);
    }

    /// <summary>
    /// The player's Kinetic synergy strengthens a collision the player caused: one by a player unit, or one with no
    /// source that knocked an enemy.
    /// </summary>
    private int CollisionDamage(UnitId? sourceId, Unit target, int collisionDamage)
    {
        Unit? source = sourceId.HasValue ? roster.Find(sourceId.Value) : null;
        bool causedByPlayer = source is not null ? source.Faction == Faction.Player : target.Faction == Faction.Enemy;
        double multiplier = causedByPlayer ? TraitSynergyService.GetKineticCollisionDamageMultiplier(synergies.Active) : 1.0;
        return collisionDamage > 0 ? (int)Math.Round(collisionDamage * multiplier) : 0;
    }

    /// <summary>The collision hurts a unit that is still standing and then afflicts it if it still stands.</summary>
    private void Collide(UnitId? sourceId, Unit unit, int collisionDamage, StatusType? status, int stacks)
    {
        damage.Deal(sourceId, unit.Id, collisionDamage, DamageType.Kinetic, isAbilityDamage: true, allowCrit: false);
        if (status.HasValue)
        {
            effects.ApplyStatus(sourceId, unit.Id, status.Value, stacks);
        }
    }

    /// <summary>
    /// The board direction most nearly away from <paramref name="awayFromHex"/>, the first listed of equals. A unit
    /// knocked from its own hex is driven back toward its own side's edge.
    /// </summary>
    private static HexCoord PushDirection(HexCoord awayFromHex, HexCoord targetHex, Faction targetFaction)
    {
        if (awayFromHex == targetHex)
        {
            return targetFaction switch
            {
                Faction.Enemy => new HexCoord(1, 0),
                Faction.Player => new HexCoord(-1, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(targetFaction), targetFaction, "A unit fights for the player or the enemy."),
            };
        }

        int dq = targetHex.Q - awayFromHex.Q;
        int dr = targetHex.R - awayFromHex.R;
        int ds = targetHex.S - awayFromHex.S;
        HexCoord best = HexCoord.Directions[0];
        int bestDot = int.MinValue;
        foreach (HexCoord direction in HexCoord.Directions)
        {
            int dot = (dq * direction.Q) + (dr * direction.R) + (ds * direction.S);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = direction;
            }
        }

        return best;
    }
}
