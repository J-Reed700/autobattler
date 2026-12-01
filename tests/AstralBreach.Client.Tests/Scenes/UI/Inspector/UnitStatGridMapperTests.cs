using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class UnitStatGridMapperTests
{
    private static readonly UnitTierBaselineSnapshot Veteran = new(Attack: 20, Flux: 10, Armor: 2, Range: 3, Haste: 1.5);

    [Fact]
    public void TheGridReadsHpShieldAttackFluxArmorRangeAndHasteInOrder()
    {
        IReadOnlyList<StatCellModel> grid = UnitStatGridMapper.Map(DossierUnits.Ally.Shielded(4));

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
    public void TheRangeAndHasteShownAreTheOnesTheUnitStrikesWith()
    {
        UnitSnapshot unit = DossierUnits.Ally.Reaching(range: 4, haste: 0.99);

        Assert.Equal("4", Cell(unit, "RNG").Value);
        Assert.Equal("0.99", Cell(unit, "HST").Value);
    }

    [Fact]
    public void StatsAtWhatTheirTierGivesAreUntinted() =>
        AssertUntinted(VeteranWith(attack: 20, flux: 10, armor: 2, range: 3, haste: 1.5));

    [Fact]
    public void StatsLoweredBelowWhatTheirTierGivesAreUntinted() =>
        AssertUntinted(VeteranWith(attack: 19, flux: 9, armor: 1, range: 2, haste: 1.4));

    [Fact]
    public void AHasteOffItsTiersOnlyByRoundingIsUntinted() =>
        Assert.Equal(AstralPalette.PlayerAccent, Ink(VeteranWith(attack: 20, flux: 10, armor: 2, range: 3, haste: 1.5 + 1e-9), "HST"));

    [Fact]
    public void StatsRaisedAboveWhatTheirTierGivesAreTinted()
    {
        UnitSnapshot unit = VeteranWith(attack: 21, flux: 11, armor: 3, range: 4, haste: 1.6);

        Assert.Equal(AstralPalette.ForgeMoltenGold, Ink(unit, "ATK"));
        Assert.Equal(AstralPalette.EclipseViolet, Ink(unit, "FLX"));
        Assert.Equal(AstralPalette.ArmamentArmor, Ink(unit, "ARM"));
        Assert.Equal(AstralPalette.ForgeMoltenGold, Ink(unit, "RNG"));
        Assert.Equal(AstralPalette.ForgeMoltenGold, Ink(unit, "HST"));
    }

    [Fact]
    public void AnArmamentsBonusesAreShownOnceInTheStatsTheUnitStrikesWith()
    {
        // The battle has already added the rail carbine's +7 Attack, +1 Range and +0.10 Haste to the unit's stats.
        UnitSnapshot unit = DossierUnits.Ally.Armed("aug_arm_rail_carbine").Striking(attack: 12, flux: 0, armor: 0).Reaching(range: 2, haste: 1.1);

        Assert.Equal(new StatCellModel("ATK", "12", AstralPalette.ForgeMoltenGold), Cell(unit, "ATK"));
        Assert.Equal(new StatCellModel("RNG", "2", AstralPalette.ForgeMoltenGold), Cell(unit, "RNG"));
        Assert.Equal(new StatCellModel("HST", "1.1", AstralPalette.ForgeMoltenGold), Cell(unit, "HST"));
    }

    private static UnitSnapshot VeteranWith(int attack, int flux, int armor, int range, double haste) =>
        DossierUnits.Ally.WithTierBaseline(Veteran).Striking(attack, flux, armor).Reaching(range, haste);

    private static void AssertUntinted(UnitSnapshot unit)
    {
        Assert.Equal(AstralPalette.TextPrimary, Ink(unit, "ATK"));
        Assert.Equal(AstralPalette.FluxViolet, Ink(unit, "FLX"));
        Assert.Equal(AstralPalette.AccentBrass, Ink(unit, "ARM"));
        Assert.Equal(AstralPalette.TextPrimary, Ink(unit, "RNG"));
        Assert.Equal(AstralPalette.PlayerAccent, Ink(unit, "HST"));
    }

    private static StatCellModel Cell(UnitSnapshot unit, string key) => UnitStatGridMapper.Map(unit).Single(cell => cell.Key == key);

    private static Color Ink(UnitSnapshot unit, string key) => Cell(unit, key).Ink;
}
