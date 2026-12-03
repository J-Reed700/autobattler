using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Picks the cards one offer shows: it rolls each card's rarity from the act's odds and the rare pity, then draws from
/// that rarity weighted by faction and by how recently the card was offered.
/// </summary>
internal sealed class CardOfferPicker(CommanderFaction faction, int actNumber, CardOfferHistory history, DeterministicRng rng)
{
    private const int FreshOfferWeight = 5;
    private const int RecentOfferWeight = 1;

    /// <summary>The history the offer started from; picks read it, and the offer records into it once it is complete.</summary>
    public CardOfferHistory History => history;

    /// <summary>Whether a reward for the commander's faction can offer <paramref name="card"/>.</summary>
    public bool Offers(CardDefinition card) => OfferableCards.IsOfferedTo(card, faction);

    public CardRarity RollRarity(bool eliteOdds, int rarePityOffset) =>
        CardRarityOdds.For(actNumber, eliteOdds).Roll(rarePityOffset, rng);

    public CardDefinition PickWeighted(List<CardDefinition> bucket) => WeightedDraw.Pick(bucket, OfferWeight, rng);

    /// <summary>A card from <paramref name="pool"/> not yet <paramref name="taken"/>, or null when none is left.</summary>
    public CardDefinition? PickAmong(IEnumerable<CardDefinition> pool, IReadOnlySet<CardDefId> taken, bool eliteOdds)
    {
        var available = pool.Where(card => !taken.Contains(card.Id)).ToList();
        if (available.Count == 0)
        {
            return null;
        }

        CardRarity targetRarity = RollRarity(eliteOdds, history.RarePityOffset);
        return PickWeighted(CardRarityBuckets.CollectWithFallback(available, targetRarity));
    }

    private int OfferWeight(CardDefinition card) =>
        faction.OfferWeight(card.FactionTag) * (history.WasRecentlyOffered(card.Id) ? RecentOfferWeight : FreshOfferWeight);
}
