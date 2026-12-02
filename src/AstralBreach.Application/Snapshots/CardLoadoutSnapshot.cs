using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How the run has modified a card: its upgrade level, enchantment and equipped items.</summary>
public sealed record CardLoadoutSnapshot(
    int UpgradeLevel,
    EnchantmentDefId? EnchantmentId,
    string? EnchantmentName,
    IReadOnlyList<ItemDefId> EquippedItemIds);
