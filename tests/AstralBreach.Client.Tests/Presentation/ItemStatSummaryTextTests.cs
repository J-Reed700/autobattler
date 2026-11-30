using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ItemStatSummaryTextTests
{
    [Fact]
    public void ListsEveryStatTheItemGrantsInOrder()
    {
        var item = new ItemDefinition(
            new ItemDefId("item_test_full"),
            "Test Gear",
            "A test item.",
            BonusMaxHp: 10,
            BonusAttack: 2,
            BonusFlux: 3,
            BonusArmor: 1,
            BonusHaste: 1.0,
            BonusCritChance: 0.1,
            BonusLeech: 0.05,
            BonusManaRegen: 2.0,
            StartingShield: 4,
            StartingManaPercent: 0.2,
            ThornsDamage: 5,
            ExecuteThresholdPercent: 0.15);

        Assert.Equal(
            "+10 HP · +2 ATK · +3 FLX · +1 ARM · +4 SHD · +1 HST · +10% CRIT · +5% LCH · +2 MP/s · +20% START MP · +5 THRN · 15% EXEC",
            ItemStatSummaryText.For(item));
    }

    [Fact]
    public void ListsOnlyTheStatsTheItemGrants()
    {
        var item = new ItemDefinition(new ItemDefId("item_test_thorns"), "Test Gear", "A test item.", BonusAttack: 2, ThornsDamage: 3);

        Assert.Equal("+2 ATK · +3 THRN", ItemStatSummaryText.For(item));
    }

    [Fact]
    public void IsEmptyForAnItemThatGrantsNoStats()
    {
        var item = new ItemDefinition(new ItemDefId("item_test_plain"), "Test Gear", "A test item.");

        Assert.Equal(string.Empty, ItemStatSummaryText.For(item));
    }
}
