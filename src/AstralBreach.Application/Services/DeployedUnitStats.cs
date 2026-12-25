using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Computes the effective stats a unit card deploys with, applying the same order as battle spawning and loadouts:
/// starting tier promotions, card upgrade bonus, enchantment stats, then equipped items in order.
/// </summary>
internal static class DeployedUnitStats
{
    public static UnitStats For(
        UnitDefinition unit,
        int startingTier,
        int upgradeLevel,
        CardEnchantmentDefinition? enchantment,
        IEnumerable<ItemDefinition> equippedItems)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(equippedItems);
        PromotionTiers.RequireStartingTier(startingTier, nameof(startingTier));

        UnitStats stats = unit.BaseStats;
        for (int tier = PromotionTiers.Base; tier < startingTier; tier++)
        {
            stats = stats.WithPromotionBonus();
        }

        stats = stats.WithCardUpgradeBonus(upgradeLevel);
        if (enchantment is not null)
        {
            stats = stats.With(enchantment.StatBonuses);
        }

        foreach (ItemDefinition item in equippedItems)
        {
            stats = stats.With(item.StatBonuses);
        }

        return stats;
    }
}
