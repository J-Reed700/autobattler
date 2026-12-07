using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeRankTests
{
    [Fact]
    public void CommandersAndBossesAreLarge()
    {
        Assert.True(StandeeRank.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander)).Large);
        Assert.True(StandeeRank.Of(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Boss)).Large);
        Assert.False(StandeeRank.Of(StandeeUnits.Of(Faction.Player).AsHero()).Large);
    }

    [Fact]
    public void ALegendaryHeroRanksAsAHero()
    {
        Assert.True(StandeeRank.Of(StandeeUnits.Of(Faction.Player).AsHero()).Hero);
        Assert.False(StandeeRank.Of(StandeeUnits.Of(Faction.Player)).Hero);
    }

    [Theory]
    [InlineData(1, false, false)]
    [InlineData(2, true, false)]
    [InlineData(3, true, true)]
    [InlineData(4, true, true)]
    public void AUnitIsAVeteranFromTier2AndAnApexUnitFromTier3(int tier, bool veteran, bool apex)
    {
        StandeeRank rank = StandeeRank.Of(StandeeUnits.Of(Faction.Player).AtTier(tier));

        Assert.Equal(veteran, rank.Veteran);
        Assert.Equal(apex, rank.Apex);
    }

    [Theory]
    [InlineData(PromotionStage.Base, false, false)]
    [InlineData(PromotionStage.Veteran, true, false)]
    [InlineData(PromotionStage.Apex, true, true)]
    public void AnUnpromotedEnemyUsesItsVisualStageForStandeeRank(PromotionStage visualStage, bool veteran, bool apex)
    {
        StandeeRank rank = StandeeRank.Of(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Boss).WithVisualStage(visualStage));

        Assert.Equal(visualStage, rank.Stage);
        Assert.Equal(veteran, rank.Veteran);
        Assert.Equal(apex, rank.Apex);
    }
}
