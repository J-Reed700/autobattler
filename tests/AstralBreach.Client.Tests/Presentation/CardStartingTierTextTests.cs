using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CardStartingTierTextTests
{
    [Fact]
    public void OnlyAPromotedTierHasABadge()
    {
        Assert.Equal("UNIT", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Base));
        Assert.Equal($"UNIT · {PromotionStageText.Stars(PromotionTiers.Veteran)}", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran));
        Assert.Equal($"UNIT · {PromotionStageText.Stars(PromotionTiers.Apex)}", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Apex));
    }

    [Fact]
    public void ATagTakesTheBadgeOfAPromotedTierAfterADot()
    {
        Assert.Equal("UNIT", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Base));
        Assert.Equal($"UNIT · {PromotionStageText.Stars(PromotionTiers.Veteran)}", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran));
    }

    [Fact]
    public void AJumpShowsTheStarsOfBothTiers()
    {
        Assert.Equal(
            $"{PromotionStageText.Stars(PromotionTiers.Base)} → {PromotionStageText.Stars(PromotionTiers.Veteran)}",
            CardStartingTierText.Jump(PromotionTiers.Base, PromotionTiers.Veteran));
    }
}
