using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// The figures are the shipped content's, from units.json and cards.json.
public sealed class UnitBaseStatsTests
{
    private static readonly UnitBaseStats BaseStats = new(ShippedCatalog.Instance);

    [Theory]
    [InlineData("commander_vaelis", 12, 16, 3)]
    [InlineData("breach_trooper", 10, 5, 1)]
    [InlineData("plasma_marksman", 11, 10, 4)]
    public void TheStatsAreTheUnitsContent(string unit, int attack, int flux, int range)
    {
        var id = new UnitDefId(unit);

        Assert.Equal((attack, flux, range), (BaseStats.Attack(id), BaseStats.Flux(id), BaseStats.Range(id)));
    }

    [Theory]
    [InlineData("bone_drone", 1)]
    [InlineData("aegis_bulwark", 3)]
    public void TheCardCostIsTheEnergyOfTheUnitCardThatDeploysTheUnit(string unit, int cost) =>
        Assert.Equal(cost, BaseStats.CardEnergyCost(new UnitDefId(unit)));

    [Fact]
    public void AUnitNoCardDeploysHasNoCardCost() =>
        Assert.Throws<InvalidOperationException>(() => BaseStats.CardEnergyCost(new UnitDefId("breach_trooper")));
}
