using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Targeting;

public sealed class CardPlayFeedbackTests
{
    [Fact]
    public void APromotionCallsOutThePromotedCard()
    {
        CardSnapshot card = TestBattle.Card(CardType.Unit, CardTargetRule.DeployOrPromoteHex);

        Assert.Equal(new CardPlayFeedback(SfxCueId.Promote, "Test Card PROMOTED!"), CardPlayFeedback.For(card, wasPromotion: true));
    }

    [Theory]
    [InlineData(CardType.Unit, SfxCueId.Deploy)]
    [InlineData(CardType.Banner, SfxCueId.Deploy)]
    [InlineData(CardType.Order, SfxCueId.AbilityCast)]
    [InlineData(CardType.Augment, SfxCueId.AbilityCast)]
    public void APlayedCardSoundsByItsType(CardType cardType, SfxCueId sound)
    {
        CardSnapshot card = TestBattle.Card(cardType, CardTargetRule.AnyHex);

        Assert.Equal(new CardPlayFeedback(sound, "Played Test Card."), CardPlayFeedback.For(card, wasPromotion: false));
    }

    [Fact]
    public void AHerosCardLeavesItsCueToTheHerosDeploy()
    {
        CardSnapshot card = TestBattle.Card(CardType.Unit, CardTargetRule.EmptyDeployHex);
        card = card with { Payload = card.Payload with { IsLegendaryHero = true } };

        Assert.Equal(new CardPlayFeedback(null, "Played Test Card."), CardPlayFeedback.For(card, wasPromotion: false));
    }
}
