using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Overlay.Preview;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Overlay.Preview;

public sealed class DeploymentPreviewBadgesTests
{
    [Theory]
    [InlineData(TargetReason.Taunted, "TAUNTED")]
    [InlineData(TargetReason.Guarded, "GUARDED")]
    [InlineData(TargetReason.CommanderDefense, "PEEL")]
    [InlineData(TargetReason.Role, "TAKES AGGRO")]
    [InlineData(TargetReason.Threat, "TAKES AGGRO")]
    [InlineData(TargetReason.CommanderHunt, "TAKES AGGRO")]
    public void RedirectCaptionFormatsEveryTargetReason(TargetReason reason, string expected)
    {
        Assert.Equal(expected, DeploymentPreviewBadges.RedirectCaption(reason));
    }

    [Fact]
    public void RedirectCaptionThrowsOnUnhandledReason()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DeploymentPreviewBadges.RedirectCaption((TargetReason)99));
    }

    [Fact]
    public void SynergyBreakthroughCaptionReturnsNullWithoutTierCrossingAndFormatsWhenCrossed()
    {
        Assert.Null(DeploymentPreviewBadges.SynergyBreakthroughCaption([
            new SynergyDeltaSnapshot(UnitTrait.Aegis, 0, 1, 0, 0)
        ]));

        string? caption = DeploymentPreviewBadges.SynergyBreakthroughCaption([
            new SynergyDeltaSnapshot(UnitTrait.Aegis, 1, 2, 0, 1),
            new SynergyDeltaSnapshot(UnitTrait.Flux, 0, 1, 0, 0),
            new SynergyDeltaSnapshot(UnitTrait.Chrono, 3, 4, 1, 2)
        ]);

        Assert.Equal("AEGIS TIER 1!  ·  CHRONO TIER 2!", caption);
    }
}
