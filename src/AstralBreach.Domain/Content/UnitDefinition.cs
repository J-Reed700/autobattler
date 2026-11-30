using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record UnitDefinition(
    UnitDefId Id,
    string Name,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    UnitStats BaseStats,
    bool Reforming,
    AbilityDefinition? ActiveAbility = null,
    IReadOnlyList<TriggerDefinition>? InnateTriggers = null,
    IReadOnlyList<UnitTrait>? Traits = null,
    bool IsLegendaryHero = false,
    int CommandPhaseEnergyBonus = 0,
    AugmentDefId? Tier2UnlockTriggerId = null,
    string? Tier2BonusSummary = null,
    string? Tier3BonusSummary = null);
