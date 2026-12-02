using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.EnchantmentContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EnchantmentStatsTests
{
    private static readonly UnitStats Base = BaseStats(maxHp: 100, attack: 20, flux: 0, armor: 2, haste: 1.0, leech: 0.10);

    [Fact]
    public void CardUpgradeLevelZeroMakesNoChange()
    {
        Assert.Equal(Base, Base.WithCardUpgradeBonus(0));
    }

    [Fact]
    public void CardUpgradeLevelOneScalesMaxHpAndAttackAndPreservesZeroFlux()
    {
        UnitStats upgraded = Base.WithCardUpgradeBonus(1);

        Assert.Equal(115, upgraded.MaxHp);
        Assert.Equal(23, upgraded.Attack);
        Assert.Equal(0, upgraded.Flux);
        Assert.Equal(2, upgraded.Armor);
        Assert.Equal(1.0, upgraded.Haste, precision: 3);
    }

    [Fact]
    public void AnEnchantmentAddsFlatBonusesAndClampsLeechBelowOne()
    {
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_blood_forge"),
            "Blood Forge",
            "Boosts stats",
            BonusMaxHp: 25,
            BonusAttack: 5,
            BonusFlux: 12,
            BonusArmor: 3,
            BonusHaste: 0.25,
            BonusLeech: 0.90);

        UnitStats enchanted = Base.WithCardUpgradeBonus(1).WithEnchantment(enchantment);

        Assert.Equal(140, enchanted.MaxHp);
        Assert.Equal(28, enchanted.Attack);
        Assert.Equal(12, enchanted.Flux);
        Assert.Equal(5, enchanted.Armor);
        Assert.Equal(1.25, enchanted.Haste, precision: 3);
        Assert.Equal(0.95, enchanted.Leech, precision: 3);
    }

    [Fact]
    public void AnEnchantmentKeepsZeroHasteZeroAndClampsNegativeDeltasToTheirMinimums()
    {
        UnitStats immobile = BaseStats(maxHp: 10, attack: 3, flux: 2, armor: 1, haste: 0.0, leech: 0.0);
        var penalty = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_cursed"),
            "Cursed",
            "Penalty",
            BonusMaxHp: -50,
            BonusAttack: -10,
            BonusFlux: -10,
            BonusArmor: -5,
            BonusHaste: 0.5,
            BonusLeech: -0.5);

        UnitStats clamped = immobile.WithEnchantment(penalty);

        Assert.Equal(1, clamped.MaxHp);
        Assert.Equal(0, clamped.Attack);
        Assert.Equal(0, clamped.Flux);
        Assert.Equal(0, clamped.Armor);
        Assert.Equal(0.0, clamped.Haste, precision: 3);
        Assert.Equal(0.0, clamped.Leech, precision: 3);
    }
}
