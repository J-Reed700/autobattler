using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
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
        Assert.Equal(definition.IsBoss, encounter.BossFight is not null);
    }

    [Fact]
    public void BossEncounterIsReportedAsABoss()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.BossEncounterId));

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.Null(Assert.IsType<BossFightSnapshot>(encounter.BossFight).AwakenedBy);
        Assert.Equal(EncounterTier.Boss, encounter.Tier);
    }

    [Fact]
    public void ABossFoughtInThePactsSectorIsReportedAwakened()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.BossEncounterId);
        BattleSession session = TestHelpers.CreateBattle(catalog, setup with { Encounter = setup.Encounter with { SectorModifier = BossPact.Sector.Modifier } });

        EncounterSnapshot encounter = session.GetSnapshot().Encounter;

        Assert.Equal(
            new BossPactTermsSnapshot(BossPact.Sector, AwakenedBossBounty.SalvageInPlaceOfRelic),
            Assert.IsType<BossFightSnapshot>(encounter.BossFight).AwakenedBy);
    }
}
