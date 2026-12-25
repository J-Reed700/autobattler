using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

/// <summary>
/// The player's cards in a battle and where each lies: cards cycle from the draw pile through the hand to the discard
/// pile, a deployed unit's card is set aside while the unit lives, and a card falls out of play when its unit is
/// lost, unless its kind reforms.
/// </summary>
public sealed class DeckAggregate : IDeckView
{
    private readonly List<CardInstance> _drawPile = [];
    private readonly List<CardInstance> _hand = [];
    private readonly List<CardInstance> _discardPile = [];
    private readonly List<CardInstance> _deployedPile = [];
    private readonly List<CardInstance> _exhaustedPile = [];
    private readonly List<CardInstance> _fracturedPile = [];

    public DeckAggregate(IEnumerable<CardInstance> startingCards, IRandomNumberGenerator rng)
    {
        ArgumentNullException.ThrowIfNull(startingCards);
        ArgumentNullException.ThrowIfNull(rng);

        var seenIds = new HashSet<CardInstanceId>();
        foreach (CardInstance card in startingCards)
        {
            ArgumentNullException.ThrowIfNull(card);
            if (!seenIds.Add(card.Id))
            {
                throw new ArgumentException($"Duplicate card instance ID {card.Id}.", nameof(startingCards));
            }

            _drawPile.Add(card);
        }

        rng.Shuffle(_drawPile);
        DrawPile = _drawPile.AsReadOnly();
        Hand = _hand.AsReadOnly();
        DiscardPile = _discardPile.AsReadOnly();
        DeployedPile = _deployedPile.AsReadOnly();
        ExhaustedPile = _exhaustedPile.AsReadOnly();
        FracturedPile = _fracturedPile.AsReadOnly();
    }

    public IReadOnlyList<CardInstance> DrawPile { get; }
    public IReadOnlyList<CardInstance> Hand { get; }
    public IReadOnlyList<CardInstance> DiscardPile { get; }
    public IReadOnlyList<CardInstance> DeployedPile { get; }
    public IReadOnlyList<CardInstance> ExhaustedPile { get; }
    public IReadOnlyList<CardInstance> FracturedPile { get; }

    public CardInstance? FindInHand(CardInstanceId id)
    {
        for (int i = 0; i < _hand.Count; i++)
        {
            if (_hand[i].Id == id)
            {
                return _hand[i];
            }
        }

        return null;
    }

    /// <summary>Deals up to <paramref name="count"/> cards into the hand, reshuffling the discard pile when the draw pile runs dry.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    public void Draw(int count, IRandomNumberGenerator rng)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentNullException.ThrowIfNull(rng);

        for (int i = 0; i < count; i++)
        {
            if (_drawPile.Count == 0)
            {
                if (_discardPile.Count == 0)
                {
                    break;
                }

                _drawPile.AddRange(_discardPile);
                _discardPile.Clear();
                rng.Shuffle(_drawPile);
            }

            int lastIdx = _drawPile.Count - 1;
            CardInstance card = _drawPile[lastIdx];
            _drawPile.RemoveAt(lastIdx);
            _hand.Add(card);
        }
    }

    public void DiscardHand()
    {
        if (_hand.Count == 0)
        {
            return;
        }

        _discardPile.AddRange(_hand);
        _hand.Clear();
    }

    /// <summary>Moves a card of the hand to the discard pile.</summary>
    /// <exception cref="InvalidOperationException">The hand holds no card <paramref name="cardId"/>.</exception>
    public void MoveFromHandToDiscard(CardInstanceId cardId) => _discardPile.Add(RemoveFromHand(cardId));

    /// <summary>Moves a card of the hand to the exhausted pile.</summary>
    /// <exception cref="InvalidOperationException">The hand holds no card <paramref name="cardId"/>.</exception>
    public void MoveFromHandToExhausted(CardInstanceId cardId) => _exhaustedPile.Add(RemoveFromHand(cardId));

    /// <summary>Sets a card of the hand aside while the unit it deployed lives.</summary>
    /// <exception cref="InvalidOperationException">The hand holds no card <paramref name="cardId"/>.</exception>
    public void MoveFromHandToDeployed(CardInstanceId cardId, UnitId deployedUnitId)
    {
        CardInstance card = RemoveFromHand(cardId);
        card.MarkDeployed(deployedUnitId);
        _deployedPile.Add(card);
    }

    /// <summary>
    /// A deployed unit has fallen: its card fractures for the rest of the battle, or, for a reforming unit, goes back to
    /// the discard pile. Reports whether the unit was one the deck had deployed.
    /// </summary>
    public bool TryHandleDeployedUnitDeath(UnitId unitId, bool isReforming)
    {
        int index = _deployedPile.FindIndex(c => c.DeployedUnitId == unitId);
        if (index < 0)
        {
            return false;
        }

        CardInstance card = _deployedPile[index];
        _deployedPile.RemoveAt(index);

        if (isReforming)
        {
            card.ClearDeployed();
            _discardPile.Add(card);
        }
        else
        {
            card.MarkFractured();
            _fracturedPile.Add(card);
        }

        return true;
    }

    private CardInstance RemoveFromHand(CardInstanceId cardId)
    {
        int index = _hand.FindIndex(c => c.Id == cardId);
        if (index < 0)
        {
            throw new InvalidOperationException($"The hand holds no card {cardId.Value}.");
        }

        CardInstance card = _hand[index];
        _hand.RemoveAt(index);
        return card;
    }
}
