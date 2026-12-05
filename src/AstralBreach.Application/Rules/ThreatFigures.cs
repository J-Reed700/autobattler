namespace AstralBreach.Application.Rules;

/// <summary>Figures governing Bulwark bodyguard protection and combat threat hysteresis.</summary>
public sealed record ThreatFigures(
    int GuardRadius,
    double BulwarkThreatMultiplier,
    double MeleePullMultiplier,
    double RangedPullMultiplier);
