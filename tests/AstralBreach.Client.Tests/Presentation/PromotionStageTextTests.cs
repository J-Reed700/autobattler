using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class PromotionStageTextTests
{
    [Fact]
    public void EachTierShowsAsManyStarsAsItsStageCounts()
    {
        foreach (PromotionStage stage in Enum.GetValues<PromotionStage>())
        {
            Assert.Equal(stage.Stars(), PromotionStageText.Stars(stage).Length);
            Assert.Equal(PromotionStageText.Stars(stage), PromotionStageText.Stars(stage.Stars()));
        }
    }

    [Theory]
    [InlineData(PromotionStage.Base, "Base")]
    [InlineData(PromotionStage.Veteran, "Veteran")]
    [InlineData(PromotionStage.Apex, "Apex")]
    public void AStageIsNamedWithItsStars(PromotionStage stage, string name) =>
        Assert.Equal($"{PromotionStageText.Stars(stage)} {name}", PromotionStageText.Named(stage));

    [Fact]
    public void ATierIsNamedAfterItsStage() =>
        Assert.Equal(PromotionStageText.Named(PromotionStage.Veteran), PromotionStageText.Named(PromotionTiers.Veteran));

    [Fact]
    public void ATierPastApexHasNoName() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionStageText.Named(PromotionTiers.PastApex));
}
