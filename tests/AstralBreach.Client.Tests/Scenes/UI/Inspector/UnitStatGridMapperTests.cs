using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class UnitStatGridMapperTests
{
    private readonly IContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void TheGridReadsHpShieldAttackFluxArmorRangeAndHasteInOrder()
    {
        IReadOnlyList<StatCellModel> grid = Map(DossierUnits.Ally.Shielded(4));

        Assert.Equal(["HP", "SHD", "ATK", "FLX", "ARM", "RNG", "HST"], grid.Select(cell => cell.Key));
        Assert.Equal(["20", "4", "5", "0", "0", "1", "1.0"], grid.Select(cell => cell.Value));
    }

    [Fact]
    public void HpIsGreenAndAShieldCyanUnlessThereIsNone()
    {
        Assert.Equal(AstralPalette.HpGreen, Ink(DossierUnits.Ally, "HP"));
        Assert.Equal(AstralPalette.ShieldCyan, Ink(DossierUnits.Ally.Shielded(4), "SHD"));
        Assert.Equal(AstralPalette.TextDim, Ink(DossierUnits.Ally, "SHD"));
    }

    [Fact]
    public void StatsAtTheirTiersAreUntinted()
    {
        UnitSnapshot unit = DossierUnits.Ally.Striking(attack: 20, flux: 10, armor: 2);

        Assert.Equal(AstralPalette.TextPrimary, Ink(unit, "ATK"));
        Assert.Equal(AstralPalette.FluxViolet, Ink(unit, "FLX"));
        Assert.Equal(AstralPalette.AccentBrass, Ink(unit, "ARM"));
        Assert.Equal(AstralPalette.TextPrimary, Ink(unit, "RNG"));
        Assert.Equal(AstralPalette.PlayerAccent, Ink(unit, "HST"));
    }

    [Fact]
    public void StatsRaisedAboveTheirTiersAreTinted()
    {
        UnitSnapshot unit = DossierUnits.Ally.Striking(attack: 21, flux: 11, armor: 3);

        Assert.Equal(AstralPalette.ForgeMoltenGold, Ink(unit, "ATK"));
        Assert.Equal(AstralPalette.EclipseViolet, Ink(unit, "FLX"));
        Assert.Equal(AstralPalette.ArmamentArmor, Ink(unit, "ARM"));
    }

    [Fact]
    public void AnArmamentsRangeAndHasteAreAddedToTheTiersAndTinted()
    {
        UnitSnapshot unit = DossierUnits.Ally.Armed("aug_arm_rail_carbine");

        Assert.Equal(new StatCellModel("RNG", "2", AstralPalette.ForgeMoltenGold), Cell(unit, "RNG"));
        Assert.Equal(new StatCellModel("HST", "1.1", AstralPalette.ForgeMoltenGold), Cell(unit, "HST"));
    }

    [Fact]
    public void TheAttackShownIsTheUnitsOwnNotItsArmamentsSum() => Assert.Equal("5", Cell(DossierUnits.Ally.Armed("aug_arm_rail_carbine"), "ATK").Value);

    private IReadOnlyList<StatCellModel> Map(UnitSnapshot unit) => UnitStatGridMapper.Map(unit, DossierDefinitions.Plain, _catalog);

    private StatCellModel Cell(UnitSnapshot unit, string key) => Map(unit).Single(cell => cell.Key == key);

    private Color Ink(UnitSnapshot unit, string key) => Cell(unit, key).Ink;
}
