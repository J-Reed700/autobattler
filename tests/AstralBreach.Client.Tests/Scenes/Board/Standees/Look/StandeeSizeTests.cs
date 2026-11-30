using AstralBreach.Client.Scenes.Board.Standees.Look;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeSizeTests
{
    [Fact]
    public void ALargeUnitIsLargeWhateverElseItIs()
    {
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: true, Tier: 3)));
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: false, Tier: 1)));
    }

    [Fact]
    public void ALegendaryHeroIsHeroSizedAtAnyTier() =>
        Assert.Same(StandeeSize.Hero, StandeeSize.Of(new StandeeRank(Large: false, Hero: true, Tier: 3)));

    [Fact]
    public void AnApexUnitIsApexSized() =>
        Assert.Same(StandeeSize.Apex, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Tier: 3)));

    [Fact]
    public void AUnitBelowTheApexIsPlain() =>
        Assert.Same(StandeeSize.Plain, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Tier: 2)));

    [Fact]
    public void EachSizeIsBiggerThanTheOneBelow()
    {
        Assert.Equal(new StandeeSize(1.0f, 1.28f, 0.78f, 1.38f, 1.08f), StandeeSize.Plain);
        Assert.Equal(new StandeeSize(1.07f, 1.28f * 1.07f, 0.78f, 1.38f, 1.08f), StandeeSize.Apex);
        Assert.Equal(new StandeeSize(1.12f, 1.28f * 1.12f, 0.83f, 1.52f, 1.12f), StandeeSize.Hero);
        Assert.Equal(new StandeeSize(1.18f, 1.55f, 0.86f, 1.65f, 1.18f), StandeeSize.Large);
    }
}
