using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

/// <summary>
/// Deck Bounded Context Aggregate enforcing StS cycling + Deployed Deck Thinning + Champion Fracture vs Swarm Reforming.
/// </summary>
public sealed class DeckAggregate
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

        _drawPile.AddRange(startingCards);
        rng.Shuffle(_drawPile);
    }

    public IReadOnlyList<CardInstance> DrawPile => _drawPile;
    public IReadOnlyList<CardInstance> Hand => _hand;
    public IReadOnlyList<CardInstance> DiscardPile => _discardPile;
    public IReadOnlyList<CardInstance> DeployedPile => _deployedPile;
    public IReadOnlyList<CardInstance> ExhaustedPile => _exhaustedPile;
    public IReadOnlyList<CardInstance> FracturedPile => _fracturedPile;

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

    public IReadOnlyList<CardInstance> Draw(int count, IRandomNumberGenerator rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        var drawn = new List<CardInstance>(Math.Max(0, count));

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
            drawn.Add(card);
        }

        return drawn;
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

    public bool MoveFromHandToDiscard(CardInstanceId cardId)
    {
        CardInstance? card = RemoveFromHand(cardId);
        if (card is null)
        {
            return false;
        }

        _discardPile.Add(card);
        return true;
    }

    public bool MoveFromHandToExhausted(CardInstanceId cardId)
    {
        CardInstance? card = RemoveFromHand(cardId);
        if (card is null)
        {
            return false;
        }

        _exhaustedPile.Add(card);
        return true;
    }

    public bool MoveFromHandToDeployed(CardInstanceId cardId, UnitId deployedUnitId)
    {
        CardInstance? card = RemoveFromHand(cardId);
        if (card is null)
        {
            return false;
        }

        card.MarkDeployed(deployedUnitId);
        _deployedPile.Add(card);
        return true;
    }

    /// <summary>
    /// Called when a deployed allied unit dies.
    /// Champions/Banners Fracture (exhausted for rest of battle); Reforming Swarms recycle to Discard.
    /// </summary>
    public bool HandleDeployedUnitDeath(UnitId unitId, bool isReforming)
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

    private CardInstance? RemoveFromHand(CardInstanceId cardId)
    {
        int index = _hand.FindIndex(c => c.Id == cardId);
        if (index < 0)
        {
            return null;
        }

        CardInstance card = _hand[index];
        _hand.RemoveAt(index);
        return card;
    }
}
