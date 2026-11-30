using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Progression;

public sealed class StarterKitTests
{
    private static readonly CommanderDefinition Commander = ShippedCatalog.Instance.GetCommander(new CommanderDefId("vaelis"));

    [Fact]
    public void TheKitIsTheCommandersStarterDeckAndRelicInContentOrder()
    {
        var kit = new StarterKit(ShippedCatalog.Instance);

        Assert.Equal(Commander.StarterDeckCardIds, kit.CardIds(Commander).ToArray());
        Assert.Equal([Commander.StartingRelicId], kit.RelicIds(Commander).ToArray());
    }

    [Fact]
    public void AStarterCardTheCatalogLacksIsNamedInTheError()
    {
        CardDefId missing = Commander.StarterDeckCardIds[0];
        var kit = new StarterKit(new CatalogWithout(ShippedCatalog.Instance, missing.Value));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => kit.CardIds(Commander));

        Assert.Equal($"Unknown card '{missing.Value}'.", error.Message);
    }

    [Fact]
    public void AStartingRelicTheCatalogLacksIsNamedInTheError()
    {
        var kit = new StarterKit(new CatalogWithout(ShippedCatalog.Instance, Commander.StartingRelicId.Value));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => kit.RelicIds(Commander));

        Assert.Equal($"Unknown relic '{Commander.StartingRelicId.Value}'.", error.Message);
    }
}
