using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What opening a Command Phase deals the player.</summary>
public sealed class CommandPhaseTests
{
    /// <summary>A Command Phase asked for a hand of a given size deals that many cards, not the phase's usual draw.</summary>
    [Fact]
    public void ACommandPhaseDealsTheHandItIsAskedFor()
    {
        var order = new CardDefinition(new CardDefId("card_net_order"), "Net Order", "", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None));
        CardInstance[] deck = [.. Enumerable.Range(1, 8).Select(i => new CardInstance(new CardInstanceId(i), order))];
        BattleAggregate battle = new BattleBuilder().WithCards(deck).Build();
        Assert.NotEqual(2, BattleAggregate.OpeningHandDrawCount);

        battle.BeginCommandPhase(drawCount: 2);

        Assert.Equal(2, battle.Deck.Hand.Count);
    }

    /// <summary>A Command Phase asked for an energy refill gives that much, not the phase's usual energy.</summary>
    [Fact]
    public void ACommandPhaseGivesTheEnergyItIsAskedFor()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Assert.NotEqual(2, BattleAggregate.OpeningCommandEnergy);

        battle.BeginCommandPhase(energyRefill: 2);

        Assert.Equal(2, battle.Energy);
    }
}
