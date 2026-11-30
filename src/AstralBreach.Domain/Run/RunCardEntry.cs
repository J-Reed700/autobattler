using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record RunCardEntry(
    int RunCardId,
    CardDefId CardDefId,
    int UpgradeLevel = 0,
    EnchantmentDefId? EnchantmentId = null,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null);
