using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Progression;

public sealed class StarterKitTests
{
    private static readonly CommanderDefinition Commander = ShippedContent.Catalog.GetCommander(new CommanderDefId("vaelis"));

    [Fact]
    public void TheKitIsTheCommandersStarterDeckAndRelicInContentOrder()
    {
        var kit = new StarterKit(ShippedContent.Catalog);

        Assert.Equal(Commander.StartingKit.DeckCardIds, kit.CardIds(Commander).ToArray());
        Assert.Equal([Commander.StartingKit.RelicId], kit.RelicIds(Commander).ToArray());
    }

    [Fact]
    public void AStarterCardTheCatalogLacksIsNamedInTheError()
    {
        CardDefId missing = Commander.StartingKit.DeckCardIds[0];
        var kit = new StarterKit(new ModifiedCatalog(ShippedContent.Catalog, missing.Value));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => kit.CardIds(Commander));

        Assert.Equal($"Unknown card '{missing.Value}'.", error.Message);
    }

    [Fact]
    public void AStartingRelicTheCatalogLacksIsNamedInTheError()
    {
        var kit = new StarterKit(new ModifiedCatalog(ShippedContent.Catalog, Commander.StartingKit.RelicId.Value));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => kit.RelicIds(Commander));

        Assert.Equal($"Unknown relic '{Commander.StartingKit.RelicId.Value}'.", error.Message);
    }
}
