using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Tactical targeting AI: direct Bulwark Taunt, Commander screening behind surviving allies, Bulwark leader-defense
/// peel, dynamic combat threat with hysteresis, role/lethal utility scoring, and adjacent Bulwark Bodyguard
/// interception.
/// </summary>
public sealed class TargetingPolicyResolver : ITargetingPolicy
{
    private readonly NearestTargetingPolicy _nearest = new();
    private readonly LowestHpTargetingPolicy _lowestHp = new();
    private readonly FurthestTargetingPolicy _furthest = new();
    private readonly HighestManaTargetingPolicy _highestMana = new();
    private readonly CommanderHunterTargetingPolicy _commanderHunter = new();

    public TargetSelection? SelectTarget(TargetingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Enemies.Count == 0)
        {
            return null;
        }

        if (BulwarkInterception.FindDirectTaunt(context.Actor, context.Enemies) is { } taunted)
        {
            return taunted;
        }

        IReadOnlyList<PositionedUnit> eligible = CommanderScreening.Filter(context.Actor.Unit, context.Enemies);
        TargetSelection? picked = BulwarkCommanderDefense.TrySelectTarget(context.Actor, eligible, context.Allies, context.Threat)
            ?? ThreatTargetEvaluator.TrySelectByThreat(context, eligible)
            ?? PolicyFor(context.Actor.Unit.TargetingPriority)
                .SelectTarget(new TargetingContext(context.Actor, eligible, context.Allies, context.Threat));

        return picked.HasValue
            ? BulwarkInterception.GuardIfProtected(context.Actor, picked.Value, context.Enemies)
            : null;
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
