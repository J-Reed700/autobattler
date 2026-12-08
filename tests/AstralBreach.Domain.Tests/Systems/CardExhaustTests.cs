using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class CardExhaustTests
{
    [Fact]
    public void OrderCardWithExhaustsOnPlayMovesToExhaustedPileInsteadOfDiscardPile()
    {
        var exhaustingOrderDef = new CardDefinition(
            new CardDefId("c_exhaust_order"),
            "Final Decree",
            "Deal 10 Flux damage and exhaust.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyEnemy,
                OrderEffects: [TestSteps.DamageTarget(10)],
                ExhaustsOnPlay: true));
        var normalOrderDef = new CardDefinition(
            new CardDefId("c_normal_order"),
            "Pulse Ping",
            "Deal 5 Flux damage.",
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy, OrderEffects: [TestSteps.DamageTarget(5)]));

        var exhaustingCard = CardInstance.Unmodified(new CardInstanceId(1), exhaustingOrderDef);
        var normalCard = CardInstance.Unmodified(new CardInstanceId(2), normalOrderDef);

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = [exhaustingCard, normalCard] });
        battle.BeginCommandPhase();

        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        HexCoord enemyPos = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        var cardPlay = SystemsBattle.CardPlay();

        CardPlayOutcome exhaustOutcome = cardPlay.PlayCard(battle, exhaustingCard.Id, enemyPos);
        Assert.True(exhaustOutcome.Succeeded);
        Assert.Single(battle.Deck.ExhaustedPile);
        Assert.Equal(exhaustingCard.Id, battle.Deck.ExhaustedPile[0].Id);
        Assert.Empty(battle.Deck.DiscardPile);

        CardPlayOutcome normalOutcome = cardPlay.PlayCard(battle, normalCard.Id, enemyPos);
        Assert.True(normalOutcome.Succeeded);
        Assert.Single(battle.Deck.ExhaustedPile);
        Assert.Single(battle.Deck.DiscardPile);
        Assert.Equal(normalCard.Id, battle.Deck.DiscardPile[0].Id);
    }
}
