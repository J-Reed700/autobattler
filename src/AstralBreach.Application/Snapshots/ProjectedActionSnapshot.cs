using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Projected opening blink, first target sightline, and Bulwark Commander guard link for a previewed deployment.</summary>
public sealed record ProjectedActionSnapshot(
    HexCoord? BlinkLandingHex,
    UnitTargetSnapshot? ProjectedTarget,
    HexCoord? GuardedCommanderHex);
