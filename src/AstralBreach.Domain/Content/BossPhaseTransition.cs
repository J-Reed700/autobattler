using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>What happens the moment a boss crosses into a phase.</summary>
/// <param name="SurgeNextWave">Whether entering this phase immediately launches the next pending wave.</param>
/// <param name="ClearThreat">Whether the boss drops its accumulated aggro and current target lock on shifting.</param>
/// <param name="SquadOrder">The focus-fire order broadcast to the enemy squad upon shifting.</param>
public sealed record BossPhaseTransition(
    bool SurgeNextWave,
    bool ClearThreat,
    BossSquadOrder SquadOrder);
