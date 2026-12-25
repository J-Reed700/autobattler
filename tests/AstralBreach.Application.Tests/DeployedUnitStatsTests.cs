using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class DeployedUnitStatsTests
{
    [Fact]
    public void StacksStartingTierUpgradeEnchantmentAndItemsInBattleOrder()
    {
        UnitDefinition unit = ShippedContent.Catalog.Units.Values.First(static u => u.Profile.UnitClass != UnitClass.Commander && u.Profile.UnitClass != UnitClass.Boss);
        CardEnchantmentDefinition enchantment = ShippedContent.Catalog.Enchantments.Values.First();
        ItemDefinition item = ShippedContent.Catalog.Items.Values.First();

        UnitStats expected = unit.BaseStats
            .WithPromotionBonus()
            .WithCardUpgradeBonus(CardUpgradeLevel.Upgraded)
            .With(enchantment.StatBonuses)
            .With(item.StatBonuses);

        UnitStats actual = DeployedUnitStats.For(unit, PromotionTiers.Veteran, CardUpgradeLevel.Upgraded, enchantment, [item]);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void InvalidStartingTierThrows()
    {
        UnitDefinition unit = ShippedContent.Catalog.Units.Values.First();

        Assert.Throws<ArgumentOutOfRangeException>(() => DeployedUnitStats.For(unit, 0, 0, enchantment: null, []));
    }
}
