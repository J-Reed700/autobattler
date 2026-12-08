using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class KineticShiftTests
{
    private readonly ExpansionFixture _fixture = new();

    [Fact]
    public void SwapAlliesAndBuffSwapsUnitsEmitsUnitShiftedForBothAndAppliesShieldAndAttack()
    {
        var swapDef = new CardDefinition(
            new CardDefId("card_test_vector_swap"),
            "Vector Swap",
            "Swap ally with Commander and buff both.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyAlly,
                OrderEffects: [TestSteps.SwapWithAlly(shield: 16, attackBonus: 3)]));

        var swapCard = CardInstance.Unmodified(new CardInstanceId(1), swapDef);
        BattleAggregate battle = _fixture.CreateBattle([swapCard]);
        battle.BeginCommandPhase();

        HexCoord commanderStart = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        HexCoord allyStart = HexCoord.FromOffset(2, 2);
        Unit ally = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, allyStart, new CardInstanceId(99), DeployedCardLoadouts.Plain)!;

        int commanderAtkBefore = battle.PlayerCommander.Stats.Offense.Attack;
        int allyAtkBefore = ally.Stats.Offense.Attack;

        var cardPlay = new CardPlayService(new EffectExecutor());
        Assert.True(cardPlay.PlayCard(battle, swapCard.Id, allyStart).Succeeded);

        // Positions swapped.
        Assert.Equal(allyStart, battle.Grid.GetUnitPosition(battle.PlayerCommanderId));
        Assert.Equal(commanderStart, battle.Grid.GetUnitPosition(ally.Id));

        // UnitShiftedEvent emitted for both units with WasForced == false.
        List<UnitShiftedEvent> shiftedEvents = _fixture.Events.Events.OfType<UnitShiftedEvent>().ToList();
        Assert.Contains(shiftedEvents, e => e.UnitId == ally.Id && e.From == allyStart && e.To == commanderStart && !e.WasForced);
        Assert.Contains(shiftedEvents, e => e.UnitId == battle.PlayerCommanderId && e.From == commanderStart && e.To == allyStart && !e.WasForced);

        // Both units gained +16 Shield and +3 Attack.
        Assert.Equal(16, battle.PlayerCommander.Shield);
        Assert.Equal(16, ally.Shield);
        Assert.Equal(commanderAtkBefore + 3, battle.PlayerCommander.Stats.Offense.Attack);
        Assert.Equal(allyAtkBefore + 3, ally.Stats.Offense.Attack);
    }

    [Fact]
    public void KnockbackTargetDealsCollisionDamageOnBoardEdgeAndWhenSlammingIntoAnotherEnemy()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_knockback_collisions"),
            "Knockback Collisions",
            [
                new EnemySpawnSpec(EnemyDummyDefId, 6, 3, StartingTier: PromotionTiers.Base), // On right board edge (col 6 of 0..6)
                new EnemySpawnSpec(EnemyDummyDefId, 4, 3, StartingTier: PromotionTiers.Base), // Will be pushed East into (5, 3)
                new EnemySpawnSpec(EnemyDummyDefId, 5, 3, StartingTier: PromotionTiers.Base)  // Blocker enemy at (5, 3)
            ],
            BattlefieldLayout.Standard7x6);

        var knockbackDef = new CardDefinition(
            new CardDefId("card_test_shockwave"),
            "Shockwave Pulse",
            "Knock enemy back 2 hexes with 20 collision damage.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy, OrderEffects: [TestSteps.KnockTargetBack(collisionDamage: 20, distance: 2)]));

        var knockEdge = CardInstance.Unmodified(new CardInstanceId(1), knockbackDef);
        var knockSlam = CardInstance.Unmodified(new CardInstanceId(2), knockbackDef);

        BattleAggregate battle = _fixture.CreateBattle([knockEdge, knockSlam], encounter);
        battle.BeginCommandPhase();

        Unit edgeEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 3))!.Value)!;
        Unit frontEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 3))!.Value)!;
        Unit blockerEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 3))!.Value)!;

        var cardPlay = new CardPlayService(new EffectExecutor());

        // Case 1: Board edge collision -> 20 collision damage + 10 base kinetic damage = 30 total.
        Assert.True(cardPlay.PlayCard(battle, knockEdge.Id, HexCoord.FromOffset(6, 3)).Succeeded);
        Assert.Equal(200 - 30, edgeEnemy.CurrentHp);

        // Case 2: Slamming frontEnemy at (4, 3) East into blockerEnemy at (5, 3).
        // frontEnemy takes 20 collision + 10 base = 30; blockerEnemy takes 20 collision!
        Assert.True(cardPlay.PlayCard(battle, knockSlam.Id, HexCoord.FromOffset(4, 3)).Succeeded);
        Assert.Equal(200 - 30, frontEnemy.CurrentHp);
        Assert.Equal(200 - 20, blockerEnemy.CurrentHp);
    }

    [Fact]
    public void PerPulseShiftBuffCapPreventsInfiniteScalingAndResetsOnNextPulse()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        battle.BeginCommandPhase();

        // Deploy 2 unique Kinetic units -> activates Kinetic Tier 1 (+6 Shield, +1 ATK per shift, capped per pulse).
        Unit kineticA = battle.TryDeployUnitFromCard(AllyKineticADefId, Faction.Player, HexCoord.FromOffset(1, 2), new CardInstanceId(10), DeployedCardLoadouts.Plain)!;
        _ = battle.TryDeployUnitFromCard(AllyKineticBDefId, Faction.Player, HexCoord.FromOffset(1, 4), new CardInstanceId(11), DeployedCardLoadouts.Plain)!;

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        int atkStart = kineticA.Stats.Offense.Attack;
        int shieldStart = kineticA.Shield;
        HexCoord hexA = HexCoord.FromOffset(1, 2);
        HexCoord hexB = HexCoord.FromOffset(2, 2);

        // Shift twice more than the cap within Pulse 1 -> only the first MaxShiftBuffsPerUnitPerPulse grant stats/shield.
        for (int i = 0; i < BattleAggregate.MaxShiftBuffsPerUnitPerPulse + 2; i++)
        {
            HexCoord from = i % 2 == 0 ? hexA : hexB;
            HexCoord to = i % 2 == 0 ? hexB : hexA;
            battle.NotifyUnitShifted(kineticA.Id, from, to, wasForced: false);
        }

        Assert.Equal(atkStart + BattleAggregate.MaxShiftBuffsPerUnitPerPulse, kineticA.Stats.Offense.Attack);
        Assert.Equal(shieldStart + (BattleAggregate.MaxShiftBuffsPerUnitPerPulse * 6), kineticA.Shield);

        // Next pulse resets the per-pulse cap so shifting grants buffs again.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        int atkPulse2Start = kineticA.Stats.Offense.Attack;
        int shieldPulse2Start = kineticA.Shield;
        battle.NotifyUnitShifted(kineticA.Id, hexA, hexB, wasForced: false);

        Assert.Equal(atkPulse2Start + 1, kineticA.Stats.Offense.Attack);
        Assert.Equal(shieldPulse2Start + 6, kineticA.Shield);
    }
}
