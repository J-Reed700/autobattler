using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Picking;

public sealed class OfferableCardsTests
{
    [Fact]
    public void AStarterCardIsNeverOfferedAndAnyOtherIs()
    {
        Assert.False(OfferableCards.IsOffered(Card(FactionTag.Neutral, CardRarity.Starter)));
        Assert.True(OfferableCards.IsOffered(Card(FactionTag.Neutral, CardRarity.Common)));
    }

    [Fact]
    public void ACardIsOfferedToACommanderOfItsFactionOrOfNone()
    {
        Assert.True(OfferableCards.IsOfferedTo(Card(FactionTag.Aegis, CardRarity.Common), FactionTag.Aegis));
        Assert.True(OfferableCards.IsOfferedTo(Card(FactionTag.Neutral, CardRarity.Common), FactionTag.Aegis));
        Assert.False(OfferableCards.IsOfferedTo(Card(FactionTag.Ossuary, CardRarity.Common), FactionTag.Aegis));
        Assert.False(OfferableCards.IsOfferedTo(Card(FactionTag.Aegis, CardRarity.Starter), FactionTag.Aegis));
    }

    private static CardDefinition Card(FactionTag faction, CardRarity rarity) =>
        new(new CardDefId("card_test"), "Test", "", faction, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None), rarity);
}
