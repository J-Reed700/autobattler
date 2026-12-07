using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Words and star badges for a deck card's permanent starting deployment tier (Base ★, Veteran ★★, Apex ★★★).
/// </summary>
public static class CardStartingTierText
{
    public static string Stars(int tier) => PromotionTiers.StageOf(tier) switch
    {
        PromotionStage.Base => "★",
        PromotionStage.Veteran => "★★",
        PromotionStage.Apex => "★★★",
        PromotionStage.PastApex => "★★★★",
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown starting tier.")
    };

    /// <summary>Short star badge for promoted cards (<c>"★★"</c> or <c>"★★★"</c>); null for unpromoted Base cards.</summary>
    public static string? PromotedBadge(int startingTier) => PromotionTiers.StageOf(startingTier) switch
    {
        PromotionStage.Base => null,
        PromotionStage.Veteran => "★★",
        PromotionStage.Apex => "★★★",
        PromotionStage.PastApex => "★★★★",
        _ => throw new ArgumentOutOfRangeException(nameof(startingTier), startingTier, "Unknown starting tier.")
    };

    /// <summary>Named tier label, e.g. <c>"★★ Veteran"</c> or <c>"★★★ Apex"</c>.</summary>
    public static string NamedTier(int tier) => PromotionTiers.StageOf(tier) switch
    {
        PromotionStage.Base => "★ Base",
        PromotionStage.Veteran => "★★ Veteran",
        PromotionStage.Apex => "★★★ Apex",
        PromotionStage.PastApex => "★★★★ Mythic",
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown starting tier.")
    };

    /// <summary>Compact ascension jump badge, e.g. <c>"★ → ★★"</c> or <c>"★★ → ★★★"</c>.</summary>
    public static string Jump(int currentTier, int nextTier) => $"{Stars(currentTier)} → {Stars(nextTier)}";
}
