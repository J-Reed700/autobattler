using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CardFace;

public sealed class CardFaceTextTests
{
    [Theory]
    [InlineData(CardType.Unit, "UNIT")]
    [InlineData(CardType.Order, "ORDER")]
    [InlineData(CardType.Augment, "AUGMENT")]
    [InlineData(CardType.Banner, "BANNER")]
    public void EachCardTypeHasItsTag(CardType type, string tag) => Assert.Equal(tag, CardFaceText.TypeTag(type));
}
