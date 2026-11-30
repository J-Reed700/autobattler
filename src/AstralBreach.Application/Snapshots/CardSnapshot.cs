using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record CardSnapshot(
    CardInstanceId InstanceId,
    CardDefId DefId,
    string Name,
    string Description,
    CardType CardType,
    int EffectiveCost,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId,
    bool IsFractured,
    int UpgradeLevel = 0,
    EnchantmentDefId? EnchantmentId = null,
    string? EnchantmentName = null,
    bool IsXCost = false,
    CardRarity Rarity = CardRarity.Common,
    bool IsLegendaryHero = false,
    bool IsReforming = false,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null,
    int StarCost = 0,
    int StarsGranted = 0,
    string? AugmentSlotCategory = null);
