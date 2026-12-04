using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>Narrowing a card offer's candidates to the rolled rarity, and away from a card type already offered.</summary>
internal static class CardRarityBuckets
{
    /// <summary>The candidates of <paramref name="desiredRarity"/>, falling back one rarity down, then to all of them.</summary>
    public static List<CardDefinition> CollectWithFallback(List<CardDefinition> candidates, CardRarity desiredRarity)
    {
        List<CardDefinition> bucket = OfRarity(candidates, desiredRarity);
        if (bucket.Count > 0)
        {
            return bucket;
        }

        // Graceful fallback downward: Heroic -> Rare -> Common -> any remaining.
        CardRarity fallback = desiredRarity == CardRarity.Heroic
            ? CardRarity.Rare
            : CardRarity.Common;
        bucket = OfRarity(candidates, fallback);
        return bucket.Count > 0 ? bucket : candidates;
    }

    public static List<CardDefinition> ExcludingType(List<CardDefinition> source, CardType excludedType) =>
        source.FindAll(card => card.Play.CardType != excludedType);

    public static bool AllOneType(List<CardDefinition> cards) =>
        cards.Count >= 2 && cards.TrueForAll(card => card.Play.CardType == cards[0].Play.CardType);

    private static List<CardDefinition> OfRarity(List<CardDefinition> candidates, CardRarity rarity) =>
        candidates.FindAll(card => card.Rarity == rarity);
}
