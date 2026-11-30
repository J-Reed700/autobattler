using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;
using Godot;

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
    public void EachColoredTraitHasItsColor()
    {
        Assert.Equal(AstralPalette.ForgeMoltenGold, StandeeRimPalette.OfTrait(UnitTrait.Forge));
        Assert.Equal(AstralPalette.EclipseViolet, StandeeRimPalette.OfTrait(UnitTrait.Eclipse));
        Assert.Equal(AstralPalette.KineticCrimson, StandeeRimPalette.OfTrait(UnitTrait.Kinetic));
        Assert.Equal(AstralPalette.ChronoEmerald, StandeeRimPalette.OfTrait(UnitTrait.Chrono));
        Assert.Equal(AstralPalette.ReefOrchid, StandeeRimPalette.OfTrait(UnitTrait.Swarm));
        Assert.Equal(AstralPalette.ReefOrchid, StandeeRimPalette.OfTrait(UnitTrait.Blight));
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
    public void ATraitsColorOutranksTheWordsInTheId()
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player).WithTraits([UnitTrait.Kinetic]).AsDefinition("starforged_sentinel");

        Assert.Equal(AstralPalette.KineticCrimson, StandeeRimPalette.Of(unit));
    }

    [Theory]
    [InlineData("forge", "forge")]
    [InlineData("solarius", "forge")]
    [InlineData("starforged", "forge")]
    [InlineData("eclipse", "eclipse")]
    [InlineData("selene", "eclipse")]
    [InlineData("solar", "eclipse")]
    [InlineData("umbral", "eclipse")]
    [InlineData("kinetic", "kinetic")]
    [InlineData("varek", "kinetic")]
    [InlineData("vector", "kinetic")]
    [InlineData("chrono", "chrono")]
    [InlineData("vexia", "chrono")]
    [InlineData("temporal", "chrono")]
    [InlineData("rift_obelisk", "chrono")]
    [InlineData("ossuary", "swarm")]
    [InlineData("blight", "swarm")]
    [InlineData("plague", "swarm")]
    [InlineData("chitin", "swarm")]
    [InlineData("void_leech", "swarm")]
    [InlineData("nanite", "swarm")]
    public void EachWordInAnIdGivesItsGroupsColor(string word, string group)
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player).AsDefinition($"test_{word}_unit");

        Assert.Equal(GroupColor(group), StandeeRimPalette.Of(unit));
    }

    [Fact]
    public void AnIdsWordsMatchInAnyCase() =>
        Assert.Equal(AstralPalette.EclipseViolet, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsDefinition("TEST_UMBRAL_UNIT")));

    [Theory]
    [InlineData("umbral_forge", "forge")]
    [InlineData("vector_eclipse", "eclipse")]
    [InlineData("temporal_kinetic", "kinetic")]
    [InlineData("blight_chrono", "chrono")]
    public void AnEarlierGroupsWordOutranksALaterGroups(string id, string group) =>
        Assert.Equal(GroupColor(group), StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsDefinition(id)));

    [Fact]
    public void ASwarmTakesTheLastGroupsColorWhateverItsId() =>
        Assert.Equal(AstralPalette.ReefOrchid, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Swarm)));

    [Fact]
    public void AnEarlierGroupsWordOutranksASwarmsClass()
    {
        UnitSnapshot swarm = StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Swarm).AsDefinition("vector_drones");

        Assert.Equal(AstralPalette.KineticCrimson, StandeeRimPalette.Of(swarm));
    }

    [Fact]
    public void ABannerWithNoOtherColorTakesTheBannerColor() =>
        Assert.Equal(AstralPalette.ForCardType(CardType.Banner), StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Banner)));

    [Fact]
    public void AnyOtherUnitTakesThePlayersAccent() =>
        Assert.Equal(AstralPalette.PlayerAccent, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player)));

    [Fact]
    public void AUnitWithNoTraitListIsColoredAsOneWithNoTraits() =>
        Assert.Equal(AstralPalette.PlayerAccent, StandeeRimPalette.Of(StandeeUnits.Of(Faction.Player).WithTraits(null)));

    private static Color GroupColor(string group) => group switch
    {
        "forge" => AstralPalette.ForgeMoltenGold,
        "eclipse" => AstralPalette.EclipseViolet,
        "kinetic" => AstralPalette.KineticCrimson,
        "chrono" => AstralPalette.ChronoEmerald,
        "swarm" => AstralPalette.ReefOrchid,
        _ => throw new ArgumentOutOfRangeException(nameof(group), group, "Not a word group."),
    };
}
