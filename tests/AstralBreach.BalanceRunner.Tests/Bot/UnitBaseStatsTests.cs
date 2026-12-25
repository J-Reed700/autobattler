using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// The figures are the shipped content's, from units.json and cards.json.
public sealed class UnitBaseStatsTests
{
    private static readonly UnitBaseStats BaseStats = new(ShippedContent.Catalog);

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

    [Fact]
    public void ATemperedConstructWithoutAUnitCardUsesItsCheapestConstructOrderCost()
    {
        var construct = new UnitDefId("zz_synthetic_construct");
        CardDefinition cheapOrder = ConstructOrder("zz_construct_order_2", construct, energy: 2);
        CardDefinition costlyOrder = ConstructOrder("zz_construct_order_3", construct, energy: 3);
        var withBothOrders = new ModifiedCatalog(ShippedContent.Catalog, [], [], [cheapOrder, costlyOrder]);
        var withOnlyCostly = new ModifiedCatalog(ShippedContent.Catalog, [], [], [costlyOrder]);

        Assert.Equal(2, new UnitBaseStats(withBothOrders).PromotionEnergyCost(construct));
        Assert.Equal(3, new UnitBaseStats(withOnlyCostly).PromotionEnergyCost(construct));
    }

    [Fact]
    public void PromotionEnergyCostPrefersAUnitCardOverACheaperConstructOrder()
    {
        var construct = new UnitDefId("zz_synthetic_construct");
        CardDefinition cheapOrder = ConstructOrder("zz_construct_order_1", construct, energy: 1);
        CardDefinition unitTemplate = ShippedContent.Catalog.GetCard(new CardDefId("card_aegis_bulwark"));
        CardDefinition constructUnitCard = unitTemplate with
        {
            Id = new CardDefId("zz_construct_unit_card"),
            Cost = unitTemplate.Cost with { Energy = 5 },
            Play = unitTemplate.Play with { DeployUnitDefId = construct }
        };
        var catalog = new ModifiedCatalog(ShippedContent.Catalog, [], [], [cheapOrder, constructUnitCard]);

        Assert.Equal(5, new UnitBaseStats(catalog).PromotionEnergyCost(construct));
    }

    [Fact]
    public void AnUnproducibleUnitHasNoPromotionEnergyCost() =>
        Assert.Throws<InvalidOperationException>(() => BaseStats.PromotionEnergyCost(new UnitDefId("breach_trooper")));

    [Fact]
    public void CardEnergyCostChoosesLowestOrdinalCardIdWhenMultipleUnitCardsDeployTheSameUnit()
    {
        var unit = new UnitDefId("zz_shared_unit");
        CardDefinition template = ShippedContent.Catalog.GetCard(new CardDefId("card_aegis_bulwark"));
        CardDefinition higher = template with
        {
            Id = new CardDefId("zz_card_b"),
            Cost = template.Cost with { Energy = 7 },
            Play = template.Play with { DeployUnitDefId = unit }
        };
        CardDefinition lower = template with
        {
            Id = new CardDefId("zz_card_a"),
            Cost = template.Cost with { Energy = 2 },
            Play = template.Play with { DeployUnitDefId = unit }
        };
        var catalog = new ModifiedCatalog(ShippedContent.Catalog, [], [], [higher, lower]);

        Assert.Equal(2, new UnitBaseStats(catalog).CardEnergyCost(unit));
    }

    private static CardDefinition ConstructOrder(string id, UnitDefId construct, int energy) =>
        new(
            new CardDefId(id),
            id,
            "Tempers a synthetic construct.",
            FactionTag.Neutral,
            new CardCost(Energy: energy),
            new CardPlay(
                CardType.Order,
                CardTargetRule.None,
                OrderEffects: [new ForgeConstructStep(construct, AttackBonus: 1, MaxHpBonus: 1, ShieldBonus: 1)]));
}
