using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What a unit is, from its definition: name, class, how it moves and picks targets, and its traits.</summary>
public sealed record UnitProfileSnapshot(
    UnitDefId DefId,
    string Name,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    IReadOnlyList<UnitTrait>? Traits,
    bool IsLegendaryHero);
