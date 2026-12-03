using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Progression;

public sealed class DraftPoolsTests
{
    private static readonly CommanderDefinition Commander = ShippedContent.Catalog.GetCommander(new CommanderDefId("kaelen"));

    [Fact]
    public void ThePoolHoldsTheNonStarterCardsOfTheFactionAndOfNoFactionInIdOrder()
    {
        var pool = DraftPools.CardsFor(ShippedContent.Catalog, Commander);

        Assert.NotEmpty(pool);
        Assert.Equal(pool.OrderBy(id => id.Value, StringComparer.Ordinal), pool);
        Assert.All(pool, id =>
        {
            CardDefinition card = ShippedContent.Catalog.GetCard(id);
            Assert.NotEqual(CardRarity.Starter, card.Rarity);
            Assert.True(
                string.Equals(card.FactionTag, Commander.FactionTag, StringComparison.OrdinalIgnoreCase) || CommanderRoster.IsNeutral(card.FactionTag));
        });
    }

    [Fact]
    public void ACommanderWithNothingToDraftIsRejectedByName()
    {
        string[] allDraftable = [.. ShippedContent.Catalog.Cards.Values.Where(c => c.Rarity != CardRarity.Starter).Select(c => c.Id.Value)];
        var catalog = new CatalogWithout(ShippedContent.Catalog, allDraftable);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => DraftPools.CardsFor(catalog, Commander));

        Assert.Contains("'kaelen'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRelicsOfARarityAreInIdOrder()
    {
        var bosses = DraftPools.RelicsOf(ShippedContent.Catalog, RelicRarity.Boss);

        Assert.NotEmpty(bosses);
        Assert.Equal(bosses.OrderBy(id => id.Value, StringComparer.Ordinal), bosses);
    }
}
