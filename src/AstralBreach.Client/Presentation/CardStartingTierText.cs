using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Words and star badges for a deck card's permanent starting deployment tier, built on <see cref="PromotionStageText"/>.</summary>
public static class CardStartingTierText
{
    // The star badge of a promoted card; null for an unpromoted Base card.
    private static string? PromotedBadge(int startingTier) => PromotionTiers.IsPromoted(startingTier) ? PromotionStageText.Stars(startingTier) : null;

    /// <summary><paramref name="tag"/> followed by the star badge of <paramref name="startingTier"/> when the card is promoted.</summary>
    public static string WithBadge(string tag, int startingTier) =>
        PromotedBadge(startingTier) is { } stars ? $"{tag} · {stars}" : tag;

    /// <summary>Compact ascension jump badge, e.g. <c>"★ → ★★"</c> or <c>"★★ → ★★★"</c>.</summary>
    public static string Jump(int currentTier, int nextTier) => $"{PromotionStageText.Stars(currentTier)} → {PromotionStageText.Stars(nextTier)}";
}
