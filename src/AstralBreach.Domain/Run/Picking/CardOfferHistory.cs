using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// What the run remembers of the cards it has offered: the rare pity, which raises the odds of a heroic card with each
/// battle reward card that wasn't one, and the latest cards offered, which later offers weigh down so they don't repeat.
/// </summary>
public sealed record CardOfferHistory(int RarePityOffset, ImmutableArray<CardDefId> RecentlyOffered)
{
    public const int InitialRarePityOffset = -5;
    public const int MaxRarePityOffset = 40;
    public const int MaxRecentlyOffered = 18;
    private const int PityRiseWithoutHeroic = 2;

    /// <summary>A new run's history: nothing offered yet, and the pity at its reset value.</summary>
    public static CardOfferHistory Fresh { get; } = new(InitialRarePityOffset, []);

    public bool WasRecentlyOffered(CardDefId cardId) => RecentlyOffered.Contains(cardId);

    public CardOfferHistory WithPityReset() => this with { RarePityOffset = InitialRarePityOffset };

    /// <summary>A heroic reward card resets the pity; any other raises it, up to its cap.</summary>
    public CardOfferHistory AfterRewardCard(CardRarity rarity) => rarity == CardRarity.Heroic
        ? WithPityReset()
        : this with { RarePityOffset = Math.Min(MaxRarePityOffset, RarePityOffset + PityRiseWithoutHeroic) };

    /// <summary>A card offered again moves to the end, and only the latest <see cref="MaxRecentlyOffered"/> are kept.</summary>
    public CardOfferHistory Recording(IEnumerable<CardDefId> offeredIds)
    {
        var recent = new List<CardDefId>(RecentlyOffered);
        foreach (CardDefId cardId in offeredIds)
        {
            recent.Remove(cardId);
            recent.Add(cardId);
        }

        if (recent.Count > MaxRecentlyOffered)
        {
            recent.RemoveRange(0, recent.Count - MaxRecentlyOffered);
        }

        return this with { RecentlyOffered = [.. recent] };
    }
}
