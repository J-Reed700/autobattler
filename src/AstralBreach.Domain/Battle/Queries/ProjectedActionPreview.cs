using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>What a previewed unit would do immediately upon entering combat at the target hex.</summary>
/// <param name="BlinkLandingHex">Where a Phase Stalker's opening blink would land, or null for non-blinking units.</param>
/// <param name="Target">The first opponent the unit would select under the battle's targeting policy.</param>
/// <param name="GuardedCommanderHex">The player Commander's hex when a Bulwark stands within peel guard radius, else null.</param>
public sealed record ProjectedActionPreview(
    HexCoord? BlinkLandingHex,
    UnitTargetReadout? Target,
    HexCoord? GuardedCommanderHex);
