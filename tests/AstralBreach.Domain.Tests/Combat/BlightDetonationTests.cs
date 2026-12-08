using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.EnchantmentContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class BlightDetonationTests
{
    private readonly EnchantmentFixture _fixture = new();

    private static readonly HexCoord PrimaryHex = HexCoord.FromOffset(4, 2);

    [Fact]
    public void DetonateBlightOnATargetConsumesItsStacksAndDealsScaledFlux()
    {
        (BattleAggregate battle, CardInstance card, Unit primary, _, _) = ArmTargetDetonation();
        int primaryHpBefore = primary.CurrentHp; // 80

        PlayAndExpectSuccess(battle, card, PrimaryHex);

        // 5 stacks * Amount 6 = 30 Flux damage to primary.
        Assert.Equal(0, primary.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(primaryHpBefore - 30, primary.CurrentHp);
    }

    [Fact]
    public void DetonateBlightOnATargetSplashesHalfToAdjacentEnemiesOnly()
    {
        (BattleAggregate battle, CardInstance card, _, Unit adjacent, Unit distant) = ArmTargetDetonation();
        int adjacentHpBefore = adjacent.CurrentHp; // 160
        int distantHpBefore = distant.CurrentHp; // 160

        PlayAndExpectSuccess(battle, card, PrimaryHex);

        // Half (15) of the 30 splashed to adjacent.
        Assert.Equal(adjacentHpBefore - 15, adjacent.CurrentHp);
        Assert.Equal(distantHpBefore, distant.CurrentHp);
    }

    [Fact]
    public void DetonateBlightOnAllEnemiesDamagesAfflictedEnemiesAndHalvesStacks()
    {
        (BattleAggregate battle, CardInstance card, Unit enemyEven, Unit enemyOdd, _) = ArmPandemic();

        PlayAndExpectSuccess(battle, card, null);

        Assert.Equal(160 - 20, enemyEven.CurrentHp);
        Assert.Equal(2, enemyEven.Statuses.GetStacks(StatusType.Blight));

        Assert.Equal(160 - 25, enemyOdd.CurrentHp);
        Assert.Equal(2, enemyOdd.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void DetonateBlightOnAllEnemiesLeavesAnUnafflictedEnemyUntouched()
    {
        (BattleAggregate battle, CardInstance card, _, _, Unit enemyClean) = ArmPandemic();
        int cleanHpBefore = enemyClean.CurrentHp;

        PlayAndExpectSuccess(battle, card, null);

        Assert.Equal(cleanHpBefore, enemyClean.CurrentHp);
        Assert.Equal(0, enemyClean.Statuses.GetStacks(StatusType.Blight));
    }

    private static void PlayAndExpectSuccess(BattleAggregate battle, CardInstance card, HexCoord? target)
    {
        CardPlayOutcome outcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, card.Id, target);
        Assert.True(outcome.Succeeded);
    }

    private (BattleAggregate Battle, CardInstance Card, Unit Primary, Unit Adjacent, Unit Distant) ArmTargetDetonation()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_blight_target"),
            "Blight Target",
            [
                new EnemySpawnSpec(EnemyGruntDefId, 4, 2, StartingTier: PromotionTiers.Base), // Primary target
                new EnemySpawnSpec(EnemyTankDefId, 5, 2, StartingTier: PromotionTiers.Base),  // Adjacent to primary (distance 1)
                new EnemySpawnSpec(EnemyTankDefId, 6, 5, StartingTier: PromotionTiers.Base)   // Distant (distance > 1)
            ],
            BattlefieldLayout.Standard7x6);

        var detonateCardDef = new CardDefinition(
            new CardDefId("card_blight_burst"),
            "Necrotic Detonation",
            "Detonate Blight on target.",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyEnemy,
                OrderEffects: [TestSteps.DetonateTargetBlight(6, splashRadius: 1)]));

        var detonateCard = CardInstance.Unmodified(new CardInstanceId(1), detonateCardDef);
        BattleAggregate battle = _fixture.CreateBattle([detonateCard], encounter);
        battle.BeginCommandPhase();

        Unit primary = EnchantmentFixture.UnitAt(battle, 4, 2);
        battle.ApplyStatus(battle.PlayerCommanderId, primary.Id, StatusType.Blight, 5);
        return (battle, detonateCard, primary, EnchantmentFixture.UnitAt(battle, 5, 2), EnchantmentFixture.UnitAt(battle, 6, 5));
    }

    private (BattleAggregate Battle, CardInstance Card, Unit Even, Unit Odd, Unit Clean) ArmPandemic()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_blight_all"),
            "Blight All",
            [
                new EnemySpawnSpec(EnemyTankDefId, 4, 1, StartingTier: PromotionTiers.Base), // 4 stacks -> dmg 20, consume (4+1)/2 = 2 -> 2 left
                new EnemySpawnSpec(EnemyTankDefId, 5, 2, StartingTier: PromotionTiers.Base), // 5 stacks -> dmg 25, consume (5+1)/2 = 3 -> 2 left
                new EnemySpawnSpec(EnemyGruntDefId, 6, 4, StartingTier: PromotionTiers.Base) // 0 stacks -> untouched
            ],
            BattlefieldLayout.Standard7x6);

        var plagueCardDef = new CardDefinition(
            new CardDefId("card_pandemic_burst"),
            "Pandemic Rupture",
            "Detonate all blighted enemies.",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: [TestSteps.BurstAllEnemiesBlight(5)]));

        var plagueCard = CardInstance.Unmodified(new CardInstanceId(1), plagueCardDef);
        BattleAggregate battle = _fixture.CreateBattle([plagueCard], encounter);
        battle.BeginCommandPhase();

        Unit enemyEven = EnchantmentFixture.UnitAt(battle, 4, 1);
        Unit enemyOdd = EnchantmentFixture.UnitAt(battle, 5, 2);
        battle.ApplyStatus(battle.PlayerCommanderId, enemyEven.Id, StatusType.Blight, 4);
        battle.ApplyStatus(battle.PlayerCommanderId, enemyOdd.Id, StatusType.Blight, 5);
        return (battle, plagueCard, enemyEven, enemyOdd, EnchantmentFixture.UnitAt(battle, 6, 4));
    }
}
