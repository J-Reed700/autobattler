using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeLookTests
{
    private static readonly Color Primary = new(0.1f, 0.9f, 0.5f);
    private static readonly Color Secondary = new(0.9f, 0.7f, 0.2f);
    private static readonly FrameCosmeticLook Frame = FrameCosmeticLook.Of(CosmeticStyle.JadeRim, new CosmeticPaint(Primary, Secondary));
    private static readonly CommanderFrameEcho Echo = new(Primary, Secondary);

    [Fact]
    public void AnUnframedUnitIsLitInItsPalettesRimColor()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), frame: null, setResonance: 0.0f, echo: null);

        Assert.Equal(AstralPalette.Gold, look.Card.Rim);
        Assert.Equal(new PedestalGlow(AstralPalette.Gold, 1.35f), look.Pedestal);
        Assert.Equal(new AuraGlow(true, AstralPalette.Gold, 0.85f), look.Aura);
        Assert.Equal(0.0f, look.Card.TierGlow);
        Assert.Equal(CardFramePaint.None, look.Card.Frame);
    }

    [Fact]
    public void AFramedPlayerCommanderIsLitInItsFrameAndFoiledWithResonanceBoost()
    {
        StandeeLook look = StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), Frame, setResonance: 1.0f, echo: null);

        Assert.Equal(Primary, look.Card.Rim);
        Assert.Equal(new PedestalGlow(Primary, 1.85f), look.Pedestal);
        Assert.Equal(new AuraGlow(true, Primary.Lerp(Secondary, 0.35f), 1.10f), look.Aura);
        Assert.Equal(0.90f, look.Card.TierGlow);
        Assert.Equal(new CardFramePaint(6, Primary, Secondary, 1.0f), look.Card.Frame);
    }

    [Fact]
    public void AnUnframedResonantCommanderStillReceivesAuraResonanceBoost()
    {
        UnitSnapshot commander = StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander);
        StandeeLook plain = StandeeLook.Of(commander, frame: null, setResonance: 0.0f, echo: null);
        StandeeLook resonant = StandeeLook.Of(commander, frame: null, setResonance: 0.6f, echo: null);

        Assert.True(resonant.Aura.Visible);
        Assert.True(resonant.Aura.Energy > plain.Aura.Energy);
    }

    [Fact]
    public void AHeroIsFoiledWithoutAFrame() =>
        Assert.Equal(0.90f, StandeeLook.Of(StandeeUnits.Of(Faction.Player).AsHero(), frame: null, setResonance: 0.0f, echo: null).Card.TierGlow);

    [Fact]
    public void AnApexUnitIsApexSizedAndHaloed()
    {
        UnitSnapshot apex = StandeeUnits.Of(Faction.Player).AtTier(3);

        StandeeLook look = StandeeLook.Of(apex, frame: null, setResonance: 0.0f, echo: null);

        Assert.True(look.Apex);
        Assert.Same(StandeeSize.Apex, look.Size);
        Assert.Equal(new AuraGlow(true, AstralPalette.TierApexGold, 1.15f), look.Aura);
    }

    [Fact]
    public void AUnitBelowTheApexIsNotHaloed() =>
        Assert.False(StandeeLook.Of(StandeeUnits.Of(Faction.Player).AtTier(2), frame: null, setResonance: 0.0f, echo: null).Apex);

    [Fact]
    public void CommanderFrameEchoTintsPlayerBannersAndPedestalsButLeavesEnemiesAndCardsClear()
    {
        UnitSnapshot banner = StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Banner);
        UnitSnapshot trooper = StandeeUnits.Of(Faction.Player);
        UnitSnapshot enemy = StandeeUnits.Of(Faction.Enemy);

        StandeeLook bannerLook = StandeeLook.Of(banner, frame: null, setResonance: 0.0f, Echo);
        StandeeLook trooperLook = StandeeLook.Of(trooper, frame: null, setResonance: 0.0f, Echo);
        StandeeLook enemyLook = StandeeLook.Of(enemy, frame: null, setResonance: 0.0f, Echo);

        Assert.NotEqual(StandeeRimPalette.Of(banner), bannerLook.Card.Rim);
        Assert.NotEqual(StandeeRimPalette.Of(banner), bannerLook.Pedestal.Color);
        Assert.Equal(StandeeRimPalette.Of(trooper), trooperLook.Card.Rim);
        Assert.NotEqual(StandeeRimPalette.Of(trooper), trooperLook.Pedestal.Color);
        Assert.Equal(StandeeRimPalette.Of(enemy), enemyLook.Card.Rim);
        Assert.Equal(StandeeRimPalette.Of(enemy), enemyLook.Pedestal.Color);
    }
}
