using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>Published when a boss crosses a phase threshold and shifts its stance, waves, or squad order.</summary>
public sealed record BossPhaseShiftedEvent(
    int Tick,
    UnitId BossId,
    UnitDefId BossDefId,
    int PhaseNumber,
    string PhaseName,
    int SurgedWaveCount,
    UnitId? OrderedTargetId) : IDomainEvent;
