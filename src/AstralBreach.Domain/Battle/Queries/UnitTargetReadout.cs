using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>The opponent a living unit currently selects under the battle's targeting policy, and why.</summary>
/// <param name="TargetUnitId">The selected opponent's runtime id.</param>
/// <param name="TargetPosition">The selected opponent's current anchor hex.</param>
/// <param name="Reason">Why the targeting policy chose this target.</param>
/// <param name="IsLocked">Whether the threat table currently holds an active target lock on this opponent.</param>
/// <param name="IsInRange">Whether the unit can reach this target from its current hex.</param>
/// <param name="WillCastAbilitySoon">Whether the unit's mana is at or above the imminent-cast threshold.</param>
public sealed record UnitTargetReadout(
    UnitId TargetUnitId,
    HexCoord TargetPosition,
    TargetReason Reason,
    bool IsLocked,
    bool IsInRange,
    bool WillCastAbilitySoon);
