namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>The battle events the harness can raise for a trigger, named as the battle names them.</summary>
internal enum TriggerEvent
{
    /// <summary>A passive trigger, which waits for no event.</summary>
    None,
    AbilityCast,
    AttackExecuted,
    AugmentAttached,
    CommanderDamaged,
    DamageDealt,
    PolarityShifted,
    PulseEnded,
    PulseStarted,
    ShieldGained,
    UnitDeployed,
    UnitDied,
    UnitPromoted,
    UnitShifted
}
