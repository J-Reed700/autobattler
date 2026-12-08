using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How a battle in real time opens, and what each of its waves starts afresh.</summary>
public sealed class RealTimeTests
{
    [Fact]
    public void EnteringRealTimeGivesNoMoreThanTheEnergyCap()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        battle.EnterRealtimeMode(battle.MaxEnergy + 5);

        Assert.Equal(battle.MaxEnergy, battle.Energy);
    }

    /// <summary>The opening hand of real time takes a relic's extra cards as a Command Phase's hand does.</summary>
    [Fact]
    public void EnteringRealTimeDealsARelicsExtraCards()
    {
        var order = new CardDefinition(new CardDefId("card_net_order"), "Net Order", "", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None));
        CardInstance[] deck = [.. Enumerable.Range(1, 12).Select(i => CardInstance.Unmodified(new CardInstanceId(i), order))];
        BattleAggregate battle = new BattleBuilder().WithCards(deck).WithRelic(new RelicPassiveModifiers(new RelicCommandModifiers(BonusDrawPerPhase: 2))).Build();

        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);

        Assert.Equal(BattleAggregate.OpeningHandDrawCount + 2, battle.Deck.Hand.Count);
    }

    /// <summary>A real-time hand is topped up while it holds fewer cards than a relic's extra cards make its size.</summary>
    [Fact]
    public void ARealTimeHandBelowARelicsLargerSizeIsDealtOneCard()
    {
        var order = new CardDefinition(new CardDefId("card_net_order"), "Net Order", "", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None));
        CardInstance[] deck = [.. Enumerable.Range(1, 30).Select(i => CardInstance.Unmodified(new CardInstanceId(i), order))];
        BattleAggregate battle = new BattleBuilder().WithCards(deck).WithRelic(new RelicPassiveModifiers(new RelicCommandModifiers(BonusDrawPerPhase: 2))).Build();
        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);
        var cardPlay = new CardPlayService(new EffectExecutor());
        foreach (CardInstance played in battle.Deck.Hand.Take(2).ToList())
        {
            Assert.True(cardPlay.PlayCard(battle, played.Id, null).Succeeded);
        }

        Assert.Equal(BattleAggregate.OpeningHandDrawCount + 2 - 2, battle.Deck.Hand.Count);

        battle.RefillRealtimeHand();

        Assert.Equal(BattleAggregate.BaseHandDrawCount + 2, battle.Deck.Hand.Count);
    }

    /// <summary>A relic's energy for the first kill of a pulse comes again with each wave of real time.</summary>
    [Fact]
    public void EachWaveOfRealTimeRewardsItsFirstKillAfresh()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 1, StartingTier: PromotionTiers.Base))
            .WithRelic(new RelicPassiveModifiers(new RelicCommandModifiers(FirstKillEnergyBankPerPulse: 2)))
            .Build();
        battle.EnterRealtimeMode(0);
        IReadOnlyList<Unit> enemies = battle.GetAliveUnits(Faction.Enemy);
        Assert.Equal(2, enemies.Count);
        battle.DealDamage(null, enemies[0].Id, 10_000, DamageType.True, DamageOrigin.Attack);
        Assert.Equal(2, battle.Energy);

        battle.AdvanceRealtimeWavePulse();
        battle.DealDamage(null, enemies[1].Id, 10_000, DamageType.True, DamageOrigin.Attack);

        Assert.Equal(4, battle.Energy);
    }
}
