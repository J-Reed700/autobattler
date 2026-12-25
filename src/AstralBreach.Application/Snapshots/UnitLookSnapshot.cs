using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A unit's battlefield footprint and weapon effect look.</summary>
public readonly record struct UnitLookSnapshot(UnitFootprint Footprint, WeaponVfxKind WeaponVfx);
