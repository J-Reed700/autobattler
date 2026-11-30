using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

public interface ITargetingPolicy
{
    /// <summary>
    /// Picks one of <paramref name="enemies"/> for <paramref name="actor"/> to act on, or null when none qualifies.
    /// The returned value is the element from <paramref name="enemies"/>, position included.
    /// </summary>
    PositionedUnit? SelectTarget(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies);
}
