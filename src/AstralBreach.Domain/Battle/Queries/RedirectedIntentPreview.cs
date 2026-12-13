using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>An enemy unit whose live targeting would shift onto a newly previewed player unit.</summary>
/// <param name="EnemyUnitId">The enemy unit that would change targets.</param>
/// <param name="EnemyPosition">The enemy's current hex.</param>
/// <param name="PreviousTargetId">Who that enemy targets before the deployment, if anyone.</param>
/// <param name="NewReason">Why the enemy switches onto the previewed unit (e.g. Role or Taunted).</param>
public sealed record RedirectedIntentPreview(
    UnitId EnemyUnitId,
    HexCoord EnemyPosition,
    UnitId? PreviousTargetId,
    TargetReason NewReason);
