using AstralBreach.Application.Ports;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class CommanderRosterTests
{
    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void TheCommandersComeInTheirSetOrder()
    {
        Assert.Equal(
            ["vaelis", "kaelen", "vexia", "solarius", "selene", "varek"],
            CommanderRoster.Order(_catalog).Select(commander => commander.Id.Value));
    }

    [Fact]
    public void ASelectionTheCatalogHasIsKept()
    {
        Assert.Equal(new CommanderDefId("varek"), CommanderRoster.KeptSelection(new CommanderDefId("varek"), _catalog));
    }

    [Fact]
    public void ASelectionTheCatalogLacksFallsBackToTheFirstCommander()
    {
        Assert.Equal(new CommanderDefId("vaelis"), CommanderRoster.KeptSelection(new CommanderDefId("nobody"), _catalog));
    }

    [Fact]
    public void NoSelectionYetStartsOnTheFirstCommander()
    {
        Assert.Equal(new CommanderDefId("vaelis"), CommanderRoster.KeptSelection(null, _catalog));
    }
}
