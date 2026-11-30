using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

/// <summary>The runner drafts a card at the level the run itself would: the relics' modifiers and the card's type decide.</summary>
public sealed class DraftedCardUpgradeTests
{
    private static readonly DraftedCardUpgrade Upgrade = new(ShippedCatalog.Instance);

    private static RelicDefId[] UpgradingRelics =>
        [.. ShippedCatalog.Instance.Relics.Values.Where(r => r.Modifiers?.UpgradeDraftedUnits == true).Select(r => r.Id)];

    private static CardDefId CardOf(CardType type) =>
        ShippedCatalog.Instance.Cards.Values.First(c => c.CardType == type).Id;

    [Fact]
    public void EveryRelicThatUpgradesDraftedUnitsUpgradesAUnitAndABannerCard()
    {
        Assert.NotEmpty(UpgradingRelics);

        foreach (RelicDefId relic in UpgradingRelics)
        {
            Assert.Equal(CardInstance.UpgradedLevel, Upgrade.LevelFor(CardOf(CardType.Unit), [relic]));
            Assert.Equal(CardInstance.UpgradedLevel, Upgrade.LevelFor(CardOf(CardType.Banner), [relic]));
        }
    }

    [Fact]
    public void AnOrderOrAugmentCardIsNotUpgraded()
    {
        Assert.Equal(0, Upgrade.LevelFor(CardOf(CardType.Order), UpgradingRelics));
        Assert.Equal(0, Upgrade.LevelFor(CardOf(CardType.Augment), UpgradingRelics));
    }

    [Fact]
    public void WithoutAnUpgradingRelicACardIsNotUpgraded()
    {
        RelicDefId plain = ShippedCatalog.Instance.Relics.Values.First(r => r.Modifiers?.UpgradeDraftedUnits != true).Id;

        Assert.Equal(0, Upgrade.LevelFor(CardOf(CardType.Unit), []));
        Assert.Equal(0, Upgrade.LevelFor(CardOf(CardType.Unit), [plain]));
    }

    [Fact]
    public void ARelicTheCatalogLacksIsNamedInTheError()
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(
            () => Upgrade.LevelFor(CardOf(CardType.Unit), [new RelicDefId("no_such_relic")]));

        Assert.Equal("Unknown relic 'no_such_relic'.", error.Message);
    }
}
