using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Run;

public sealed class PromotionStageTests
{
    [Theory]
    [InlineData(1, PromotionStage.Base)]
    [InlineData(2, PromotionStage.Veteran)]
    [InlineData(3, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.PastApex)]
    [InlineData(7, PromotionStage.PastApex)]
    public void ATierStandsAtItsStage(int tier, PromotionStage stage) => Assert.Equal(stage, PromotionTiers.StageOf(tier));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ATierBelowTheFirstIsRefused(int tier) => Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.StageOf(tier));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    public void ATierIsPromotedExactlyWhenItsStageIs(int tier) => Assert.Equal(PromotionTiers.StageOf(tier).IsPromoted(), PromotionTiers.IsPromoted(tier));

    [Fact]
    public void ATierBelowTheFirstHasNoPromotionToAnswer() => Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.IsPromoted(0));

    [Fact]
    public void TheStagesAreOrderedByPromotion() => Assert.True(PromotionStage.Base < PromotionStage.Veteran && PromotionStage.Veteran < PromotionStage.Apex && PromotionStage.Apex < PromotionStage.PastApex);

    [Theory]
    [InlineData(PromotionStage.Base, false, false, 1)]
    [InlineData(PromotionStage.Veteran, true, false, 2)]
    [InlineData(PromotionStage.Apex, true, true, 3)]
    [InlineData(PromotionStage.PastApex, true, true, 4)]
    public void AStageAnswersWhatItMeans(PromotionStage stage, bool promoted, bool apex, int stars)
    {
        Assert.Equal(promoted, stage.IsPromoted());
        Assert.Equal(apex, stage.HasReachedApex());
        Assert.Equal(stars, stage.Stars());
    }

    [Theory]
    [InlineData(PromotionStage.Base, PromotionStage.Apex, PromotionStage.Apex)]
    [InlineData(PromotionStage.PastApex, PromotionStage.Veteran, PromotionStage.PastApex)]
    [InlineData(PromotionStage.Veteran, PromotionStage.Veteran, PromotionStage.Veteran)]
    public void TheFurthestStageIsTheOneFurtherAlongThePath(PromotionStage first, PromotionStage second, PromotionStage furthest) =>
        Assert.Equal(furthest, PromotionStages.Furthest(first, second));

    [Fact]
    public void AStageOutsideThePathIsRefused()
    {
        var unknown = (PromotionStage)99;

        Assert.Throws<ArgumentOutOfRangeException>(() => unknown.IsPromoted());
        Assert.Throws<ArgumentOutOfRangeException>(() => unknown.HasReachedApex());
        Assert.Throws<ArgumentOutOfRangeException>(() => unknown.Stars());
    }
}
