using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class BattleEncounterSnapshotTests
{
    [Theory]
    [InlineData("enc_01_skirmish")]
    [InlineData("enc_02_ambush")]
    public void SnapshotCarriesTheEncounterIdentityFromItsDefinition(string encounterId)
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        EncounterDefinition definition = catalog.GetEncounter(new EncounterDefId(encounterId));
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(definition.Id));

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.Equal(definition.Name, encounter.Name);
        Assert.Equal(definition.Tier, encounter.Tier);
        Assert.Equal(definition.IsBoss, encounter.IsBoss);
    }

    [Fact]
    public void BossEncounterIsReportedAsABoss()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.BossEncounterId));

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.True(encounter.IsBoss);
        Assert.Equal(EncounterTier.Boss, encounter.Tier);
    }
}
