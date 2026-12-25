using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Deck;

public sealed class DeckAggregateTests
{
    private static CardDefinition MakeDef(string id, CardType cardType, int cost = 1) =>
        new(
            new CardDefId(id),
            id,
            "Test card",
            FactionTag.Neutral,
            new CardCost(cost),
            new CardPlay(
                cardType,
                cardType == CardType.Unit ? CardTargetRule.DeployOrPromoteHex : CardTargetRule.AnyAlly));

    private static List<CardInstance> CreateSampleCards(int count, CardType type = CardType.Order)
    {
        var list = new List<CardInstance>(count);
        for (int i = 1; i <= count; i++)
        {
            list.Add(CardInstance.Unmodified(new CardInstanceId(i), MakeDef($"card_{i}", type)));
        }

        return list;
    }

    [Fact]
    public void ShuffleWithSameSeedProducesIdenticalDrawOrder()
    {
        var deckA = new DeckAggregate(CreateSampleCards(8), new DeterministicRng(12345));
        var deckB = new DeckAggregate(CreateSampleCards(8), new DeterministicRng(12345));

        deckA.Draw(8, new DeterministicRng(12345));
        IReadOnlyList<CardInstance> handA = deckA.Hand;
        deckB.Draw(8, new DeterministicRng(12345));
        IReadOnlyList<CardInstance> handB = deckB.Hand;

        Assert.Equal(handA.Select(c => c.Id), handB.Select(c => c.Id));
    }

    [Fact]
    public void DrawReshufflesDiscardPileWhenDrawPileExhausted()
    {
        var rng = new DeterministicRng(99);
        var deck = new DeckAggregate(CreateSampleCards(4), rng);

        deck.Draw(3, rng);
        IReadOnlyList<CardInstance> firstDraw = deck.Hand;
        Assert.Equal(3, firstDraw.Count);
        Assert.Single(deck.DrawPile);

        deck.DiscardHand();
        Assert.Empty(deck.Hand);
        Assert.Equal(3, deck.DiscardPile.Count);

        // Drawing 4 cards takes the 1 remaining card, reshuffles the 3 discarded cards, then draws 3 more.
        deck.Draw(4, rng);
        IReadOnlyList<CardInstance> secondDraw = deck.Hand;
        Assert.Equal(4, secondDraw.Count);
        Assert.Equal(4, deck.Hand.Count);
        Assert.Empty(deck.DrawPile);
        Assert.Empty(deck.DiscardPile);

        // Drawing when both draw and discard are empty yields zero additional cards.
        deck.Draw(2, rng);
        Assert.Equal(4, deck.Hand.Count);
    }

    [Fact]
    public void DeployedCardThinsDeckUntilUnitDies()
    {
        var rng = new DeterministicRng(7);
        var champion = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("champ", CardType.Unit));
        var order1 = CardInstance.Unmodified(new CardInstanceId(2), MakeDef("ord1", CardType.Order));
        var order2 = CardInstance.Unmodified(new CardInstanceId(3), MakeDef("ord2", CardType.Order));

        var deck = new DeckAggregate([champion, order1, order2], rng);
        deck.Draw(3, rng);

        var deployedUnitId = new UnitId(101);
        deck.MoveFromHandToDeployed(champion.Id, deployedUnitId);
        Assert.Equal(deployedUnitId, champion.DeployedUnitId);
        Assert.Single(deck.DeployedPile);

        deck.DiscardHand();

        // Cycle multiple times: only the 2 non-deployed orders remain in rotation.
        deck.Draw(5, rng);
        IReadOnlyList<CardInstance> redrawn = deck.Hand;
        Assert.Equal(2, redrawn.Count);
        Assert.DoesNotContain(redrawn, c => c.Id == champion.Id);
    }

    [Fact]
    public void ChampionDeathMovesCardToFracturedPileAndNeverRecycles()
    {
        var rng = new DeterministicRng(11);
        var champion = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("champ", CardType.Unit));
        var order = CardInstance.Unmodified(new CardInstanceId(2), MakeDef("ord", CardType.Order));

        var deck = new DeckAggregate([champion, order], rng);
        deck.Draw(2, rng);

        var championUnitId = new UnitId(200);
        deck.MoveFromHandToDeployed(champion.Id, championUnitId);
        deck.DiscardHand();

        Assert.True(deck.TryHandleDeployedUnitDeath(championUnitId, isReforming: false));
        Assert.Empty(deck.DeployedPile);
        Assert.Single(deck.FracturedPile);
        Assert.True(champion.IsFractured);
        Assert.Null(champion.DeployedUnitId);

        deck.Draw(5, rng);
        IReadOnlyList<CardInstance> redrawn = deck.Hand;
        CardInstance onlyCard = Assert.Single(redrawn);
        Assert.Equal(order.Id, onlyCard.Id);
    }

    [Fact]
    public void SwarmReformingDeathMovesCardToDiscardPileAndRecyclesIntoDraw()
    {
        var rng = new DeterministicRng(19);
        var swarm = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("swarm", CardType.Unit));
        var deck = new DeckAggregate([swarm], rng);
        deck.Draw(1, rng);

        var swarmUnitId = new UnitId(300);
        deck.MoveFromHandToDeployed(swarm.Id, swarmUnitId);
        Assert.Empty(deck.Hand);
        Assert.Single(deck.DeployedPile);

        Assert.True(deck.TryHandleDeployedUnitDeath(swarmUnitId, isReforming: true));
        Assert.Empty(deck.DeployedPile);
        Assert.Empty(deck.FracturedPile);
        Assert.Single(deck.DiscardPile);
        Assert.False(swarm.IsFractured);
        Assert.Null(swarm.DeployedUnitId);

        deck.Draw(1, rng);
        IReadOnlyList<CardInstance> redrawn = deck.Hand;
        CardInstance recycled = Assert.Single(redrawn);
        Assert.Equal(swarm.Id, recycled.Id);
    }

    [Fact]
    public void AugmentMovesToExhaustedPileAndDoesNotRecycle()
    {
        var rng = new DeterministicRng(23);
        var augment = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("aug", CardType.Augment, cost: 1));

        var deck = new DeckAggregate([augment], rng);
        deck.Draw(1, rng);

        deck.MoveFromHandToExhausted(augment.Id);
        Assert.Empty(deck.Hand);
        Assert.Empty(deck.DiscardPile);
        Assert.Single(deck.ExhaustedPile);

        deck.Draw(1, rng);
        Assert.Empty(deck.Hand);
    }

    [Fact]
    public void MovingACardTheHandDoesNotHoldIsAFault()
    {
        var rng = new DeterministicRng(29);
        var card = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("held", CardType.Order));
        var deck = new DeckAggregate([card], rng);

        Assert.Throws<InvalidOperationException>(() => deck.MoveFromHandToDiscard(card.Id));
        Assert.Throws<InvalidOperationException>(() => deck.MoveFromHandToExhausted(card.Id));
        Assert.Throws<InvalidOperationException>(() => deck.MoveFromHandToDeployed(card.Id, new UnitId(1)));
    }

    [Fact]
    public void ConstructorRejectsNullAndDuplicateCardIdsAndDrawRejectsNegativeCount()
    {
        var rng = new DeterministicRng(31);
        var cardA = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("a", CardType.Order));
        var cardB = CardInstance.Unmodified(new CardInstanceId(1), MakeDef("b", CardType.Order));

        Assert.Throws<ArgumentNullException>(() => new DeckAggregate([null!], rng));
        Assert.Throws<ArgumentException>(() => new DeckAggregate([cardA, cardB], rng));

        var deck = new DeckAggregate([cardA], rng);
        Assert.Throws<ArgumentOutOfRangeException>(() => deck.Draw(-1, rng));
    }
}
