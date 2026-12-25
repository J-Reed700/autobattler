using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class SectorPreviewMapperTests
{
    private readonly ActMapSamples _samples = new();

    private SectorPreview Preview(MapNodeSnapshot node) => SectorPreviewMapper.Map(node, _samples.Source);

    private static SectorThreatSnapshot Threat(
        SectorModifier modifier = SectorModifier.None,
        int hpBonusPercent = 0,
        int atkBonusPercent = 0,
        int waves = 1) =>
        new(SectorModifierRules.For(modifier), new EnemyScalingSnapshot(hpBonusPercent, atkBonusPercent), waves, Featured: null);

    private static MapNodeSnapshot Fighting(EncounterDefinition encounter, SectorThreatSnapshot? threat = null) =>
        Node(1, 0) with
        {
            EncounterId = encounter.Id,
            Threat = threat ?? Threat()
        };

    private EncounterDefinition Encounter(Func<EncounterDefinition, bool> where) => _samples.Catalog.Encounters.Values.First(where);

    [Fact]
    public void ABattleIsNamedByItsEncounterWithTheWavesTheSnapshotCountsAndItsHostiles()
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Count > 1);

        SectorPreview preview = Preview(Fighting(encounter, Threat(waves: 3)));

        Assert.Equal($"{encounter.Name} • 3 Waves", preview.Headline);
        Assert.Equal($"{encounter.Spawns.Count} Hostiles • Danger +0% HP / +0% ATK.", preview.Detail);
    }

    [Fact]
    public void AnEncountersWavesAreNotCountedFromItsSpawnsAgain()
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Max(spawn => spawn.SpawnPulse) >= 3);

        SectorPreview hastened = Preview(Fighting(encounter, Threat(waves: 2)));

        Assert.EndsWith(" • 2 Waves", hastened.Headline);
    }

    [Fact]
    public void ALoneWaveAndALoneHostileAreSingular()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("lone_hostile"), "Lone Drone", [new EnemySpawnSpec(new UnitDefId("drone"), 0, 0, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6);

        SectorPreview preview = SectorPreviewMapper.Battle(Threat(), encounter);

        Assert.Equal("Lone Drone • 1 Wave", preview.Headline);
        Assert.Equal("1 Hostile • Danger +0% HP / +0% ATK.", preview.Detail);
    }

    [Fact]
    public void AnEncounterTheCatalogLacksStopsTheMap()
    {
        MapNodeSnapshot node = Node(1, 0) with { EncounterId = new EncounterDefId("encounter_not_in_the_catalog") };

        Assert.Throws<KeyNotFoundException>(() => Preview(node));
    }

    [Fact]
    public void AnAnomalyTheCatalogLacksStopsTheMap()
    {
        MapNodeSnapshot node = Node(1, 0, MapNodeType.AnomalyShrine) with { EventId = new AnomalyEventDefId("anomaly_not_in_the_catalog") };

        Assert.Throws<KeyNotFoundException>(() => Preview(node));
    }

    [Theory]
    [InlineData(25, -10, "Danger +25% HP / -10% ATK.")]
    [InlineData(-20, 20, "Danger -20% HP / +20% ATK.")]
    [InlineData(0, 0, "Danger +0% HP / +0% ATK.")]
    public void TheDangerIsTheSectorsScalingOfTheEnemiesAsSignedPercentages(int hpBonusPercent, int atkBonusPercent, string expected)
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Count > 1);

        SectorPreview preview = Preview(Fighting(encounter, Threat(hpBonusPercent: hpBonusPercent, atkBonusPercent: atkBonusPercent)));

        Assert.EndsWith(expected, preview.Detail);
    }

    [Fact]
    public void ASectorModifierAddsItsRuleAndRewardToTheDanger()
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Count > 1);
        SectorModifierInfo info = SectorModifierInfo.For(SectorModifierRules.For(SectorModifier.IonStorm));

        SectorPreview preview = Preview(Fighting(encounter, Threat(SectorModifier.IonStorm)));

        Assert.EndsWith($"Danger +0% HP / +0% ATK — {info.Title}: {info.CombatRule} Reward: {info.RewardBonus}", preview.Detail);
    }

    [Fact]
    public void AnAwakenedBossPreviewsWhatItsBountyPays()
    {
        ActMapSnapshot map = _samples.Run.Map with { BossPact = ActMapSamples.PactStruck };
        MapNodeSnapshot boss = map.GetNode(map.BossNodeId) with { Threat = Threat(TestPact.Terms.Sector.Modifier) };
        SectorModifierInfo info = SectorModifierInfo.For(TestPact.Terms.Sector);

        SectorPreview preview = SectorPreviewMapper.Map(boss, new ActMapSource(_samples.On(map), _samples.Catalog));

        Assert.EndsWith($"— {info.Title}: {info.CombatRule} Reward: {BossAwakeningText.AwakenedReward(TestPact.Terms)}", preview.Detail);
    }

    [Fact]
    public void AnApexEliteBesideAnAwakenedBossPreviewsItsOwnSectorsReward()
    {
        ActMapSnapshot map = _samples.Run.Map with { BossPact = ActMapSamples.PactStruck };
        EncounterDefinition elite = Encounter(static candidate => candidate.Tier == EncounterTier.Elite);
        MapNodeSnapshot apex = Fighting(elite, Threat(TestPact.Terms.Sector.Modifier));
        Assert.NotEqual(map.BossNodeId, apex.Id);
        SectorModifierInfo info = SectorModifierInfo.For(TestPact.Terms.Sector);

        SectorPreview preview = SectorPreviewMapper.Map(apex, new ActMapSource(_samples.On(map), _samples.Catalog));

        Assert.EndsWith($"— {info.Title}: {info.CombatRule} Reward: {info.RewardBonus}", preview.Detail);
    }

    [Fact]
    public void AnAnomalyShrineIsNamedByItsEvent()
    {
        AnomalyEventDefinition anomaly = _samples.Catalog.AnomalyEvents.Values.First(candidate => !string.IsNullOrWhiteSpace(candidate.Description));
        MapNodeSnapshot shrine = Node(1, 0, MapNodeType.AnomalyShrine) with { EventId = anomaly.Id };

        SectorPreview preview = Preview(shrine);

        Assert.Equal(anomaly.Title, preview.Headline);
        Assert.Equal(anomaly.Description, preview.Detail);
    }

    [Theory]
    [InlineData(MapNodeType.Skirmish)]
    [InlineData(MapNodeType.Elite)]
    [InlineData(MapNodeType.Boss)]
    public void ABattleWithoutAnEncounterIsBrokenContent(MapNodeType type)
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Preview(Node(1, 0, type) with { EncounterId = null }));

        Assert.Contains($"{type} node 1", ex.Message);
    }

    [Fact]
    public void AnAnomalyShrineWithoutAnEventIsBrokenContent()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Preview(Node(1, 0, MapNodeType.AnomalyShrine)));

        Assert.Contains("AnomalyShrine node 1", ex.Message);
    }

    [Theory]
    [InlineData(MapNodeType.VoidMarket, "Void Market Outpost", "Spend Salvage on Cards, Relics, or Card Purging.")]
    [InlineData(MapNodeType.ArmoryRelay, "Armory Relay Outpost", "Tactical Logistics — Draft 1 of 2 Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card from your Deck.")]
    public void ARoomIsDescribedByWhatItOffers(MapNodeType type, string headline, string detail)
    {
        SectorPreview preview = Preview(Node(1, 0, type));

        Assert.Equal(headline, preview.Headline);
        Assert.Equal(detail, preview.Detail);
    }

    [Fact]
    public void AForgeCampPreviewsWhatItRestsAndAVaultItsCache()
    {
        RunSnapshot run = _samples.Run;

        Assert.Equal(
            new SectorPreview("Astral Foundry", ForgeCampText.MapPreview(run.Commander.ForgeRest, run.Inventory.Deck)),
            Preview(Node(1, 0, MapNodeType.ForgeCamp)));
        Assert.Equal("Reliquary Vault", Preview(Node(1, 0, MapNodeType.TreasureVault)).Headline);
        Assert.Contains(SalvageCacheText.MapPreviewName(run.Inventory.Deck), Preview(Node(1, 0, MapNodeType.TreasureVault)).Detail);
    }

    [Fact]
    public void ANodeOfNoKnownTypeIsBrokenContent()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Preview(Node(1, 0, (MapNodeType)99)));
    }
}
