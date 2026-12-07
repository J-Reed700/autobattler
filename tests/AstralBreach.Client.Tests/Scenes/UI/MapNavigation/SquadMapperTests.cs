using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class SquadMapperTests
{
    private readonly ActMapSamples _samples = new();

    private SquadPreview Squad(EncounterDefinition encounter, MapNodeType type = MapNodeType.Skirmish) =>
        SquadMapper.Map(Node(1, 0, type) with { EncounterId = encounter.Id }, _samples.Catalog);

    private bool HasBoss(EncounterDefinition encounter) =>
        encounter.Spawns.Any(spawn => _samples.Catalog.Units[spawn.UnitDefId].Profile.UnitClass == UnitClass.Boss);

    [Fact]
    public void ANodeWithoutAnEncounterFieldsNoSquad()
    {
        SquadPreview squad = SquadMapper.Map(Node(1, 0, MapNodeType.ForgeCamp), _samples.Catalog);

        Assert.Empty(squad.Units);
        Assert.Null(squad.BossUnitId);
        Assert.Null(squad.BossName);
    }

    [Fact]
    public void EachUnitIsListedOnceInTheOrderItFirstSpawns()
    {
        EncounterDefinition encounter = _samples.Catalog.Encounters.Values.First(candidate =>
            candidate.Spawns.Select(spawn => spawn.UnitDefId).Distinct().Count() < candidate.Spawns.Count);

        SquadPreview squad = Squad(encounter);

        Assert.Equal(encounter.Spawns.Select(spawn => spawn.UnitDefId).Distinct(), squad.Units);
    }

    [Fact]
    public void TheFirstUnitOfTheBossClassIsTheBoss()
    {
        EncounterDefinition encounter = _samples.Catalog.Encounters.Values.First(HasBoss);
        UnitDefId boss = encounter.Spawns.First(spawn => _samples.Catalog.Units[spawn.UnitDefId].Profile.UnitClass == UnitClass.Boss).UnitDefId;

        SquadPreview squad = Squad(encounter, MapNodeType.Boss);

        Assert.Equal(boss, squad.BossUnitId);
        Assert.Equal(boss, squad.FeaturedUnitId);
        Assert.Equal(_samples.Catalog.Units[boss].Name, squad.BossName);
    }

    [Fact]
    public void AnEliteEncounterFeaturesItsDoctrineBearer()
    {
        EncounterDefinition elite = _samples.Catalog.Encounters.Values.First(candidate =>
            candidate.Tier == EncounterTier.Elite && candidate.Spawns.Any(spawn => spawn.IsDoctrineBearer));
        UnitDefId bearer = elite.Spawns.First(spawn => spawn.IsDoctrineBearer).UnitDefId;

        SquadPreview squad = Squad(elite, MapNodeType.Elite);

        Assert.Null(squad.BossUnitId);
        Assert.Equal(bearer, squad.FeaturedUnitId);
    }

    [Fact]
    public void ASkirmishWithoutABossClassUnitHasNoBoss()
    {
        EncounterDefinition encounter = _samples.Catalog.Encounters.Values.First(candidate => !HasBoss(candidate));

        SquadPreview squad = Squad(encounter);

        Assert.Null(squad.BossUnitId);
        Assert.Null(squad.BossName);
    }

    [Fact]
    public void AnEncounterWithoutABossClassUnitNamesNoBossWhateverTheNodeType()
    {
        EncounterDefinition encounter = _samples.Catalog.Encounters.Values.First(candidate => !HasBoss(candidate));

        SquadPreview squad = Squad(encounter, MapNodeType.Boss);

        Assert.Null(squad.BossUnitId);
        Assert.Null(squad.BossName);
    }

    [Fact]
    public void AnEncounterTheCatalogLacksStopsTheMap()
    {
        MapNodeSnapshot node = Node(1, 0) with { EncounterId = new EncounterDefId("encounter_not_in_the_catalog") };

        Assert.Throws<KeyNotFoundException>(() => SquadMapper.Map(node, _samples.Catalog));
    }
}
