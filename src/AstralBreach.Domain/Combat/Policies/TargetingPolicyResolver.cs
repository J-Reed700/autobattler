using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Resolves unit targeting while enforcing Bulwark Taunt within 2 hexes.
/// </summary>
public sealed class TargetingPolicyResolver : ITargetingPolicy
{
    public const int BulwarkTauntRadius = 2;

    private readonly NearestTargetingPolicy _nearest = new();
    private readonly LowestHpTargetingPolicy _lowestHp = new();
    private readonly FurthestTargetingPolicy _furthest = new();
    private readonly HighestManaTargetingPolicy _highestMana = new();
    private readonly CommanderHunterTargetingPolicy _commanderHunter = new();

    public PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        ArgumentNullException.ThrowIfNull(enemies);

        // Bulwark units project Taunt within 2 hexes, overriding non-taunt targeting.
        var nearbyBulwarks = enemies
            .Where(e => e.Unit.Definition.Profile.MovementArchetype == MovementArchetype.Bulwark &&
                        actor.Pos.DistanceTo(e.Pos) <= BulwarkTauntRadius)
            .OrderBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .ToList();

        if (nearbyBulwarks.Count > 0)
        {
            return nearbyBulwarks[0];
        }

        return PolicyFor(actor.Unit.Definition.Profile.TargetingPriority).SelectTarget(actor, enemies);
    }

    private ITargetingPolicy PolicyFor(TargetingPriority priority) => priority switch
    {
        TargetingPriority.Nearest => _nearest,
        TargetingPriority.LowestHp => _lowestHp,
        TargetingPriority.Furthest => _furthest,
        TargetingPriority.HighestMana => _highestMana,
        TargetingPriority.CommanderHunter => _commanderHunter,
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "No targeting policy is mapped for this priority.")
    };
}
