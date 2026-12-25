using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Deck;

/// <summary>
/// A card is unupgraded or upgraded once. The upgrade takes one Energy off a card's cost, never below zero, and adds one
/// to the X of an X-cost card; the card rules refuse any other level.
/// </summary>
public sealed class CardUpgradeRulesTests
{
    private static readonly CardDefinition Costly = MakeDef("costly", cost: 3);
    private static readonly CardDefinition Free = MakeDef("free", cost: 0);
    private static readonly CardDefinition XCost = MakeDef("x_cost", cost: 2, isXCost: true);

    [Fact]
    public void AnUpgradeTakesOneEnergyOffACardsCostButNeverBelowZero()
    {
        Assert.Equal(3, CardInstance.CostAtUpgradeLevel(Costly, upgradeLevel: 0));
        Assert.Equal(2, CardInstance.CostAtUpgradeLevel(Costly, CardUpgradeLevel.Upgraded));
        Assert.Equal(0, CardInstance.CostAtUpgradeLevel(Free, upgradeLevel: 0));
        Assert.Equal(0, CardInstance.CostAtUpgradeLevel(Free, CardUpgradeLevel.Upgraded));
        Assert.Equal(0, CardInstance.CostAtUpgradeLevel(XCost, upgradeLevel: 0));
        Assert.Equal(0, CardInstance.CostAtUpgradeLevel(XCost, CardUpgradeLevel.Upgraded));
    }

    [Fact]
    public void AnUpgradeAddsOneToTheXOfAnXCostCardAndNothingToOtherCards()
    {
        Assert.Equal(0, CardInstance.XBonusAtUpgradeLevel(XCost, upgradeLevel: 0));
        Assert.Equal(1, CardInstance.XBonusAtUpgradeLevel(XCost, CardUpgradeLevel.Upgraded));
        Assert.Equal(0, CardInstance.XBonusAtUpgradeLevel(Costly, CardUpgradeLevel.Upgraded));
    }

    [Fact]
    public void ACardIsUnupgradedOrUpgradedOnce()
    {
        Assert.Equal(1, CardUpgradeLevel.Upgraded);
        Assert.False(CardInstance.IsUpgradeLevel(-1));
        Assert.True(CardInstance.IsUpgradeLevel(0));
        Assert.True(CardInstance.IsUpgradeLevel(1));
        Assert.False(CardInstance.IsUpgradeLevel(2));
    }

    [Fact]
    public void OnlyAnUnupgradedCardCanTakeTheUpgrade()
    {
        Assert.True(CardInstance.CanBeUpgradedFrom(0));
        Assert.False(CardInstance.CanBeUpgradedFrom(CardUpgradeLevel.Upgraded));
        Assert.False(CardInstance.IsUpgraded(0));
        Assert.True(CardInstance.IsUpgraded(CardUpgradeLevel.Upgraded));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void ACardCannotBeMadeAtAnUpgradeLevelTheRulesDoNotHave(int upgradeLevel)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new CardInstance(new CardInstanceId(1), Costly, upgradeLevel, enchantment: null, equippedItems: [], PromotionTiers.Base));
        Assert.Equal(upgradeLevel, error.ActualValue);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void TheCostRuleRefusesAnUpgradeLevelTheRulesDoNotHave(int upgradeLevel)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => CardInstance.CostAtUpgradeLevel(Costly, upgradeLevel));
        Assert.Equal(upgradeLevel, error.ActualValue);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void TheXBonusRuleRefusesAnUpgradeLevelTheRulesDoNotHave(int upgradeLevel)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => CardInstance.XBonusAtUpgradeLevel(XCost, upgradeLevel));
        Assert.Equal(upgradeLevel, error.ActualValue);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void TheUpgradeRuleRefusesAnUpgradeLevelTheRulesDoNotHave(int upgradeLevel)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => CardInstance.CanBeUpgradedFrom(upgradeLevel));
        Assert.Equal(upgradeLevel, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(() => CardUpgradeLevel.Require(upgradeLevel, nameof(upgradeLevel)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Costly.Cost.EnergyAfter(upgradeLevel));
        Assert.Throws<ArgumentOutOfRangeException>(() => XCost.Cost.XBonusAfter(upgradeLevel));
    }

    private static CardDefinition MakeDef(string id, int cost, bool isXCost = false) =>
        new(new CardDefId(id), id, "Test card", FactionTag.Neutral, new CardCost(cost, isXCost), new CardPlay(CardType.Order, CardTargetRule.AnyAlly));
}
