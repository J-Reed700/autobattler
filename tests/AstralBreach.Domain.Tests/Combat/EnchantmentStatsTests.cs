using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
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
        Assert.Equal(23, upgraded.Offense.Attack);
        Assert.Equal(0, upgraded.Offense.Flux);
        Assert.Equal(2, upgraded.Armor);
        Assert.Equal(1.0, upgraded.Offense.Haste, precision: 3);
    }

    [Fact]
    public void AnEnchantmentAddsFlatBonusesAndClampsLeechBelowOne()
    {
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_blood_forge"),
            "Blood Forge",
            "Boosts stats",
            new StatModifier { MaxHp = 25, Attack = 5, Flux = 12, Armor = 3, Haste = 0.25, Leech = 0.90 });

        UnitStats enchanted = Base.WithCardUpgradeBonus(1).With(enchantment.StatBonuses);

        Assert.Equal(140, enchanted.MaxHp);
        Assert.Equal(28, enchanted.Offense.Attack);
        Assert.Equal(12, enchanted.Offense.Flux);
        Assert.Equal(5, enchanted.Armor);
        Assert.Equal(1.25, enchanted.Offense.Haste, precision: 3);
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
            new StatModifier { MaxHp = -50, Attack = -10, Flux = -10, Armor = -5, Haste = 0.5, Leech = -0.5 });

        UnitStats clamped = immobile.With(penalty.StatBonuses);

        Assert.Equal(1, clamped.MaxHp);
        Assert.Equal(0, clamped.Offense.Attack);
        Assert.Equal(0, clamped.Offense.Flux);
        Assert.Equal(0, clamped.Armor);
        Assert.Equal(0.0, clamped.Offense.Haste, precision: 3);
        Assert.Equal(0.0, clamped.Leech, precision: 3);
    }
}
