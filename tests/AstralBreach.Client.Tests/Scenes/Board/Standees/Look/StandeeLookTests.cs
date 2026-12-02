using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeLookTests
{
    private static readonly Color Frame = new(0.1f, 0.9f, 0.5f);

    [Fact]
    public void AnUnframedUnitIsLitInItsPalettesRimColor()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), frame: null);

        Assert.Equal(AstralPalette.Gold, look.Card.Rim);
        Assert.Equal(new PedestalGlow(AstralPalette.Gold, 1.85f), look.Pedestal);
        Assert.Equal(new AuraGlow(true, AstralPalette.Gold, 1.4f), look.Aura);
        Assert.Equal(0.0f, look.Card.TierGlow);
    }

    [Fact]
    public void AFramedPlayerCommanderIsLitInItsFrameAndFoiled()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), Frame);

        Assert.Equal(Frame, look.Card.Rim);
        Assert.Equal(new PedestalGlow(Frame, 2.55f), look.Pedestal);
        Assert.Equal(new AuraGlow(true, Frame, 1.4f), look.Aura);
        Assert.Equal(0.90f, look.Card.TierGlow);
    }

    [Fact]
    public void AFrameOnAnEnemyCommanderOnlyBrightensItsPedestal()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Commander), Frame);

        Assert.Equal(AstralPalette.Gold, look.Card.Rim);
        Assert.Equal(new PedestalGlow(AstralPalette.Gold, 2.55f), look.Pedestal);
        Assert.Equal(0.0f, look.Card.TierGlow);
    }

    [Fact]
    public void AFrameOnAPlayerChampionOnlyBrightensItsPedestal()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Player), Frame);

        Assert.Equal(AstralPalette.PlayerAccent, look.Card.Rim);
        Assert.Equal(new PedestalGlow(AstralPalette.PlayerAccent, 2.55f), look.Pedestal);
        Assert.Equal(0.0f, look.Card.TierGlow);
    }

    [Fact]
    public void AHeroIsFoiledWithoutAFrame() =>
        Assert.Equal(0.90f, StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsHero(), frame: null).Card.TierGlow);

    [Fact]
    public void AnApexUnitIsApexSizedAndHaloed()
    {
        UnitSnapshot apex = StandeeUnits.Of(Faction.Player).AtTier(3);

        StandeeLook look = StandeeLook.Of(apex, frame: null);

        Assert.True(look.Apex);
        Assert.Same(StandeeSize.Apex, look.Size);
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.80f), look.Aura);
    }

    [Fact]
    public void AUnitBelowTheApexIsNotHaloed() =>
        Assert.False(StandeeLook.Of(StandeeUnits.Of(Faction.Player).AtTier(2), frame: null).Apex);
}
