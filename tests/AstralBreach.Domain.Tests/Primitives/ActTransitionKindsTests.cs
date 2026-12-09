using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class ActTransitionKindsTests
{
    [Theory]
    [InlineData(ActTransitionKind.Standard, false)]
    [InlineData(ActTransitionKind.BreachThreshold, true)]
    [InlineData(ActTransitionKind.VoidPortal, true)]
    public void OnlyTheBreachThresholdAndTheVoidPortalOfferExtraction(ActTransitionKind kind, bool offersExtraction) =>
        Assert.Equal(offersExtraction, ActTransitionKinds.OffersExtraction(kind));

    [Fact]
    public void AnUndefinedKindIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ActTransitionKinds.OffersExtraction((ActTransitionKind)99));
}
