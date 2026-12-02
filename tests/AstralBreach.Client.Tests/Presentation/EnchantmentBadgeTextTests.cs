using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Presentation.TestDeckCards;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class EnchantmentBadgeTextTests
{
    [Fact]
    public void TheBadgeMarksTheEnchantmentsName()
    {
        Assert.Equal("✦ Bastion Plating", EnchantmentBadgeText.For("Bastion Plating"));
    }

    [Fact]
    public void ACardCarryingAnEnchantmentShowsItsBadge()
    {
        Assert.Equal("✦ Bastion Plating", EnchantmentBadgeText.ForCard(Carrying(Enchantment("Bastion Plating"))));
    }

    [Fact]
    public void ACardCarryingNoEnchantmentOrANamelessOneShowsNone()
    {
        Assert.Null(EnchantmentBadgeText.ForCard(Costly));
        Assert.Null(EnchantmentBadgeText.ForCard(Carrying(Enchantment(string.Empty))));
    }

    private static RunCardSnapshot Carrying(CardEnchantmentDefinition enchantment) =>
        Costly with { Loadout = Costly.Loadout with { Enchantment = enchantment } };

    private static CardEnchantmentDefinition Enchantment(string name) => new(new EnchantmentDefId("ench_test"), name, "A test enchantment.");
}
