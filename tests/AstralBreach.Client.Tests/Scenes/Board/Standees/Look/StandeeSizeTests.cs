using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeSizeTests
{
    [Fact]
    public void ALargeUnitIsLargeWhateverElseItIs()
    {
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: true, Stage: PromotionStage.Apex)));
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: false, Stage: PromotionStage.Base)));
    }

    [Fact]
    public void ALegendaryHeroIsHeroSizedAtAnyTier() =>
        Assert.Same(StandeeSize.Hero, StandeeSize.Of(new StandeeRank(Large: false, Hero: true, Stage: PromotionStage.Apex)));

    [Fact]
    public void AnApexUnitIsApexSized() =>
        Assert.Same(StandeeSize.Apex, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Apex)));

    [Fact]
    public void AUnitBelowTheApexIsPlain() =>
        Assert.Same(StandeeSize.Plain, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Veteran)));

    [Fact]
    public void EachSizeIsBiggerThanTheOneBelow()
    {
        Assert.Equal(new StandeeSize(1.0f, 1.40f, 0.84f, 1.48f, 1.08f), StandeeSize.Plain);
        Assert.Equal(new StandeeSize(1.07f, 1.40f * 1.07f, 0.84f, 1.48f, 1.08f), StandeeSize.Apex);
        Assert.Equal(new StandeeSize(1.12f, 1.40f * 1.12f, 0.90f, 1.62f, 1.12f), StandeeSize.Hero);
        Assert.Equal(new StandeeSize(1.18f, 1.68f, 0.94f, 1.76f, 1.18f), StandeeSize.Large);
    }
}
