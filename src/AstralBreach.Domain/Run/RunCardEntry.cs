using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record RunCardEntry(
    int RunCardId,
    CardDefId CardDefId,
    int UpgradeLevel = 0,
    EnchantmentDefId? EnchantmentId = null,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null)
{
    /// <summary>Whether the card can still take its upgrade; see <see cref="CardInstance.UpgradedLevel"/>.</summary>
    public bool CanBeUpgraded => CardInstance.CanBeUpgradedFrom(UpgradeLevel);
}
