using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

public sealed class EnergyCostSnapshotTests
{
    [Theory]
    [InlineData(3, false, 2, 0, true)]
    [InlineData(3, false, 3, 0, false)]
    [InlineData(0, false, 0, 0, false)]
    [InlineData(0, true, 0, 1, false)]
    [InlineData(2, true, 0, 1, false)]
    public void ACostIsBelowThePrintedCostOnlyWhenItsNumberIs(int printed, bool isXCost, int effectiveCost, int xBonus, bool expected)
    {
        var card = new CardDefinition(new CardDefId("card_test"), "Test Card", "A test card.", FactionTags.Neutral, new CardCost(printed, IsXCost: isXCost),
            new CardPlay(CardType.Order, CardTargetRule.None));

        Assert.Equal(expected, new EnergyCostSnapshot(effectiveCost, isXCost, xBonus).IsBelowPrintedCost(card));
    }
}
