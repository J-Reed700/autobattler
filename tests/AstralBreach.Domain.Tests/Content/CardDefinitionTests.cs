using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>Which cards are heroes: every Heroic card, and every card that deploys a legendary hero.</summary>
public sealed class CardDefinitionTests
{
    private static readonly UnitDefinition Hero = LegendaryHero(new UnitDefId("solar_vanguard"));
    private static readonly UnitDefinition Trooper = new UnitDefinitionBuilder().Named(new UnitDefId("railgunner"), "Railgunner").Build();
    private static readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> Units =
        new Dictionary<UnitDefId, UnitDefinition> { [Hero.Id] = Hero, [Trooper.Id] = Trooper };

    [Fact]
    public void AHeroicCardIsAHeroWhateverItPlays()
    {
        Assert.True(Order(CardRarity.Heroic).IsHero(Units));
        Assert.True(Deploying(Trooper.Id, CardRarity.Heroic).IsHero(Units));
    }

    [Theory]
    [InlineData(CardRarity.Starter)]
    [InlineData(CardRarity.Common)]
    [InlineData(CardRarity.Rare)]
    public void ACardThatDeploysALegendaryHeroIsAHeroWhateverItsRarity(CardRarity rarity) =>
        Assert.True(Deploying(Hero.Id, rarity).IsHero(Units));

    [Theory]
    [InlineData(CardRarity.Starter)]
    [InlineData(CardRarity.Common)]
    [InlineData(CardRarity.Rare)]
    public void NoOtherCardIsAHero(CardRarity rarity)
    {
        Assert.False(Order(rarity).IsHero(Units));
        Assert.False(Deploying(Trooper.Id, rarity).IsHero(Units));
    }

    [Theory]
    [InlineData(CardRarity.Common)]
    [InlineData(CardRarity.Heroic)]
    public void ACardThatDeploysAUnitTheUnitsDontDefineCantBeJudged(CardRarity rarity) =>
        Assert.Throws<KeyNotFoundException>(() => Deploying(new UnitDefId("unit_missing"), rarity).IsHero(Units));

    private static CardDefinition Order(CardRarity rarity) => new(
        new CardDefId("card_order"),
        "Order",
        "Desc",
        FactionTags.Neutral,
        new CardCost(1),
        new CardPlay(CardType.Order, CardTargetRule.AnyEnemy),
        rarity);

    private static CardDefinition Deploying(UnitDefId unit, CardRarity rarity) => new(
        new CardDefId("card_unit"),
        "Unit",
        "Desc",
        FactionTags.Neutral,
        new CardCost(1),
        new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: unit),
        rarity);

    private static UnitDefinition LegendaryHero(UnitDefId id)
    {
        UnitDefinition unit = new UnitDefinitionBuilder().Named(id, "Solar Vanguard").Build();
        return unit with { Profile = unit.Profile with { IsLegendaryHero = true } };
    }
}
