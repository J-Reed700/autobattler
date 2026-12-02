using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Scenarios;

/// <summary>The scenarios name content by id, so a renamed or removed id must stop the run and say which one.</summary>
public sealed class ScenarioLookupTests
{
    private static readonly IContentCatalog Catalog = ShippedCatalog.Instance;

    [Fact]
    public void TheRosterResolvesAgainstTheShippedContentInReportOrder()
    {
        CommanderRoster roster = CommanderRoster.Resolve(Catalog);

        Assert.Equal(
            ["vaelis", "kaelen", "vexia", "solarius", "selene", "varek"],
            roster.Commanders.Select(c => c.Id.Value));
    }

    [Fact]
    public void ANeutralCardIsPlayedByEveryCommanderAndAuditedWithVaelis()
    {
        CommanderRoster roster = CommanderRoster.Resolve(Catalog);

        Assert.Equal(6, roster.ForCardFaction("Neutral").Length);
        Assert.Equal("vaelis", roster.AuditCommanderFor(FactionTags.Neutral).Id.Value);
    }

    [Fact]
    public void AFactionCardBelongsToTheCommanderOfThatFaction()
    {
        CommanderRoster roster = CommanderRoster.Resolve(Catalog);
        CommanderDefinition kaelen = roster.Commanders.Single(c => c.Id.Value == "kaelen");

        Assert.Equal(["kaelen"], roster.ForCardFaction(kaelen.FactionTag).Select(c => c.Id.Value));
        Assert.Equal("kaelen", roster.AuditCommanderFor(kaelen.FactionTag.ToUpperInvariant()).Id.Value);
    }

    [Fact]
    public void AFactionNoCommanderFightsForIsRejected()
    {
        CommanderRoster roster = CommanderRoster.Resolve(Catalog);

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => roster.ForCardFaction("no_such_faction"));

        Assert.Contains("no_such_faction", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ARosterCommanderTheCatalogLacksIsNamedInTheError()
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(
            () => CommanderRoster.Resolve(new CatalogWithout(Catalog, "selene")));

        Assert.Equal("Unknown commander 'selene'.", error.Message);
    }

    [Fact]
    public void TheGauntletResolvesSixEncountersInFightOrder()
    {
        var gauntlet = GauntletEncounters.Resolve(Catalog);

        Assert.Equal(
            ["enc_01_skirmish", "enc_elite_iron_phalanx", "enc_03_obsidian_warden", "enc_act2_slag_foundry", "enc_act2_elite_crucible_guard", "enc_act2_boss_forge_colossus"],
            gauntlet.Select(e => e.Id.Value));
    }

    [Fact]
    public void AGauntletEncounterTheCatalogLacksIsNamedInTheError()
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(
            () => GauntletEncounters.Resolve(new CatalogWithout(Catalog, "enc_act2_slag_foundry")));

        Assert.Equal("Unknown encounter 'enc_act2_slag_foundry'.", error.Message);
    }

    [Fact]
    public void TheProgressionScenarioGivesEveryRosterCommanderItsAdditions()
    {
        foreach (CommanderDefinition commander in CommanderRoster.Resolve(Catalog).Commanders)
        {
            Assert.Equal(2, ProgressionScenario.AdditionsFor(commander.Id).Act2Cards.Length);
        }
    }

    [Theory]
    [InlineData("astral_reactor", "relic")]
    [InlineData("astral_crown", "relic")]
    [InlineData("blood_furnace", "relic")]
    [InlineData("item_aegis_core", "item")]
    [InlineData("item_flux_amplifier", "item")]
    [InlineData("card_bone_tide", "card")]
    public void AScenarioIdTheCatalogLacksIsNamedInTheError(string id, string kind)
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(
            () => ProgressionScenario.Resolve(new CatalogWithout(Catalog, id)));

        Assert.Equal($"Unknown {kind} '{id}'.", error.Message);
    }

    [Fact]
    public void TwoRosterCommandersFightingForOneFactionAreRejectedByName()
    {
        CommanderDefinition vaelis = Catalog.GetCommander(new CommanderDefId("vaelis"));
        CommanderDefinition kaelen = Catalog.GetCommander(new CommanderDefId("kaelen"));
        CommanderDefinition kaelenInVaelisFaction = kaelen with { FactionTag = vaelis.FactionTag.ToUpperInvariant() };
        var catalog = new CatalogWithout(Catalog, [], [kaelenInVaelisFaction]);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => CommanderRoster.Resolve(catalog));

        Assert.Contains("'vaelis'", error.Message, StringComparison.Ordinal);
        Assert.Contains("'kaelen'", error.Message, StringComparison.Ordinal);
        Assert.Contains(vaelis.FactionTag, error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ACommanderWithoutAdditionsIsRejected()
    {
        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => ProgressionScenario.AdditionsFor(new CommanderDefId("stranger")));

        Assert.Contains("stranger", error.Message, StringComparison.Ordinal);
    }
}
