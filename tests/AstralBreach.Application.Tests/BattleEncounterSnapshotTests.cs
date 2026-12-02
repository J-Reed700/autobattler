using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class BattleEncounterSnapshotTests
{
    [Theory]
    [InlineData("enc_01_skirmish")]
    [InlineData("enc_02_ambush")]
    public void SnapshotCarriesTheEncounterIdentityFromItsDefinition(string encounterId)
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        EncounterDefinition definition = catalog.GetEncounter(new EncounterDefId(encounterId));
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(definition.Id));

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.Equal(definition.Name, encounter.Name);
        Assert.Equal(definition.Tier, encounter.Tier);
        Assert.Equal(definition.IsBossEncounter, encounter.IsBossEncounter);
    }

    [Fact]
    public void BossEncounterIsReportedAsABoss()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.BossEncounterId));

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.True(encounter.IsBossEncounter);
        Assert.Equal(EncounterTier.Boss, encounter.Tier);
    }
}
