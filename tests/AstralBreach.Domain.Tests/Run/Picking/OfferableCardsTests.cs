using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Picking;

public sealed class OfferableCardsTests
{
    [Fact]
    public void AStarterCardIsNeverOfferedAndAnyOtherIs()
    {
        Assert.False(OfferableCards.IsOffered(Card(FactionTags.Neutral, CardRarity.Starter)));
        Assert.True(OfferableCards.IsOffered(Card(FactionTags.Neutral, CardRarity.Common)));
    }

    [Fact]
    public void ACardIsOfferedToACommanderOfItsFactionOrOfNone()
    {
        Assert.True(OfferableCards.IsOfferedTo(Card("solari", CardRarity.Common), "SOLARI"));
        Assert.True(OfferableCards.IsOfferedTo(Card(FactionTags.Neutral, CardRarity.Common), "solari"));
        Assert.False(OfferableCards.IsOfferedTo(Card("umbral", CardRarity.Common), "solari"));
        Assert.False(OfferableCards.IsOfferedTo(Card("solari", CardRarity.Starter), "solari"));
    }

    private static CardDefinition Card(string faction, CardRarity rarity) =>
        new(new CardDefId("card_test"), "Test", "", faction, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None), rarity);
}
