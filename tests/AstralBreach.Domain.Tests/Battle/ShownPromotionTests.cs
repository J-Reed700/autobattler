using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// How far promoted a unit shows: the enemy an encounter features shows at least the stage the encounter features it at,
/// every other unit shows its own stage, and every unit fights at its own stage.
/// </summary>
public sealed class ShownPromotionTests
{
    private const int ActNumber = 1;
    private static readonly UnitDefId BossId = new("unit_net_boss");
    private static readonly UnitDefId EscortId = new("unit_net_escort");
    private static readonly UnitDefId BearerId = new("unit_net_bearer");
    private static readonly AugmentDefId UnlockId = new("aug_net_unlock");
    private static readonly DoctrineDefinition Doctrine = new(new DoctrineDefId("doctrine_net"), "Net Doctrine", string.Empty, []);

    [Theory]
    [InlineData(0, SectorModifier.Overclocked)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth, SectorModifier.None)]
    public void ABossFightShowsItsBossAtTheFeaturedStageButFightsItAtItsOwn(int breachDepth, SectorModifier modifier)
    {
        BattleAggregate battle = BossFight(breachDepth, modifier);
        Unit boss = Enemy(battle, BossId);
        PromotionStage featured = EncounterTierRules.FeaturedStage(EncounterTier.Boss, ActNumber, breachDepth, modifier);
        Assert.NotEqual(boss.Stage, featured);

        Assert.Equal(featured, battle.ShownPromotion(boss));
        Assert.Equal(PromotionStage.Base, boss.Stage);
    }

    [Fact]
    public void AnEscortInABossFightShowsItsOwnStage()
    {
        BattleAggregate battle = BossFight(BreachDepthModifiers.MaxBreachDepth, SectorModifier.Overclocked);
        Unit escort = Enemy(battle, EscortId);

        Assert.Equal(escort.Stage, battle.ShownPromotion(escort));
    }

    [Fact]
    public void AFeaturedEnemyPromotedPastItsFeaturedStageShowsItsOwnStage()
    {
        BattleAggregate battle = BossFight(breachDepth: 0, SectorModifier.None);
        Unit boss = Enemy(battle, BossId);
        PromotionStage featured = EncounterTierRules.FeaturedStage(EncounterTier.Boss, ActNumber, breachDepth: 0, SectorModifier.None);

        Assert.True(battle.TryPromoteUnit(boss.Id));

        Assert.NotEqual(featured, boss.Stage);
        Assert.Equal(boss.Stage, battle.ShownPromotion(boss));
    }

    [Fact]
    public void AnEliteInAnApexSectorShowsOnlyItsDoctrineBearerPromoted()
    {
        BattleAggregate battle = new BattleBuilder()
            .InEncounter(EncounterTier.Elite)
            .AtSector(ActNumber, floorIndex: 0, breachDepth: 0, SectorModifier.Overclocked)
            .WithUnit(new UnitDefinitionBuilder().Named(EscortId, "Net Escort").Build())
            .WithUnit(new UnitDefinitionBuilder().Named(BearerId, "Net Bearer").Build())
            .WithSpawns(new EnemySpawnSpec(EscortId, 6, 0, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BearerId, 6, 2, IsDoctrineBearer: true, StartingTier: PromotionTiers.Base))
            .WithDoctrine(Doctrine)
            .Build();
        (Unit escort, Unit bearer) = (Enemy(battle, EscortId), Enemy(battle, BearerId));
        PromotionStage featured = EncounterTierRules.FeaturedStage(EncounterTier.Elite, ActNumber, breachDepth: 0, SectorModifier.Overclocked);
        Assert.NotEqual(bearer.Stage, featured);

        Assert.Equal(featured, battle.ShownPromotion(bearer));
        Assert.Equal(escort.Stage, battle.ShownPromotion(escort));
        Assert.Equal(PromotionStage.Base, bearer.Stage);
    }

    [Fact]
    public void ThePlayersCommanderShowsItsOwnStage()
    {
        BattleAggregate battle = BossFight(BreachDepthModifiers.MaxBreachDepth, SectorModifier.Overclocked);

        Assert.Equal(battle.PlayerCommander.Stage, battle.ShownPromotion(battle.PlayerCommander));
    }

    /// <summary>
    /// A boss, which can be promoted, on (6,0) with an escort on (6,2), fought in Act 1 at <paramref name="breachDepth"/>
    /// under <paramref name="modifier"/>.
    /// </summary>
    private static BattleAggregate BossFight(int breachDepth, SectorModifier modifier) =>
        new BattleBuilder()
            .InEncounter(EncounterTier.Boss)
            .AtSector(ActNumber, floorIndex: 0, breachDepth, modifier)
            .WithUnit(new UnitDefinitionBuilder().Named(BossId, "Net Boss").OfClass(UnitClass.Boss).UnlockingAtTier2(UnlockId).Build())
            .WithAugment(UnlockId, new TriggerDefinition(UnlockId, "Net Unlock", string.Empty, null, new TriggerAttachment()))
            .WithUnit(new UnitDefinitionBuilder().Named(EscortId, "Net Escort").Build())
            .WithSpawns(new EnemySpawnSpec(BossId, 6, 0, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(EscortId, 6, 2, StartingTier: PromotionTiers.Base))
            .Build();

    private static Unit Enemy(BattleAggregate battle, UnitDefId id) =>
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), unit => unit.Definition.Id == id);
}
