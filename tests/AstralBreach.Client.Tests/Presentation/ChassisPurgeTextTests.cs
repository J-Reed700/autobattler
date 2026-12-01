using AstralBreach.Client.Presentation;
using static AstralBreach.Client.Tests.Presentation.TestDeckCards;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ChassisPurgeTextTests
{
    [Fact]
    public void TheStatusNamesTheMinimumTheDeckIsAt()
    {
        Assert.Equal("Deck is at minimum size (10 cards). Cannot purge further.", ChassisPurgeText.AtMinimumStatus(10));
    }

    [Fact]
    public void TheOfferedStatusWeighsTheDeckAgainstItsMinimum()
    {
        Assert.Equal("Permanently purge 1 card from your deck.\nDeck: 14 cards (Min 10).", ChassisPurgeText.OfferedStatus(14, 10));
    }

    [Fact]
    public void TheToggleShowsThePriceOrTheSalvageItNeeds()
    {
        Assert.Equal("PURGE CARD — 75 ◈", ChassisPurgeText.OfferedToggle(75, affordable: true));
        Assert.Equal("NEED 75 ◈", ChassisPurgeText.OfferedToggle(75, affordable: false));
    }

    [Fact]
    public void ADeckCardIsListedWithItsCostTypeAndEnchantment()
    {
        string costed = CostedCardNameText.For(Costly);

        Assert.Equal($"{costed}\n({Costly.Definition.Play.CardType})", ChassisPurgeText.DeckCard(Costly));
    }
}
