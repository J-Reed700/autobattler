using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class PedestalGlowTests
{
    private static readonly Color Rim = new(0.2f, 0.4f, 0.6f);

    [Fact]
    public void ATier1PedestalGlowsItsRimColor() =>
        Assert.Equal(new PedestalGlow(Rim, 1.35f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Base), framed: false));

    [Fact]
    public void AVeteransPedestalGlowsBrighter() =>
        Assert.Equal(new PedestalGlow(Rim, 1.55f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Veteran), framed: false));

    [Fact]
    public void AnApexPedestalGlowsTowardApexGoldAndBrighterStill() =>
        Assert.Equal(new PedestalGlow(Rim.Lerp(AstralPalette.TierApexGold, 0.55f), 1.90f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Apex), framed: false));

    [Fact]
    public void AFramedPedestalGlowsJustUnderAnApexOneAtAnyTier()
    {
        Assert.Equal(new PedestalGlow(Rim, 1.85f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Base), framed: true));
        Assert.Equal(new PedestalGlow(Rim, 1.85f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Veteran), framed: true));
        Assert.Equal(new PedestalGlow(Rim.Lerp(AstralPalette.TierApexGold, 0.55f), 1.85f), PedestalGlow.Of(Rim, AtStage(PromotionStage.Apex), framed: true));
    }

    private static StandeeRank AtStage(PromotionStage stage) => new(Large: false, Hero: false, stage, UnitFootprint.Single);
}
