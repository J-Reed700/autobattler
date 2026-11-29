using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Deck;

public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    CardType CardType,
    int EnergyCost,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId = null,
    AugmentDefId? AugmentDefId = null,
    IReadOnlyList<EffectSpec>? OrderEffects = null,
    string FactionTag = "neutral",
    CardRarity Rarity = CardRarity.Common,
    bool IsXCost = false,
    bool ExhaustsOnPlay = false,
    int StarCost = 0,
    int StarsGranted = 0);

public sealed class CardInstance
{
    public CardInstance(
        CardInstanceId id,
        CardDefinition definition,
        int upgradeLevel = 0,
        CardEnchantmentDefinition? enchantment = null,
        IReadOnlyList<ItemDefinition>? equippedItems = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = id;
        Definition = definition;
        UpgradeLevel = Math.Max(0, upgradeLevel);
        Enchantment = enchantment;
        EquippedItems = equippedItems is { Count: > 0 } ? [.. equippedItems] : [];
    }

    public CardInstanceId Id { get; }
    public CardDefinition Definition { get; }
    public int UpgradeLevel { get; private set; }
    public CardEnchantmentDefinition? Enchantment { get; private set; }
    public IReadOnlyList<ItemDefinition> EquippedItems { get; }
    public UnitId? DeployedUnitId { get; private set; }
    public bool IsFractured { get; private set; }

    public int EffectiveCost => Definition.IsXCost
        ? 0
        : Math.Max(0, Definition.EnergyCost - (UpgradeLevel > 0 ? 1 : 0));

    public void Upgrade() => UpgradeLevel++;
    public void ApplyEnchantment(CardEnchantmentDefinition enchantment) => Enchantment = enchantment ?? throw new ArgumentNullException(nameof(enchantment));

    public void MarkDeployed(UnitId unitId)
    {
        DeployedUnitId = unitId;
        IsFractured = false;
    }

    public void ClearDeployed()
    {
        DeployedUnitId = null;
    }

    public void MarkFractured()
    {
        DeployedUnitId = null;
        IsFractured = true;
    }
}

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
