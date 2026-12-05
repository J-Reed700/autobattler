using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A unit's moment-to-moment condition: health, shield, mana, statuses, whether the player may still move it this
/// Command Phase, and its boss phase progress when the unit is a multi-phase boss.
/// </summary>
public sealed record UnitConditionSnapshot(
    int CurrentHp,
    int Shield,
    double Mana,
    bool IsFrozen,
    IReadOnlyDictionary<StatusType, int> Statuses,
    bool CanReposition,
    BossPhaseSnapshot? BossPhase = null);
