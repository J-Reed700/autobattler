using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Tests.Scenes.UI.CardFace;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardSlotTests
{
    [Theory]
    [InlineData(ArmamentSlot.Weapon)]
    [InlineData(ArmamentSlot.Augment)]
    public void AnAugmentCardFillsItsSlot(ArmamentSlot slot)
    {
        CardSnapshot augment = HandCards.Of(CardType.Augment).InSlot(slot);

        Assert.Equal(slot, CardSlot.Of(augment));
        Assert.Equal(slot, CardSlot.OfAugment(augment));
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Order)]
    [InlineData(CardType.Banner)]
    public void AnyOtherCardFillsNone(CardType type) =>
        Assert.Null(CardSlot.Of(HandCards.Of(type)));

    [Fact]
    public void AnAugmentCardWithNoSlotFailsLoudly()
    {
        CardSnapshot augment = HandCards.Of(CardType.Augment) with { Payload = HandCards.Of(CardType.Augment).Payload with { AugmentSlot = null } };

        Assert.Throws<InvalidOperationException>(() => CardSlot.Of(augment));
        Assert.Throws<InvalidOperationException>(() => CardSlot.OfAugment(augment));
    }
}
