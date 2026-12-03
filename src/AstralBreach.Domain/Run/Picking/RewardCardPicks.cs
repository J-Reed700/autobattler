using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// Picks the distinct cards a reward offers from the non-starter cards that fit the commander's faction, steering away
/// from a third card of one type. Content stocks every faction with more such cards than a reward offers (the validator
/// checks it), so too few candidates is broken content and refused.
/// </summary>
internal static class RewardCardPicks
{
    private const int DiversityFromOfferSize = 3;

    public static CardPicks Pick(CardOfferPicker picker, IReadOnlyList<CardDefinition> pool, RewardCardDraw draw)
    {
        List<CardDefinition> candidates = Candidates(picker, pool, draw.Count);
        var picked = new List<CardDefinition>(draw.Count);
        CardOfferHistory history = picker.History;

        for (int k = 0; k < draw.Count; k++)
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

        return new CardPicks([.. picked], history.Recording(picked.Select(static c => c.Id)));
    }

    private static List<CardDefinition> Candidates(CardOfferPicker picker, IReadOnlyList<CardDefinition> pool, int count)
    {
        var candidates = pool.Where(card => !card.IsStarter && picker.Fits(card)).ToList();
        return candidates.Count >= count
            ? candidates
            : throw new InvalidOperationException($"A reward offers {count} cards but only {candidates.Count} fit; content must stock every faction.");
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
