using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Events;

public interface IDomainEvent
{
    int Tick { get; }
    string EventKind { get; }
}

public readonly record struct UnitDeployedEvent(
    int Tick,
    UnitId UnitId,
    UnitDefId UnitDefId,
    Faction Faction,
    HexCoord Position) : IDomainEvent
{
    public string EventKind => "UnitDeployed";
}

public readonly record struct UnitPromotedEvent(
    int Tick,
    UnitId UnitId,
    int NewTier,
    HexCoord Position) : IDomainEvent
{
    public string EventKind => "UnitPromoted";
}

public readonly record struct UnitMovedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To) : IDomainEvent
{
    public string EventKind => "UnitMoved";
}

public readonly record struct UnitBlinkedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To) : IDomainEvent
{
    public string EventKind => "UnitBlinked";
}

public readonly record struct AttackExecutedEvent(
    int Tick,
    UnitId AttackerId,
    UnitId TargetId,
    int Damage,
    bool IsCritical) : IDomainEvent
{
    public string EventKind => "AttackExecuted";
}

public readonly record struct DamageDealtEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    HexCoord TargetPosition,
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    DamageType DamageType,
    bool IsAbilityDamage) : IDomainEvent
{
    public string EventKind => "DamageDealt";
}

public readonly record struct ShieldGainedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    int Amount) : IDomainEvent
{
    public string EventKind => "ShieldGained";
}

public readonly record struct HealAppliedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    int Amount) : IDomainEvent
{
    public string EventKind => "HealApplied";
}

public readonly record struct ManaChangedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    double Delta,
    double NewMana) : IDomainEvent
{
    public string EventKind => "ManaChanged";
}

public readonly record struct StatusAppliedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    StatusType Status,
    int StacksAdded,
    bool TriggeredFreeze) : IDomainEvent
{
    public string EventKind => "StatusApplied";
}

public readonly record struct AbilityCastEvent(
    int Tick,
    UnitId CasterId,
    AbilityDefId AbilityId,
    UnitId? PrimaryTargetId) : IDomainEvent
{
    public string EventKind => "AbilityCast";
}

public readonly record struct AugmentAttachedEvent(
    int Tick,
    UnitId TargetUnitId,
    AugmentDefId AugmentId) : IDomainEvent
{
    public string EventKind => "AugmentAttached";
}

public readonly record struct UnitDiedEvent(
    int Tick,
    UnitId UnitId,
    UnitId? KillerId,
    Faction Faction,
    HexCoord LastPosition) : IDomainEvent
{
    public string EventKind => "UnitDied";
}

public readonly record struct CommanderDamagedEvent(
    int Tick,
    UnitId CommanderId,
    int HpDamage,
    int RemainingHp) : IDomainEvent
{
    public string EventKind => "CommanderDamaged";
}

public readonly record struct PulseStartedEvent(
    int Tick,
    int PulseNumber) : IDomainEvent
{
    public string EventKind => "PulseStarted";
}

public readonly record struct PulseEndedEvent(
    int Tick,
    int PulseNumber) : IDomainEvent
{
    public string EventKind => "PulseEnded";
}

public readonly record struct BattleEndedEvent(
    int Tick,
    BattleOutcome Outcome,
    int RemainingCommanderHp) : IDomainEvent
{
    public string EventKind => "BattleEnded";
}

public readonly record struct PolarityShiftedEvent(
    int Tick,
    BattlePolarity NewPolarity,
    int Conduit) : IDomainEvent
{
    public string EventKind => "PolarityShifted";
}

public readonly record struct UnitShiftedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To,
    bool WasForced) : IDomainEvent
{
    public string EventKind => "UnitShifted";
}
