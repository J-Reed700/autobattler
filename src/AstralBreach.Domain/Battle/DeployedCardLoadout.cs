using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// The run-time modifications carried by a unit or banner card onto the board: its card upgrade level, permanent
/// starting deployment tier, forge enchantment, and equipped cybernetic gear.
/// </summary>
public sealed record DeployedCardLoadout(
    int UpgradeLevel,
    int StartingTier,
    CardEnchantmentDefinition? Enchantment,
    IReadOnlyList<ItemDefinition> EquippedItems)
{
    /// <summary>An unmodified base-tier card carrying no upgrade, enchantment, or gear.</summary>
    public static DeployedCardLoadout Plain { get; } = new(0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);
}
