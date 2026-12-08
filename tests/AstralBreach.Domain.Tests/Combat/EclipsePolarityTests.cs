using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EclipsePolarityTests
{
    private static readonly HexCoord StrikeHex = HexCoord.FromOffset(6, 3);

    private readonly ExpansionFixture _fixture = new();

    [Fact]
    public void EclipsePolarityStartsSolarOnPulse1AndAutoFlipsToUmbralOnPulse2()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);

        Assert.Equal(BattlePolarity.Solar, battle.Polarity);

        // Pulse 1 remains Solar and does not emit a polarity shift.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(1, battle.PulseNumber);
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.DoesNotContain(_fixture.Events.Events, e => e is PolarityShiftedEvent);

        // Pulse 2 auto-flips to Umbral and emits PolarityShiftedEvent.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(2, battle.PulseNumber);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        PolarityShiftedEvent shifted = Assert.Single(_fixture.Events.Events.OfType<PolarityShiftedEvent>());
        Assert.Equal(BattlePolarity.Umbral, shifted.NewPolarity);
    }

    [Fact]
    public void ShiftPolarityFlipsImmediatelyAndGrantsConduit()
    {
        var shiftCardDef = new CardDefinition(
            new CardDefId("card_test_phase_shift"),
            "Phase Shift",
            "Shift Polarity and gain 3 Conduit.",
            FactionTags.Neutral,
            new CardCost(Energy: 0),
            new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: [new ShiftPolarityStep(3)]));

        var shift1 = CardInstance.Unmodified(new CardInstanceId(1), shiftCardDef);
        var shift2 = CardInstance.Unmodified(new CardInstanceId(2), shiftCardDef);

        BattleAggregate battle = _fixture.CreateBattle([shift1, shift2]);
        battle.BeginCommandPhase();

        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.Equal(0, battle.Conduit);

        var cardPlay = new CardPlayService(new EffectExecutor());

        Assert.True(cardPlay.PlayCard(battle, shift1.Id, null).Succeeded);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        Assert.Equal(3, battle.Conduit);

        Assert.True(cardPlay.PlayCard(battle, shift2.Id, null).Succeeded);
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.Equal(6, battle.Conduit);

        List<PolarityShiftedEvent> shiftEvents = _fixture.Events.Events.OfType<PolarityShiftedEvent>().ToList();
        Assert.Equal(2, shiftEvents.Count);
        Assert.Equal(BattlePolarity.Umbral, shiftEvents[0].NewPolarity);
        Assert.Equal(3, shiftEvents[0].Conduit);
        Assert.Equal(BattlePolarity.Solar, shiftEvents[1].NewPolarity);
        Assert.Equal(6, shiftEvents[1].Conduit);
    }

    [Fact]
    public void EclipsePolarityStrikeInSolarDealsAmountPlusConduitAndBurn()
    {
        (BattleAggregate battle, CardInstance strike, Unit enemy) = StrikeScenario();
        int enemyHpBefore = enemy.CurrentHp;

        // In Solar: deals Amount (16) + Conduit (5) = 21 Flux damage + 3 PlasmaBurn.
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.True(new CardPlayService(new EffectExecutor()).PlayCard(battle, strike.Id, StrikeHex).Succeeded);

        Assert.Equal(enemyHpBefore - 21, enemy.CurrentHp);
        Assert.Equal(3, enemy.Statuses.GetStacks(StatusType.PlasmaBurn));

        // The Solar branch alone ran: no Conduit change, and no Umbral shield or mana for the ally.
        Assert.Equal(5, battle.Conduit);
        Assert.Equal(0, battle.PlayerCommander.Shield);
        Assert.Equal(0.0, battle.PlayerCommander.Mana, precision: 6);
    }

    [Fact]
    public void EclipsePolarityStrikeInUmbralGrantsAmountPlusConduitShieldAndManaToTheLowestHpAlly()
    {
        (BattleAggregate battle, CardInstance strike, _) = StrikeScenario();

        // Flip to Umbral (+4 Conduit -> total Conduit = 9).
        battle.ShiftPolarity(bonusConduit: 4);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        Assert.Equal(9, battle.Conduit);

        // Commander is the sole living ally (MaxMana = 100, Mana = 0, Shield = 0).
        Unit commander = battle.PlayerCommander;
        Assert.Equal(0, commander.Shield);
        Assert.Equal(0.0, commander.Mana, precision: 6);

        // In Umbral: grants Amount (16) + Conduit (9) = 25 Shield + Range (18) Mana to lowest-HP ally.
        Assert.True(new CardPlayService(new EffectExecutor()).PlayCard(battle, strike.Id, StrikeHex).Succeeded);
        Assert.Equal(25, commander.Shield);
        Assert.Equal(18.0, commander.Mana, precision: 6);
    }

    [Fact]
    public void DetonatePlasmaBurnConsumesStacksDealsConduitScaledFluxAndSplashesAdjacentEnemies()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_plasma_detonate"),
            "Plasma Detonate",
            [
                new EnemySpawnSpec(EnemyDummyDefId, 4, 2, StartingTier: PromotionTiers.Base), // Primary target
                new EnemySpawnSpec(EnemyDummyDefId, 5, 2, StartingTier: PromotionTiers.Base), // Adjacent (distance 1)
                new EnemySpawnSpec(EnemyDummyDefId, 6, 5, StartingTier: PromotionTiers.Base)  // Distant
            ],
            BattlefieldLayout.Standard7x6);

        var detonateDef = new CardDefinition(
            new CardDefId("card_test_corona_detonation"),
            "Corona Detonation",
            "Detonate Plasma Burn and splash.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyEnemy,
                OrderEffects: [TestSteps.DetonateMostBurnedEnemy(6, conduitPerBonusDamage: 2, splashRadius: 1)]));

        var detonateCard = CardInstance.Unmodified(new CardInstanceId(1), detonateDef);
        BattleAggregate battle = _fixture.CreateBattle([detonateCard], encounter);
        battle.BeginCommandPhase();
        battle.AddConduit(4); // perStack = 6 + (4 / 2) = 8

        Unit primary = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 2))!.Value)!;
        Unit adjacent = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 2))!.Value)!;
        Unit distant = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 5))!.Value)!;

        battle.ApplyStatus(battle.PlayerCommanderId, primary.Id, StatusType.PlasmaBurn, 5);

        var cardPlay = new CardPlayService(new EffectExecutor());
        Assert.True(cardPlay.PlayCard(battle, detonateCard.Id, HexCoord.FromOffset(4, 2)).Succeeded);

        // 5 stacks * (6 + 4/2) = 40 primary Flux damage; 40 / 2 = 20 splash to adjacent; 0 to distant.
        Assert.Equal(0, primary.Statuses.GetStacks(StatusType.PlasmaBurn));
        Assert.Equal(200 - 40, primary.CurrentHp);
        Assert.Equal(200 - 20, adjacent.CurrentHp);
        Assert.Equal(200, distant.CurrentHp);
    }

    private (BattleAggregate Battle, CardInstance Strike, Unit Enemy) StrikeScenario()
    {
        var strikeCardDef = new CardDefinition(
            new CardDefId("card_test_solar_flare"),
            "Solar Flare",
            "Solar: Flux damage + Plasma Burn. Umbral: Shield + Mana.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyEnemy,
                OrderEffects:
                [
                    TestSteps.EclipseStrike(16, plasmaBurn: 3, mana: 18)
                ]));

        var strike = CardInstance.Unmodified(new CardInstanceId(1), strikeCardDef);
        BattleAggregate battle = _fixture.CreateBattle([strike]);
        battle.BeginCommandPhase();
        battle.AddConduit(5);

        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(StrikeHex)!.Value)!;
        return (battle, strike, enemy);
    }
}
