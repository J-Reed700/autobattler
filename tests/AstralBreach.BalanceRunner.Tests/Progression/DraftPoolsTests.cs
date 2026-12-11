using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using AstralBreach.Domain.Run.Picking;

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
            Assert.True(OfferableCards.IsOfferedTo(ShippedContent.Catalog.GetCard(id), Commander.FactionTag));
        });
    }

    [Fact]
    public void ACommanderWithNothingToDraftIsRejectedByName()
    {
        string[] allDraftable = [.. ShippedContent.Catalog.Cards.Values.Where(c => !c.IsStarter).Select(c => c.Id.Value)];
        var catalog = new ModifiedCatalog(ShippedContent.Catalog, allDraftable);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => DraftPools.CardsFor(catalog, Commander));

        Assert.Contains("'kaelen'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRelicsAreInIdOrder()
    {
        var relics = DraftPools.Relics(ShippedContent.Catalog);

        Assert.NotEmpty(relics);
        Assert.Equal(relics.OrderBy(relic => relic.Id.Value, StringComparer.Ordinal), relics);
    }
}
