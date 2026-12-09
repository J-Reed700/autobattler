using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>Which enemy an encounter features, and how far promoted its art shows it.</summary>
public sealed class EncounterTierRulesTests
{
    private static readonly UnitDefId BossId = new("featured_boss");
    private static readonly UnitDefId ChampionId = new("featured_champion");
    private static readonly UnitDefId BearerId = new("featured_bearer");

    private static readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> Units = new Dictionary<UnitDefId, UnitDefinition>
    {
        [BossId] = new UnitDefinitionBuilder().Named(BossId, "Featured Boss").OfClass(UnitClass.Boss).Build(),
        [ChampionId] = new UnitDefinitionBuilder().Named(ChampionId, "Plain Champion").OfClass(UnitClass.Champion).Build(),
        [BearerId] = new UnitDefinitionBuilder().Named(BearerId, "Doctrine Bearer").OfClass(UnitClass.Champion).Build(),
    };

    [Theory]
    [InlineData(0, SectorModifier.None, PromotionStage.Base)]
    [InlineData(1, SectorModifier.None, PromotionStage.Base)]
    [InlineData(2, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(3, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(4, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(0, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(1, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(3, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(4, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(0, SectorModifier.IonStorm, PromotionStage.Base)]
    [InlineData(2, SectorModifier.FluxSurge, PromotionStage.Veteran)]
    [InlineData(4, SectorModifier.GravityWell, PromotionStage.Apex)]
    public void ABossShowsFurtherPromotedAtDeeperBreachesAndOneStageMoreInAnApexSector(int breachDepth, SectorModifier modifier, PromotionStage expected) =>
        Assert.Equal(expected, EncounterTierRules.FeaturedStage(EncounterTier.Boss, actNumber: 1, breachDepth, modifier));

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void ABossStageRefusesADepthNoRunIsPlayedAt(int depth) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.FeaturedStage(EncounterTier.Boss, actNumber: 1, depth, SectorModifier.None));

    [Fact]
    public void ABossStageRefusesAnUndefinedSectorModifier() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.FeaturedStage(EncounterTier.Boss, actNumber: 1, breachDepth: 0, (SectorModifier)999));

    [Theory]
    [InlineData(1, PromotionStage.Veteran)]
    [InlineData(2, PromotionStage.Veteran)]
    [InlineData(3, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.Apex)]
    [InlineData(5, PromotionStage.Apex)]
    public void AnEliteInAnApexSectorShowsItsDoctrineBearerPromotedByAct(int actNumber, PromotionStage expected) =>
        Assert.Equal(expected, EncounterTierRules.FeaturedStage(EncounterTier.Elite, actNumber, breachDepth: 0, SectorModifier.Overclocked));

    [Theory]
    [InlineData(SectorModifier.None)]
    [InlineData(SectorModifier.IonStorm)]
    [InlineData(SectorModifier.BountySignal)]
    public void AnEliteOutsideAnApexSectorShowsItsDoctrineBearerUnpromoted(SectorModifier modifier) =>
        Assert.Equal(PromotionStage.Base, EncounterTierRules.FeaturedStage(EncounterTier.Elite, actNumber: 5, breachDepth: 5, modifier));

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void AnApexEliteStageRefusesAnActOutsideTheRun(int actNumber) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.FeaturedStage(EncounterTier.Elite, actNumber, breachDepth: 0, SectorModifier.Overclocked));

    [Fact]
    public void ASkirmishFeaturesNoEnemyToStage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.FeaturedStage(EncounterTier.Skirmish, actNumber: 1, breachDepth: 0, SectorModifier.None));
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.FeaturedStage((EncounterTier)99, actNumber: 1, breachDepth: 0, SectorModifier.None));
    }

    [Theory]
    [InlineData(EncounterTier.Boss, UnitClass.Boss, false, true)]
    [InlineData(EncounterTier.Boss, UnitClass.Champion, true, false)]
    [InlineData(EncounterTier.Boss, UnitClass.Swarm, false, false)]
    [InlineData(EncounterTier.Elite, UnitClass.Champion, true, true)]
    [InlineData(EncounterTier.Elite, UnitClass.Boss, false, false)]
    [InlineData(EncounterTier.Elite, UnitClass.Champion, false, false)]
    [InlineData(EncounterTier.Skirmish, UnitClass.Champion, true, false)]
    [InlineData(EncounterTier.Skirmish, UnitClass.Boss, false, false)]
    public void ABossFightFeaturesItsBossAndAnEliteItsDoctrineBearer(EncounterTier tier, UnitClass unitClass, bool bearsDoctrine, bool featured) =>
        Assert.Equal(featured, EncounterTierRules.Features(tier, unitClass, bearsDoctrine));

    [Fact]
    public void FeaturesRefusesAnUndefinedTier() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.Features((EncounterTier)99, UnitClass.Boss, bearsDoctrine: false));

    [Fact]
    public void ABossFightFeaturesItsBossAtTheBossStageEvenWhenAnotherEnemyBearsTheDoctrine()
    {
        EncounterDefinition fight = Encounter(EncounterTier.Boss, Spawn(BearerId, bearsDoctrine: true), Spawn(ChampionId), Spawn(BossId));

        FeaturedEnemy? featured = EncounterTierRules.FeaturedEnemyOf(fight, Units, actNumber: 1, breachDepth: 4, SectorModifier.None);

        Assert.Equal(new FeaturedEnemy(BossId, PromotionStage.Apex), featured);
    }

    [Fact]
    public void AnEliteFightFeaturesItsDoctrineBearerAtTheEliteStage()
    {
        EncounterDefinition fight = Encounter(EncounterTier.Elite, Spawn(ChampionId), Spawn(BearerId, bearsDoctrine: true));

        FeaturedEnemy? featured = EncounterTierRules.FeaturedEnemyOf(fight, Units, actNumber: 3, breachDepth: 0, SectorModifier.Overclocked);

        Assert.Equal(new FeaturedEnemy(BearerId, PromotionStage.Apex), featured);
    }

    [Fact]
    public void AnEliteWithoutADoctrineBearerAndASkirmishFeatureNoEnemy()
    {
        Assert.Null(EncounterTierRules.FeaturedEnemyOf(Encounter(EncounterTier.Elite, Spawn(ChampionId), Spawn(BossId)), Units, 1, 0, SectorModifier.None));
        Assert.Null(EncounterTierRules.FeaturedEnemyOf(Encounter(EncounterTier.Skirmish, Spawn(BearerId, bearsDoctrine: true)), Units, 1, 0, SectorModifier.None));
    }

    [Fact]
    public void FeaturingRefusesASpawnWhoseUnitIsUnknown()
    {
        EncounterDefinition fight = Encounter(EncounterTier.Boss, Spawn(new UnitDefId("unknown_unit")));

        Assert.Throws<KeyNotFoundException>(() => EncounterTierRules.FeaturedEnemyOf(fight, Units, actNumber: 1, breachDepth: 0, SectorModifier.None));
    }

    private static EnemySpawnSpec Spawn(UnitDefId unit, bool bearsDoctrine = false) => new(unit, 5, 2, IsDoctrineBearer: bearsDoctrine, StartingTier: PromotionTiers.Base);

    private static EncounterDefinition Encounter(EncounterTier tier, params EnemySpawnSpec[] spawns) =>
        new(new EncounterDefId("enc_featured"), "Featured", spawns, BattlefieldLayout.Standard7x6, tier);
}
