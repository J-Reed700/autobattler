using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>The opponent a living unit currently selects, why it picked that target, and whether it can reach it now.</summary>
public sealed record UnitTargetSnapshot(
    UnitId TargetUnitId,
    HexCoord TargetPosition,
    TargetReason Reason,
    bool IsLocked,
    bool IsInRange,
    bool WillCastAbilitySoon);
