using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

public sealed class EnergyCostSnapshotTests
{
    [Theory]
    [InlineData(3, false, 0, false)]
    [InlineData(3, false, 1, true)]
    [InlineData(0, false, 0, false)]
    [InlineData(0, false, 1, false)]
    [InlineData(0, true, 1, false)]
    [InlineData(2, true, 1, false)]
    public void ACostIsBelowThePrintedCostOnlyWhenItsNumberIs(int printed, bool isXCost, int upgradeLevel, bool expected)
    {
        var card = new CardDefinition(new CardDefId("card_test"), "Test Card", "A test card.", FactionTag.Neutral, new CardCost(printed, IsXCost: isXCost),
            new CardPlay(CardType.Order, CardTargetRule.None));

        Assert.Equal(expected, EnergyCostMapper.AtUpgradeLevel(card, upgradeLevel).IsBelowPrintedCost);
    }
}
