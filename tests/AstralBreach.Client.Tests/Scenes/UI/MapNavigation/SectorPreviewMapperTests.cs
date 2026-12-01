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

    private static MapNodeSnapshot Fighting(EncounterDefinition encounter, SectorThreatSnapshot? threat = null) =>
        Node(1, 0) with
        {
            EncounterId = encounter.Id,
            Threat = threat ?? new SectorThreatSnapshot(SectorModifier.None, 1.0, 1.0)
        };

    private EncounterDefinition Encounter(Func<EncounterDefinition, bool> where) => _samples.Catalog.Encounters.Values.First(where);

    [Fact]
    public void ABattleIsNamedByItsEncounterWithItsWavesAndHostiles()
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Max(spawn => spawn.SpawnPulse) >= 2);
        int waves = encounter.Spawns.Max(spawn => spawn.SpawnPulse);

        SectorPreview preview = Preview(Fighting(encounter));

        Assert.Equal($"{encounter.Name} • {waves} Waves", preview.Headline);
        Assert.Equal($"{encounter.Spawns.Count} Hostiles • Threat +0% HP / +0% ATK.", preview.Detail);
    }

    [Fact]
    public void ALoneWaveAndALoneHostileAreSingular()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("lone_hostile"), "Lone Drone", IsBossEncounter: false, [new EnemySpawnSpec(new UnitDefId("drone"), 0, 0)]);

        SectorPreview preview = SectorPreviewMapper.Battle(new SectorThreatSnapshot(SectorModifier.None, 1.0, 1.0), encounter);

        Assert.Equal("Lone Drone • 1 Wave", preview.Headline);
        Assert.Equal("1 Hostile • Threat +0% HP / +0% ATK.", preview.Detail);
    }

    [Fact]
    public void AnEncounterWithoutEnemiesHasNoWaveTag()
    {
        var encounter = new EncounterDefinition(new EncounterDefId("empty"), "Empty Sector", IsBossEncounter: false, []);

        SectorPreview preview = SectorPreviewMapper.Battle(new SectorThreatSnapshot(SectorModifier.None, 1.0, 1.0), encounter);

        Assert.Equal("Empty Sector", preview.Headline);
        Assert.StartsWith("0 Hostiles • ", preview.Detail);
    }

    [Theory]
    [InlineData(1.25, 0.9, "Threat +25% HP / -10% ATK.")]
    [InlineData(0.8, 1.2, "Threat -20% HP / +20% ATK.")]
    [InlineData(1.0, 1.0, "Threat +0% HP / +0% ATK.")]
    [InlineData(1.004, 0.996, "Threat +0% HP / +0% ATK.")]
    public void TheThreatIsTheSectorsScalingOfTheEnemiesAsSignedPercentages(double hp, double attack, string expected)
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Count > 1);

        SectorPreview preview = Preview(Fighting(encounter, new SectorThreatSnapshot(SectorModifier.None, hp, attack)));

        Assert.EndsWith(expected, preview.Detail);
    }

    [Fact]
    public void ASectorModifierAddsItsRuleAndRewardToTheThreat()
    {
        EncounterDefinition encounter = Encounter(candidate => candidate.Spawns.Count > 1);
        SectorModifierInfo info = SectorModifierInfo.For(SectorModifier.IonStorm);

        SectorPreview preview = Preview(Fighting(encounter, new SectorThreatSnapshot(SectorModifier.IonStorm, 1.0, 1.0)));

        Assert.EndsWith($"Threat +0% HP / +0% ATK — {info.Title}: {info.CombatRule} Reward: {info.RewardBonus}", preview.Detail);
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
    [InlineData(MapNodeType.Skirmish, "Hostile Skirmish Sector")]
    [InlineData(MapNodeType.Elite, "Elite Sector Engagement")]
    [InlineData(MapNodeType.Boss, "Sanctum Breach Boss")]
    public void ABattleWithoutAnEncounterIsNamedByItsType(MapNodeType type, string headline)
    {
        SectorPreview preview = Preview(Node(1, 0, type) with { Threat = new SectorThreatSnapshot(SectorModifier.None, 1.5, 1.0) });

        Assert.Equal(headline, preview.Headline);
        Assert.Equal("Threat +50% HP / +0% ATK.", preview.Detail);
    }

    [Theory]
    [InlineData(MapNodeType.VoidMarket, "Void Market Outpost", "Spend Salvage on Cards, Relics, or Card Purging.")]
    [InlineData(MapNodeType.AnomalyShrine, "Astral Anomaly Shrine", "Uncover a random Astral Anomaly with high-risk rewards.")]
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
            new SectorPreview("Astral Forge Camp", ForgeCampText.MapPreview(run.Commander.ForgeRest, run.Inventory.Deck)),
            Preview(Node(1, 0, MapNodeType.ForgeCamp)));
        Assert.Equal("Reliquary Vault", Preview(Node(1, 0, MapNodeType.TreasureVault)).Headline);
        Assert.Contains(SalvageCacheText.MapPreviewName(run.Inventory.Deck), Preview(Node(1, 0, MapNodeType.TreasureVault)).Detail);
    }

    [Fact]
    public void ANodeOfNoKnownTypeIsAnUnknownSignal()
    {
        Assert.Equal(new SectorPreview("Unknown Sector Signal", "Uncharted astral signature."), Preview(Node(1, 0, (MapNodeType)99)));
    }
}
