using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BoardOverlayTextTests
{
    [Fact]
    public void AStrikeBadgeNamesItsDamage() => Assert.Equal("12 DMG", BoardOverlayText.ForStrike(12));

    [Fact]
    public void AnAbilityBadgeLeadsWithAStarAndItsDamage() => Assert.Equal("★ 12", BoardOverlayText.ForAbility(12));

    [Fact]
    public void ABreachBadgeNamesItsPulse() => Assert.Equal("BREACH P3", BoardOverlayText.ForBreach(3));
}
