using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class PedestalGlowTests
{
    private static readonly Color Rim = new(0.2f, 0.4f, 0.6f);

    [Fact]
    public void ATier1PedestalGlowsItsRimColor() =>
        Assert.Equal(new PedestalGlow(Rim, 1.85f), PedestalGlow.Of(Rim, AtTier(1), framed: false));

    [Fact]
    public void AVeteransPedestalGlowsBrighter() =>
        Assert.Equal(new PedestalGlow(Rim, 2.15f), PedestalGlow.Of(Rim, AtTier(2), framed: false));

    [Fact]
    public void AnApexPedestalGlowsTowardApexGoldAndBrighterStill() =>
        Assert.Equal(new PedestalGlow(Rim.Lerp(AstralPalette.TierApexGold, 0.55f), 2.60f), PedestalGlow.Of(Rim, AtTier(3), framed: false));

    [Fact]
    public void AFramedPedestalGlowsJustUnderAnApexOneAtAnyTier()
    {
        Assert.Equal(new PedestalGlow(Rim, 2.55f), PedestalGlow.Of(Rim, AtTier(1), framed: true));
        Assert.Equal(new PedestalGlow(Rim, 2.55f), PedestalGlow.Of(Rim, AtTier(2), framed: true));
        Assert.Equal(new PedestalGlow(Rim.Lerp(AstralPalette.TierApexGold, 0.55f), 2.55f), PedestalGlow.Of(Rim, AtTier(3), framed: true));
    }

    private static StandeeRank AtTier(int tier) => new(Large: false, Hero: false, tier);
}
