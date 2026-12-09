using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeSizeTests
{
    [Fact]
    public void ALeviathanUnitTowersAboveColossalWhateverElseItIs()
    {
        Assert.Same(StandeeSize.Leviathan, StandeeSize.Of(new StandeeRank(Large: true, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.LeviathanRing)));
        Assert.Same(StandeeSize.Leviathan, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.LeviathanRing)));
    }

    [Fact]
    public void AColossalUnitTowersAboveLargeWhateverElseItIs()
    {
        Assert.Same(StandeeSize.Colossal, StandeeSize.Of(new StandeeRank(Large: true, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.ColossalDiamond)));
        Assert.Same(StandeeSize.Colossal, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.ColossalDiamond)));
    }

    [Fact]
    public void ALargeUnitIsLargeWhateverElseItIs()
    {
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: true, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single)));
        Assert.Same(StandeeSize.Large, StandeeSize.Of(new StandeeRank(Large: true, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.Single)));
    }

    [Fact]
    public void ALegendaryHeroIsHeroSizedAtAnyTier() =>
        Assert.Same(StandeeSize.Hero, StandeeSize.Of(new StandeeRank(Large: false, Hero: true, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single)));

    [Fact]
    public void AnApexUnitIsApexSized() =>
        Assert.Same(StandeeSize.Apex, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single)));

    [Fact]
    public void AUnitBelowTheApexIsPlain() =>
        Assert.Same(StandeeSize.Plain, StandeeSize.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Veteran, Footprint: UnitFootprint.Single)));

    [Fact]
    public void EachSizeIsBiggerThanTheOneBelow()
    {
        Assert.Equal(new StandeeSize(1.0f, 1.68f, 0.78f, 1.58f, 1.08f), StandeeSize.Plain);
        Assert.Equal(new StandeeSize(1.07f, 1.78f, 0.82f, 1.68f, 1.08f), StandeeSize.Apex);
        Assert.Equal(new StandeeSize(1.12f, 1.86f, 0.85f, 1.74f, 1.12f), StandeeSize.Hero);
        Assert.Equal(new StandeeSize(1.18f, 2.00f, 0.91f, 1.84f, 1.18f), StandeeSize.Large);
        Assert.Equal(new StandeeSize(1.85f, 3.30f, 1.50f, 2.95f, 1.85f), StandeeSize.Colossal);
        Assert.Equal(new StandeeSize(2.40f, 4.35f, 1.95f, 3.80f, 2.40f), StandeeSize.Leviathan);
    }
}
