using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Picks the distinct cards a reward offers: non-starter cards that fit the commander's faction first, widening to any
/// non-starter card and then to any card when too few fit, and steering away from a third card of one type.
/// </summary>
internal static class RewardCardPicks
{
    private const int DiversityFromOfferSize = 3;

    /// <summary>
    /// Battle spoils and armory requisitions offer cards from beyond the starter decks; the picker only falls back on
    /// starter cards when <see cref="ContentOffersSpoils"/> is false.
    /// </summary>
    public static bool IsOfferedAsSpoil(CardDefinition card) => card.Rarity != CardRarity.Starter;

    /// <summary>
    /// Whether any of <paramref name="cards"/> is offered as a spoil. When none is, the spoils picker offers starter
    /// cards instead, so a saved offer of starter cards is only reachable then.
    /// </summary>
    public static bool ContentOffersSpoils(IEnumerable<CardDefinition> cards) => cards.Any(IsOfferedAsSpoil);

    public static CardPicks Pick(CardOfferPicker picker, IReadOnlyList<CardDefinition> pool, RewardCardDraw draw)
    {
        List<CardDefinition> candidates = Candidates(picker, pool, draw.Count);
        int pickCount = Math.Min(draw.Count, candidates.Count);
        var picked = new List<CardDefinition>(pickCount);
        CardOfferHistory history = picker.History;

        for (int k = 0; k < pickCount && candidates.Count > 0; k++)
        {
            bool heroicGuaranteed = k == 0 && draw.HeroicFirst && candidates.Exists(static c => c.Rarity == CardRarity.Heroic);
            CardRarity targetRarity = heroicGuaranteed
                ? CardRarity.Heroic
                : picker.RollRarity(draw.EliteOdds, history.RarePityOffset);

            CardDefinition chosen = picker.PickWeighted(Bucket(candidates, picked, targetRarity, draw.Count));
            picked.Add(chosen);
            candidates.Remove(chosen);

            if (draw.TracksPity)
            {
                history = history.AfterRewardCard(chosen.Rarity);
            }
        }

        if (picked.Count > 0)
        {
            history = history.Recording(picked.Select(static c => c.Id));
        }

        return new CardPicks([.. picked], history);
    }

    private static List<CardDefinition> Candidates(CardOfferPicker picker, IReadOnlyList<CardDefinition> pool, int count)
    {
        var candidates = pool.Where(card => IsOfferedAsSpoil(card) && picker.Fits(card)).ToList();
        if (candidates.Count < count)
        {
            AddMissing(candidates, pool, IsOfferedAsSpoil);
        }

        if (!ContentOffersSpoils(pool))
        {
            AddMissing(candidates, pool, static _ => true);
        }

        return candidates;
    }

    private static void AddMissing(List<CardDefinition> target, IReadOnlyList<CardDefinition> source, Func<CardDefinition, bool> predicate)
    {
        foreach (CardDefinition candidate in source)
        {
            if (predicate(candidate) && !target.Exists(card => card.Id == candidate.Id))
            {
                target.Add(candidate);
            }
        }
    }

    /// <summary>
    /// The rolled rarity's bucket, except that once the first two picks of a full offer share a type, the third avoids it:
    /// from the bucket when it can, else from the candidates at the rolled rarity.
    /// </summary>
    private static List<CardDefinition> Bucket(
        List<CardDefinition> candidates, List<CardDefinition> picked, CardRarity targetRarity, int offerSize)
    {
        List<CardDefinition> bucket = CardRarityBuckets.CollectWithFallback(candidates, targetRarity);
        if (offerSize < DiversityFromOfferSize || !CardRarityBuckets.AllOneType(picked))
        {
            return bucket;
        }

        CardType repeatedType = picked[0].Play.CardType;
        List<CardDefinition> diverseBucket = CardRarityBuckets.ExcludingType(bucket, repeatedType);
        if (diverseBucket.Count > 0)
        {
            return diverseBucket;
        }

        List<CardDefinition> diversePool = CardRarityBuckets.ExcludingType(candidates, repeatedType);
        return diversePool.Count > 0 ? CardRarityBuckets.CollectWithFallback(diversePool, targetRarity) : bucket;
    }
}
