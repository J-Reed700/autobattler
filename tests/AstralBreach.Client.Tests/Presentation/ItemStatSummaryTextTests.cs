using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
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
            StatBonuses: new StatModifier
            {
                MaxHp = 10,
                Attack = 2,
                Flux = 3,
                Armor = 1,
                Haste = 1.0,
                CritChance = 0.1,
                Leech = 0.05,
                ManaRegen = 2.0,
                Range = 1
            },
            Opening: new LoadoutOpening(StartingShield: 4, StartingManaPercent: 0.2),
            Passives: new ItemPassives(ThornsDamage: 5, ExecuteThresholdPercent: 0.15));

        Assert.Equal(
            "+10 HP · +2 ATK · +3 FLX · +1 ARM · +4 SHD · +1 HST · +10% CRIT · +5% LEECH · +2 MANA/s · +1 RNG · +20% START MANA · +5 THORNS · 15% EXEC",
            ItemStatSummaryText.For(item));
    }

    [Fact]
    public void ListsOnlyTheStatsTheItemGrants()
    {
        var item = new ItemDefinition(new ItemDefId("item_test_thorns"), "Test Gear", "A test item.", StatBonuses: new StatModifier { Attack = 2 }, Passives: new ItemPassives(ThornsDamage: 3));

        Assert.Equal("+2 ATK · +3 THORNS", ItemStatSummaryText.For(item));
    }

    [Fact]
    public void IsEmptyForAnItemThatGrantsNoStats()
    {
        var item = new ItemDefinition(new ItemDefId("item_test_plain"), "Test Gear", "A test item.");

        Assert.Equal(string.Empty, ItemStatSummaryText.For(item));
    }
}
