using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>
/// A battle's snapshot names the enemy its encounter features, as the Domain picks it, and shows that enemy at the stage
/// the battle shows it, so the Client works out neither. Featuring raises only how far the enemy shows promoted, never
/// the rank it fights at.
/// </summary>
public sealed class FeaturedEnemySnapshotTests : IClassFixture<RealContentFixture>
{
    private readonly RealContentFixture _content;

    public FeaturedEnemySnapshotTests(RealContentFixture content) => _content = content;

    [Theory]
    [InlineData(0, SectorModifier.Overclocked)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth, SectorModifier.None)]
    public void ABossBattleShowsItsBossAtTheStageItsEncounterFeaturesItAt(int breachDepth, SectorModifier modifier)
    {
        EncounterDefinition encounter = FirstEncounter(static encounter => encounter.Tier == EncounterTier.Boss);
        BattleSnapshot snapshot = BattleIn(encounter, breachDepth, modifier);

        FeaturedEnemy featured = FeaturedAsTheDomainPicks(snapshot, encounter, breachDepth, modifier);
        UnitSnapshot boss = Assert.Single(snapshot.Battlefield.Units, unit => unit.Faction == Faction.Enemy && unit.Profile.DefId == featured.DefId);
        AssertShownAtTheFeaturedStage(featured, boss);
    }

    [Fact]
    public void AnApexEliteBattleShowsItsDoctrineBearerAtTheFeaturedStage()
    {
        EncounterDefinition encounter = FirstEncounter(static encounter =>
            encounter.Tier == EncounterTier.Elite
            && encounter.Spawns.Any(spawn =>
                spawn.IsDoctrineBearer
                && spawn.SpawnPulse == ReinforcementWaves.OpeningPulse
                && PromotionTiers.StageOf(spawn.StartingTier) != EncounterTierRules.FeaturedStage(EncounterTier.Elite, encounter.ActNumber, breachDepth: 0, SectorModifier.Overclocked)));
        BattleSnapshot snapshot = BattleIn(encounter, breachDepth: 0, SectorModifier.Overclocked);

        FeaturedEnemy featured = FeaturedAsTheDomainPicks(snapshot, encounter, breachDepth: 0, SectorModifier.Overclocked);
        UnitId bearerId = Assert.IsType<UnitId>(snapshot.Encounter.Doctrine?.BearerUnitId);
        UnitSnapshot bearer = Assert.Single(snapshot.Battlefield.Units, unit => unit.Id == bearerId);
        Assert.Equal(featured.DefId, bearer.Profile.DefId);
        AssertShownAtTheFeaturedStage(featured, bearer);
    }

    private FeaturedEnemy FeaturedAsTheDomainPicks(BattleSnapshot snapshot, EncounterDefinition encounter, int breachDepth, SectorModifier modifier)
    {
        FeaturedEnemy featured = Assert.IsType<FeaturedEnemy>(snapshot.Encounter.Featured);
        Assert.Equal(EncounterTierRules.FeaturedEnemyOf(encounter, _content.Catalog.Units, encounter.ActNumber, breachDepth, modifier), featured);
        Assert.NotEqual(PromotionStage.Base, featured.Stage);
        return featured;
    }

    private static void AssertShownAtTheFeaturedStage(FeaturedEnemy featured, UnitSnapshot unit)
    {
        Assert.Equal(featured.Stage, unit.Loadout.ShownPromotion);
        Assert.NotEqual(featured.Stage, PromotionTiers.StageOf(unit.Loadout.Tier));
    }

    private EncounterDefinition FirstEncounter(Func<EncounterDefinition, bool> matches) =>
        _content.Catalog.Encounters.Values
            .Where(matches)
            .OrderBy(static encounter => encounter.ActNumber)
            .ThenBy(static encounter => encounter.Id.Value, StringComparer.Ordinal)
            .First();

    private BattleSnapshot BattleIn(EncounterDefinition encounter, int breachDepth, SectorModifier modifier)
    {
        CommanderDefinition commander = _content.Catalog.Commanders.Values.OrderBy(static c => c.Id.Value, StringComparer.Ordinal).First();
        UnitDefinition commanderUnit = _content.Catalog.GetUnit(commander.UnitDefId);
        var config = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(encounter.Id, encounter.ActNumber, FloorIndex: 11, breachDepth, modifier),
            Commander: new BattleCommanderSetup(commander.UnitDefId, commanderUnit.BaseStats.MaxHp, commanderUnit.BaseStats.MaxHp, []),
            Deck: [.. commander.StartingKit.DeckCardIds.Select(static id => new BattleDeckCard(id, 0, PromotionTiers.Base, null, []))],
            RelicIds: [commander.StartingKit.RelicId],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: 77UL);
        return _content.BattleFactory.CreateBattle(config).GetSnapshot();
    }
}
