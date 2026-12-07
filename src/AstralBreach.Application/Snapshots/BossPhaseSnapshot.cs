using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A boss unit's live phase progress: its 1-based phase number, total phases, the name of its current escalated
/// phase (null in Phase 1), the HP fraction and name of its next threshold (null at final phase), all defined
/// threshold fractions, and the boss's currently active ability computed by the Domain.
/// </summary>
public sealed record BossPhaseSnapshot(
    int PhaseNumber,
    int TotalPhases,
    string? ActivePhaseName,
    double? NextThresholdPercent,
    string? NextPhaseName,
    IReadOnlyList<double> Thresholds,
    AbilityDefinition? ActiveAbility);
