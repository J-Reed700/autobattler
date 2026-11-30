using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record UnitSnapshot(
    UnitId Id,
    UnitDefId DefId,
    string Name,
    Faction Faction,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    HexCoord Position,
    int Tier,
    int CurrentHp,
    int MaxHp,
    int Shield,
    double Mana,
    int MaxMana,
    bool IsFrozen,
    IReadOnlyDictionary<StatusType, int> Statuses,
    IReadOnlyList<AugmentDefId> AttachedAugments,
    bool IsLegendaryHero = false,
    IReadOnlyList<UnitTrait>? Traits = null,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null,
    int ThornsDamage = 0,
    bool CanReposition = false,
    string? UnlockedTierSummary = null,
    int Attack = 0,
    int Flux = 0,
    int Armor = 0);
