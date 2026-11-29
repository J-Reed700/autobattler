using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

public interface ITargetingPolicy
{
    TargetingPriority Priority { get; }
    Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies);
}

public interface ITargetingPolicyResolver
{
    Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies);
}

public sealed class NearestTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.Nearest;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}

public sealed class LowestHpTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.LowestHp;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderBy(e => e.Unit.CurrentHp + e.Unit.Shield)
            .ThenBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}

public sealed class FurthestTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.Furthest;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderByDescending(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}

public sealed class HighestManaTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.HighestMana;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderByDescending(e => e.Unit.Mana)
            .ThenBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}

public sealed class CommanderHunterTargetingPolicy : ITargetingPolicy
{
    public TargetingPriority Priority => TargetingPriority.CommanderHunter;

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        return enemies
            .OrderByDescending(e => e.Unit.IsCommander ? 1 : 0)
            .ThenBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Select(e => e.Unit)
            .FirstOrDefault();
    }
}

/// <summary>
/// Resolves unit targeting while enforcing Bulwark Taunt within 2 hexes.
/// </summary>
public sealed class TargetingPolicyResolver : ITargetingPolicyResolver
{
    public const int BulwarkTauntRadius = 2;

    private readonly Dictionary<TargetingPriority, ITargetingPolicy> _policies;
    private readonly ITargetingPolicy _fallback = new NearestTargetingPolicy();

    public TargetingPolicyResolver(IEnumerable<ITargetingPolicy>? policies = null)
    {
        IEnumerable<ITargetingPolicy> source = policies ??
        [
            new NearestTargetingPolicy(),
            new LowestHpTargetingPolicy(),
            new FurthestTargetingPolicy(),
            new HighestManaTargetingPolicy(),
            new CommanderHunterTargetingPolicy()
        ];

        _policies = source.ToDictionary(p => p.Priority);
    }

    public Unit? SelectTarget(Unit actor, HexCoord actorPos, IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(enemies);

        if (enemies.Count == 0)
        {
            return null;
        }

        // Bulwark units project Taunt within 2 hexes, overriding non-taunt targeting.
        var nearbyBulwarks = enemies
            .Where(e => e.Unit.Definition.MovementArchetype == MovementArchetype.Bulwark &&
                        actorPos.DistanceTo(e.Pos) <= BulwarkTauntRadius)
            .OrderBy(e => actorPos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .ToList();

        if (nearbyBulwarks.Count > 0)
        {
            return nearbyBulwarks[0].Unit;
        }

        ITargetingPolicy policy = _policies.TryGetValue(actor.Definition.TargetingPriority, out ITargetingPolicy? found)
            ? found
            : _fallback;

        return policy.SelectTarget(actor, actorPos, enemies);
    }
}
