using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class AuraGlowTests
{
    private static readonly Color Rim = new(0.2f, 0.4f, 0.6f);

    [Fact]
    public void AUnitBelowTheApexThatIsNeitherLargeNorAHeroCastsNoLight() =>
        Assert.Equal(new AuraGlow(false, Rim, 1.4f), AuraGlow.Of(new StandeeRank(Large: false, Hero: false, Tier: 2), Rim));

    [Fact]
    public void ALargeUnitCastsItsRimColorEvenAsAnApexHero()
    {
        Assert.Equal(new AuraGlow(true, Rim, 1.4f), AuraGlow.Of(new StandeeRank(Large: true, Hero: false, Tier: 1), Rim));
        Assert.Equal(new AuraGlow(true, Rim, 1.4f), AuraGlow.Of(new StandeeRank(Large: true, Hero: true, Tier: 3), Rim));
    }

    [Fact]
    public void AnApexUnitCastsApexGoldEvenAsAHero()
    {
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.80f), AuraGlow.Of(new StandeeRank(Large: false, Hero: false, Tier: 3), Rim));
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.80f), AuraGlow.Of(new StandeeRank(Large: false, Hero: true, Tier: 3), Rim));
    }

    [Fact]
    public void AHeroCastsGold() =>
        Assert.Equal(new AuraGlow(true, AstralPalette.Gold, 1.65f), AuraGlow.Of(new StandeeRank(Large: false, Hero: true, Tier: 1), Rim));
}
