using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record EnemyIntentSnapshot(
    UnitId EnemyUnitId,
    HexCoord EnemyPosition,
    UnitId? TargetUnitId,
    HexCoord? TargetPosition,
    int PredictedDamage,
    bool WillCastAbilitySoon,
    TargetReason? Reason);
