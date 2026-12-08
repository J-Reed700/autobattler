using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What opening a Command Phase deals the player.</summary>
public sealed class CommandPhaseTests
{
    /// <summary>The opening Command Phase, before the first pulse, deals the opening hand.</summary>
    [Fact]
    public void TheOpeningCommandPhaseDealsTheOpeningHand()
    {
        var order = new CardDefinition(new CardDefId("card_net_order"), "Net Order", "", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None));
        CardInstance[] deck = [.. Enumerable.Range(1, 8).Select(i => CardInstance.Unmodified(new CardInstanceId(i), order))];
        BattleAggregate battle = new BattleBuilder().WithCards(deck).Build();

        battle.BeginCommandPhase();

        Assert.Equal(BattleAggregate.OpeningHandDrawCount, battle.Deck.Hand.Count);
    }

    /// <summary>The opening Command Phase gives the opening energy.</summary>
    [Fact]
    public void TheOpeningCommandPhaseGivesTheOpeningEnergy()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        battle.BeginCommandPhase();

        Assert.Equal(BattleAggregate.OpeningCommandEnergy, battle.Energy);
    }
}
