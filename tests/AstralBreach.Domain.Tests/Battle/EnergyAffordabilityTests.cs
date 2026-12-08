using System.Globalization;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class EnergyAffordabilityTests
{
    // Real-time regeneration adds Energy in fractions; ten tenths added one at a time fall a rounding error short of one.
    private static readonly double OneAccruedInTenths = AccrueTenths(10);

    [Fact]
    public void EnergyEqualToTheCostPaysIt()
    {
        Assert.True(EnergyAffordability.Covers(3.0, 3));
        Assert.Equal(3, EnergyAffordability.WholeEnergy(3.0));
    }

    [Fact]
    public void EnergyARoundingErrorShortOfTheCostPaysIt()
    {
        Assert.True(OneAccruedInTenths < 1.0);

        Assert.True(EnergyAffordability.Covers(OneAccruedInTenths, 1));
        Assert.Equal(1, EnergyAffordability.WholeEnergy(OneAccruedInTenths));
        Assert.True(EnergyAffordability.Covers(3.0 - 1e-10, 3));
    }

    [Fact]
    public void EnergyMoreThanARoundingErrorShortOfTheCostDoesNotPayIt()
    {
        Assert.False(EnergyAffordability.Covers(3.0 - 1e-8, 3));
        Assert.Equal(2, EnergyAffordability.WholeEnergy(3.0 - 1e-8));
    }

    [Theory]
    [InlineData(3.0 - 1e-10, true)]
    [InlineData(3.0 - 1e-8, false)]
    public void ACardIsPayableWhenEnergyCoversItsEffectiveCost(double energy, bool payable)
    {
        var card = CardInstance.Unmodified(new CardInstanceId(1), Order(cost: 3, isXCost: false));

        Assert.Equal(payable, EnergyAffordability.CanPayFor(energy, card.EnergyCost));
        Assert.Equal(3, EnergyAffordability.CostToPlay(energy, card.EnergyCost));
        Assert.Equal(0, EnergyAffordability.XValue(energy, card.EnergyCost));
    }

    [Theory]
    [InlineData(1.0 - 1e-10, 0, true)]
    [InlineData(1.0 - 1e-8, 0, false)]
    [InlineData(0.0, 1, true)]
    public void AnXCostCardIsPayableWhenItsXIsAboveZero(double energy, int upgradeLevel, bool payable)
    {
        var card = new CardInstance(new CardInstanceId(1), Order(cost: 0, isXCost: true), upgradeLevel, enchantment: null, equippedItems: [], PromotionTiers.Base);

        Assert.Equal(payable, EnergyAffordability.CanPayFor(energy, card.EnergyCost));
    }

    [Fact]
    public void AnXCostCardSpendsTheWholeEnergyAndAddsItsUpgradesToX()
    {
        var card = new CardInstance(new CardInstanceId(1), Order(cost: 0, isXCost: true), upgradeLevel: 1, enchantment: null, equippedItems: [], PromotionTiers.Base);

        Assert.Equal(1, EnergyAffordability.CostToPlay(OneAccruedInTenths, card.EnergyCost));
        Assert.Equal(2, EnergyAffordability.XValue(OneAccruedInTenths, card.EnergyCost));
    }

    [Theory]
    [InlineData(2.96, "2.9")]
    [InlineData(2.9999999999999867, "3.0")]
    [InlineData(2.9, "2.9")]
    [InlineData(-1e-14, "0.0")]
    [InlineData(0.0, "0.0")]
    public void EnergyReadsFlooredToTenthsWithTheSlackOfItsWholeNumber(double energy, string shown)
    {
        double tenths = EnergyAffordability.ShownInTenths(energy);

        Assert.Equal(shown, tenths.ToString("F1", CultureInfo.InvariantCulture));
        Assert.False(double.IsNegative(tenths), $"{energy:R} reads as negative zero.");
    }

    private static double AccrueTenths(int count)
    {
        double energy = 0.0;
        for (int i = 0; i < count; i++)
        {
            energy += 0.1;
        }

        return energy;
    }

    private static CardDefinition Order(int cost, bool isXCost) =>
        new(new CardDefId("card_test_order"), "Test Order", "Test card", FactionTags.Neutral, new CardCost(cost, IsXCost: isXCost), new CardPlay(CardType.Order, CardTargetRule.None));
}
