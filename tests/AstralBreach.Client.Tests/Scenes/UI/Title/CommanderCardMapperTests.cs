using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class CommanderCardMapperTests
{
    private readonly JsonContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void TheRosterHasACardForEachCommanderInTheirSetOrder()
    {
        IReadOnlyList<CommanderCardModel> roster = CommanderCardMapper.Roster(_catalog, Records());

        Assert.Equal(
            ["vaelis", "kaelen", "vexia", "solarius", "selene", "varek"],
            roster.Select(card => card.Id.Value));
    }

    [Fact]
    public void ACardShowsWhoTheCommanderIsTheirHullTheirDeckAndTheirRelic()
    {
        CommanderCardModel card = Card("vaelis", Records());

        Assert.Equal(
            new CommanderIdentityModel(
                new UnitDefId("commander_vaelis"),
                "V",
                "aegis",
                "Vaelis, The Aegis-Conduit",
                "Hardlight Bastion & Orbital Mechs"),
            card.Identity);
        Assert.Equal(new CommanderStatsModel("88 HP  ·  12 CARDS", null), card.Stats);
        Assert.Equal(_catalog.Commanders[new CommanderDefId("vaelis")].Description, card.Description);
        Assert.Equal(
            new CommanderRelicModel(
                "Vanguard Core",
                "At the start of each Clash Pulse, grant Shield equal to 40% of your Commander's Flux to allied units within radius 2 of your Commander."),
            card.Relic);
    }

    [Fact]
    public void ACardNamesTheDeepestDepthItsCommanderCleared()
    {
        RunRecordsSnapshot records = Records(new Dictionary<CommanderDefId, int> { [new CommanderDefId("kaelen")] = 3 });

        Assert.Equal(new CommanderStatsModel("82 HP  ·  12 CARDS", "  ·  CLEARED D3"), Card("kaelen", records).Stats);
        Assert.Null(Card("vaelis", records).Stats.Cleared);
    }

    [Fact]
    public void ACommanderWhoseUnitTheCatalogLacksShowsTheStandardHull()
    {
        CommanderCardModel card = CommanderCardMapper.Card(Stranger("no_such_unit", "vanguard_core"), _catalog, Records());

        Assert.Equal("75 HP  ·  0 CARDS", card.Stats.Base);
    }

    [Fact]
    public void ACommanderWhoseRelicTheCatalogLacksShowsTheRelicsIdAlone()
    {
        CommanderCardModel card = CommanderCardMapper.Card(Stranger("commander_vaelis", "no_such_relic"), _catalog, Records());

        Assert.Equal(new CommanderRelicModel("no_such_relic", string.Empty), card.Relic);
    }

    [Fact]
    public void TheSelectButtonSaysWhetherTheCommanderIsPicked()
    {
        Assert.Equal("SELECTED", CommanderCardMapper.SelectText(selected: true));
        Assert.Equal("SELECT COMMANDER", CommanderCardMapper.SelectText(selected: false));
    }

    private CommanderCardModel Card(string commander, RunRecordsSnapshot records) =>
        CommanderCardMapper.Card(_catalog.Commanders[new CommanderDefId(commander)], _catalog, records);

    private static RunRecordsSnapshot Records(IReadOnlyDictionary<CommanderDefId, int>? cleared = null) =>
        new(0, 0, null, cleared ?? new Dictionary<CommanderDefId, int>());

    // A commander the catalog doesn't know, on the unit and with the starting relic given.
    private static CommanderDefinition Stranger(string unit, string relic) => new(
        new CommanderDefId("stranger"),
        new UnitDefId(unit),
        "Stranger",
        "Envoy of Nowhere",
        "void",
        "Not in the catalog.",
        new StartingKit(new RelicDefId(relic), []));
}
