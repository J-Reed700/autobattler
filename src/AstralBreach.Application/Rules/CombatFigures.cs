namespace AstralBreach.Application.Rules;

/// <summary>Figures of the combat rules the glossary words.</summary>
/// <param name="TauntRadius">How many hexes away a taunting unit compels enemies to attack it.</param>
/// <param name="ExecuteBossThresholdShare">The share of its threshold an execute needs against a boss.</param>
/// <param name="SkirmisherDashHexes">How many hexes a threatened skirmisher dashes away.</param>
/// <param name="PhaseStalkerBlinkRecoverySeconds">How long a Phase-Stalker recovers after its opening blink before acting.</param>
/// <param name="Threat">Figures governing Bulwark bodyguard protection and combat threat.</param>
/// <param name="TempersPerPromotion">How many Tempers on a living construct trigger a Promotion.</param>
public sealed record CombatFigures(
    int TauntRadius,
    double ExecuteBossThresholdShare,
    int SkirmisherDashHexes,
    double PhaseStalkerBlinkRecoverySeconds,
    ThreatFigures Threat,
    int TempersPerPromotion);
