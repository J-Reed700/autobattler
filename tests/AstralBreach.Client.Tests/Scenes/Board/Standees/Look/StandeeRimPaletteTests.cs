using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class StandeeRimPaletteTests
{
    [Fact]
    public void ABossGlowsFluxVioletWhateverElseItIs()
    {
        UnitSnapshot boss = StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Boss).AsHero().WithTraits([UnitTrait.Forge]);

        Assert.Equal(AstralPalette.FluxViolet, StandeeRimPalette.Of(boss));
    }

    [Fact]
    public void ACommanderOfEitherSideGlowsGold()
    {
        Assert.Equal(AstralPalette.Gold, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander)));
        Assert.Equal(AstralPalette.Gold, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Commander)));
    }

    [Fact]
    public void AnEnemyGlowsInTheEnemyAccentWhateverItsTraitsOrHeroism()
    {
        UnitSnapshot enemy = StandeeUnits.Of(Faction.Enemy).AsHero().WithTraits([UnitTrait.Forge]).AsDefinition("umbral_wraith");

        Assert.Equal(AstralPalette.EnemyAccent, StandeeRimPalette.Of(enemy));
    }

    [Fact]
    public void ALegendaryHeroGlowsGoldWhateverItsTraits()
    {
        UnitSnapshot hero = StandeeUnits.Of(Faction.Player).AsHero().WithTraits([UnitTrait.Forge]);

        Assert.Equal(AstralPalette.Gold, StandeeRimPalette.Of(hero));
    }

    [Fact]
    public void EachColoredTraitTakesTheColorItHasOnEveryScreen()
    {
        UnitTrait[] colored = [UnitTrait.Forge, UnitTrait.Eclipse, UnitTrait.Kinetic, UnitTrait.Chrono, UnitTrait.Swarm, UnitTrait.Blight];

        Assert.All(colored, trait => Assert.Equal(AstralPalette.ForTrait(trait), StandeeRimPalette.OfTrait(trait)));
    }

    [Theory]
    [InlineData(UnitTrait.Aegis)]
    [InlineData(UnitTrait.Flux)]
    [InlineData(UnitTrait.Reaper)]
    public void SomeTraitsHaveNoColor(UnitTrait trait) => Assert.Null(StandeeRimPalette.OfTrait(trait));

    [Fact]
    public void ATraitOutsideTheEnumThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => StandeeRimPalette.OfTrait((UnitTrait)999));

    [Fact]
    public void AUnitTakesTheColorOfItsFirstTraitThatHasOne()
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player).WithTraits([UnitTrait.Aegis, UnitTrait.Chrono, UnitTrait.Forge]);

        Assert.Equal(AstralPalette.ChronoEmerald, StandeeRimPalette.Of(unit));
    }

    [Fact]
    public void ASwarmWithNoOtherColorTakesTheSwarmRimColor() =>
        Assert.Equal(AstralPalette.ReefOrchid, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Swarm)));

    [Fact]
    public void ABannerWithNoOtherColorTakesTheBannerColor() =>
        Assert.Equal(AstralPalette.ForCardType(CardType.Banner), StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Banner)));

    [Fact]
    public void AnyOtherUnitTakesThePlayersAccent() =>
        Assert.Equal(AstralPalette.PlayerAccent, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player)));

    [Fact]
    public void AUnitWithNoTraitListIsColoredAsOneWithNoTraits() =>
        Assert.Equal(AstralPalette.PlayerAccent, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).WithTraits(null)));

    [Fact]
    public void AnUnknownUnitClassThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass((UnitClass)999)));
}
