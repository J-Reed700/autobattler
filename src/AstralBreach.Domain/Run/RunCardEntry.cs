using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// One card in the run's deck. <see cref="EquippedItemIds"/> holds the items on it in the order they were equipped,
/// and is empty when it carries none.
/// </summary>
public sealed record RunCardEntry(
    RunCardId RunCardId,
    CardDefId CardDefId,
    int UpgradeLevel,
    int StartingTier,
    EnchantmentDefId? EnchantmentId,
    IReadOnlyList<ItemDefId> EquippedItemIds)
{
    /// <summary>Whether the card can still take its upgrade; see <see cref="CardUpgradeLevel.Upgraded"/>.</summary>
    public bool CanBeUpgraded => CardInstance.CanBeUpgradedFrom(UpgradeLevel);

    /// <summary>The promotion stage this card deploys at when played.</summary>
    public PromotionStage StartingStage => PromotionTiers.StageOf(StartingTier);

    /// <summary>Whether this card is a Unit card whose permanent starting tier can still be raised.</summary>
    public bool CanAscend(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return RunCardKinds.CanAscend(definition) && PromotionTiers.CanAscendFrom(StartingTier);
    }

    /// <summary>A card as it joins the deck at base tier: unenchanted and carrying no items.</summary>
    public static RunCardEntry Joining(RunCardId runCardId, CardDefId cardDefId, int upgradeLevel) =>
        JoiningAtTier(runCardId, cardDefId, upgradeLevel, PromotionTiers.Base);

    /// <summary>A card as it joins the deck at an explicit starting tier: unenchanted and carrying no items.</summary>
    public static RunCardEntry JoiningAtTier(RunCardId runCardId, CardDefId cardDefId, int upgradeLevel, int startingTier) =>
        new(runCardId, cardDefId, upgradeLevel, startingTier, EnchantmentId: null, EquippedItemIds: []);
}
