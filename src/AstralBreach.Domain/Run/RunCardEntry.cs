using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// One card in the run's deck. <see cref="EquippedItemIds"/> holds the items on it in the order they were equipped,
/// and is empty when it carries none.
/// </summary>
public sealed record RunCardEntry(
    int RunCardId,
    CardDefId CardDefId,
    int UpgradeLevel,
    EnchantmentDefId? EnchantmentId,
    IReadOnlyList<ItemDefId> EquippedItemIds)
{
    /// <summary>The run-card ID the first card to join a run's deck takes; each later card takes the next one.</summary>
    public const int FirstRunCardId = 1;

    /// <summary>Whether the card can still take its upgrade; see <see cref="CardInstance.UpgradedLevel"/>.</summary>
    public bool CanBeUpgraded => CardInstance.CanBeUpgradedFrom(UpgradeLevel);

    /// <summary>A card as it joins the deck, drafted, bought or granted: unenchanted and carrying no items.</summary>
    public static RunCardEntry Joining(int runCardId, CardDefId cardDefId, int upgradeLevel) =>
        new(runCardId, cardDefId, upgradeLevel, EnchantmentId: null, EquippedItemIds: []);
}
