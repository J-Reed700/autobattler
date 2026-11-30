using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record RunCardSnapshot(
    int RunCardId,
    CardDefId CardDefId,
    string Name,
    string Description,
    CardType CardType,
    int EffectiveCost,
    int UpgradeLevel,
    EnchantmentDefId? EnchantmentId,
    string? EnchantmentName,
    string? EnchantmentDescription,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null,
    CardRarity Rarity = CardRarity.Common,
    bool IsXCost = false);
