using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>The single highest-impact pivotal event recorded during the battle.</summary>
public sealed record TurningPointRecord(
    TurningPointKind Kind,
    int PulseNumber,
    int Tick,
    string? ActorName,
    string? TargetName,
    int Magnitude);
