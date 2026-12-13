using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots.Telemetry;

/// <summary>The highest-impact pivotal combat event recorded during the battle.</summary>
public sealed record TurningPointSnapshot(
    TurningPointKind Kind,
    int PulseNumber,
    int Tick,
    string? ActorName,
    string? TargetName,
    int Magnitude);
