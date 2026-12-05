namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A boss unit's live phase progress: its 1-based phase number, total phases, the name of its current escalated
/// phase (null in Phase 1), the HP fraction and name of its next threshold (null at final phase), and all defined
/// threshold fractions.
/// </summary>
public sealed record BossPhaseSnapshot(
    int PhaseNumber,
    int TotalPhases,
    string? ActivePhaseName,
    double? NextThresholdPercent,
    string? NextPhaseName,
    IReadOnlyList<double> Thresholds);
