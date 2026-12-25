using System.Collections.Immutable;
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

    /// <summary>Whether the card has taken its upgrade.</summary>
    public bool IsUpgraded => CardInstance.IsUpgraded(UpgradeLevel);

    /// <summary>Whether this card is a Unit card whose permanent starting tier can still be raised.</summary>
    public bool CanAscend(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition.CanAscend && PromotionTiers.CanAscendFrom(StartingTier);
    }

    /// <summary>The starting tier a Forge Ascension raises this card to.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The card's starting tier can't be raised; see <see cref="PromotionTiers.CanAscendFrom"/>.</exception>
    public int AscendedTier => PromotionTiers.AscendedFrom(StartingTier);

    /// <summary>Returns a copy of this card with one copy of <paramref name="itemId"/> removed from its equipped gear.</summary>
    /// <exception cref="InvalidOperationException">This card does not carry <paramref name="itemId"/>.</exception>
    public RunCardEntry WithoutItem(ItemDefId itemId)
    {
        ImmutableArray<ItemDefId> items = EquippedItemIds is ImmutableArray<ItemDefId> existing ? existing : [.. EquippedItemIds];
        ImmutableArray<ItemDefId> updated = items.Remove(itemId);
        if (updated.Length == items.Length)
        {
            throw new InvalidOperationException($"Card {RunCardId} does not carry item '{itemId.Value}'.");
        }

        return this with { EquippedItemIds = updated };
    }

    /// <summary>A card as it joins the deck at base tier: unenchanted and carrying no items.</summary>
    public static RunCardEntry Joining(RunCardId runCardId, CardDefId cardDefId, int upgradeLevel) =>
        JoiningAtTier(runCardId, cardDefId, upgradeLevel, PromotionTiers.Base);

    /// <summary>A card as it joins the deck at an explicit starting tier: unenchanted and carrying no items.</summary>
    public static RunCardEntry JoiningAtTier(RunCardId runCardId, CardDefId cardDefId, int upgradeLevel, int startingTier) =>
        new(runCardId, cardDefId, upgradeLevel, startingTier, EnchantmentId: null, EquippedItemIds: []);
}
