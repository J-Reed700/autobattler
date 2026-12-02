using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>A card the player brings into a battle, with the upgrades, enchantment and items it carries.</summary>
public sealed record BattleDeckCard(
    CardDefId CardId,
    int UpgradeLevel,
    EnchantmentDefId? EnchantmentId,
    IReadOnlyList<ItemDefId> EquippedItemIds)
{
    /// <summary>The card as its content defines it: no upgrade, enchantment or items.</summary>
    public static BattleDeckCard Unmodified(CardDefId cardId) =>
        new(cardId, UpgradeLevel: 0, EnchantmentId: null, EquippedItemIds: []);
}
