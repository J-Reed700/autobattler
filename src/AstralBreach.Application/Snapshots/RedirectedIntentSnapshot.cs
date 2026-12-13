using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>An enemy unit whose target would redirect onto a previewed player deployment.</summary>
public sealed record RedirectedIntentSnapshot(
    UnitId EnemyUnitId,
    HexCoord EnemyPosition,
    UnitId? PreviousTargetId,
    TargetReason NewReason);
