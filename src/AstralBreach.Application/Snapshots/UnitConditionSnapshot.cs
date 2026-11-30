using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A unit's moment-to-moment condition: health, shield, mana, statuses, and whether the player may still
/// move it this Command Phase.
/// </summary>
public sealed record UnitConditionSnapshot(
    int CurrentHp,
    int Shield,
    double Mana,
    bool IsFrozen,
    IReadOnlyDictionary<StatusType, int> Statuses,
    bool CanReposition);
