using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class AuraGlowTests
{
    private static readonly Color Rim = new(0.2f, 0.4f, 0.6f);

    [Fact]
    public void AUnitBelowTheApexThatIsNeitherLargeNorAHeroCastsNoLight() =>
        Assert.Equal(new AuraGlow(false, Rim, 0.85f), AuraGlow.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Veteran, Footprint: UnitFootprint.Single), Rim));

    [Fact]
    public void ALargeUnitCastsItsRimColorEvenAsAnApexHero()
    {
        Assert.Equal(new AuraGlow(true, Rim, 0.85f), AuraGlow.Of(new StandeeRank(Large: true, Hero: false, Stage: PromotionStage.Base, Footprint: UnitFootprint.Single), Rim));
        Assert.Equal(new AuraGlow(true, Rim, 0.85f), AuraGlow.Of(new StandeeRank(Large: true, Hero: true, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single), Rim));
    }

    [Fact]
    public void AnApexUnitCastsApexGoldEvenAsAHero()
    {
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.15f), AuraGlow.Of(new StandeeRank(Large: false, Hero: false, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single), Rim));
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.15f), AuraGlow.Of(new StandeeRank(Large: false, Hero: true, Stage: PromotionStage.Apex, Footprint: UnitFootprint.Single), Rim));
    }

    [Fact]
    public void AHeroCastsGold() =>
        Assert.Equal(new AuraGlow(true, AstralPalette.Gold, 1.05f), AuraGlow.Of(new StandeeRank(Large: false, Hero: true, Stage: PromotionStage.Base, Footprint: UnitFootprint.Single), Rim));
}
