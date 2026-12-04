using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

/// <summary>The runner drafts a card at the level the run itself would: the relics' modifiers and the card's type decide.</summary>
public sealed class DraftedCardLevelsTests
{
    private static readonly DraftedCardLevels Levels = new(ShippedContent.Catalog);

    private static RelicDefId[] UpgradingRelics =>
        [.. ShippedContent.Catalog.Relics.Values.Where(r => r.Modifiers.Run.UpgradeDraftedUnits == true).Select(r => r.Id)];

    private static CardDefId CardOf(CardType type) =>
        ShippedContent.Catalog.Cards.Values.First(c => c.Play.CardType == type).Id;

    [Fact]
    public void EveryRelicThatUpgradesDraftedUnitsUpgradesAUnitAndABannerCard()
    {
        Assert.NotEmpty(UpgradingRelics);

        foreach (RelicDefId relic in UpgradingRelics)
        {
            Assert.Equal(CardUpgradeLevel.Upgraded, Levels.LevelFor(CardOf(CardType.Unit), [relic]));
            Assert.Equal(CardUpgradeLevel.Upgraded, Levels.LevelFor(CardOf(CardType.Banner), [relic]));
        }
    }

    [Fact]
    public void AnOrderOrAugmentCardIsNotUpgraded()
    {
        Assert.Equal(0, Levels.LevelFor(CardOf(CardType.Order), UpgradingRelics));
        Assert.Equal(0, Levels.LevelFor(CardOf(CardType.Augment), UpgradingRelics));
    }

    [Fact]
    public void WithoutAnUpgradingRelicACardIsNotUpgraded()
    {
        RelicDefId plain = ShippedContent.Catalog.Relics.Values.First(r => r.Modifiers.Run.UpgradeDraftedUnits != true).Id;

        Assert.Equal(0, Levels.LevelFor(CardOf(CardType.Unit), []));
        Assert.Equal(0, Levels.LevelFor(CardOf(CardType.Unit), [plain]));
    }

    [Fact]
    public void ARelicTheCatalogLacksIsNamedInTheError()
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(
            () => Levels.LevelFor(CardOf(CardType.Unit), [new RelicDefId("no_such_relic")]));

        Assert.Equal("Unknown relic 'no_such_relic'.", error.Message);
    }
}
