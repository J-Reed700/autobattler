namespace AstralBreach.Domain.Primitives;

/// <summary>What a promotion stage means, answered once so no caller compares stages by their order.</summary>
public static class PromotionStages
{
    /// <summary>Whether a unit at <paramref name="stage"/> has been promoted at least once.</summary>
    public static bool IsPromoted(this PromotionStage stage) => stage switch
    {
        PromotionStage.Base => false,
        PromotionStage.Veteran or PromotionStage.Apex or PromotionStage.PastApex => true,
        _ => throw Unknown(stage)
    };

    /// <summary>Whether a unit at <paramref name="stage"/> has unlocked the apex bonus and augment.</summary>
    public static bool HasReachedApex(this PromotionStage stage) => stage switch
    {
        PromotionStage.Base or PromotionStage.Veteran => false,
        PromotionStage.Apex or PromotionStage.PastApex => true,
        _ => throw Unknown(stage)
    };

    /// <summary>The stars a unit at <paramref name="stage"/> shows: its tier, up to the first tier past Apex.</summary>
    public static int Stars(this PromotionStage stage) => stage switch
    {
        PromotionStage.Base => PromotionTiers.Base,
        PromotionStage.Veteran => PromotionTiers.Veteran,
        PromotionStage.Apex => PromotionTiers.Apex,
        PromotionStage.PastApex => PromotionTiers.PastApex,
        _ => throw Unknown(stage)
    };

    /// <summary>The stage further along the promotion path, <paramref name="first"/> when they are the same.</summary>
    public static PromotionStage Furthest(PromotionStage first, PromotionStage second) => first.Stars() >= second.Stars() ? first : second;

    /// <summary>The stage one promotion past <paramref name="stage"/>, held at Apex.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stage"/> is already past Apex, beyond the hold.</exception>
    public static PromotionStage PromotedOnceUpToApex(this PromotionStage stage) => stage switch
    {
        PromotionStage.Base => PromotionStage.Veteran,
        PromotionStage.Veteran or PromotionStage.Apex => PromotionStage.Apex,
        PromotionStage.PastApex => throw new ArgumentOutOfRangeException(nameof(stage), stage, "A stage past Apex is beyond the hold at Apex."),
        _ => throw Unknown(stage)
    };

    private static ArgumentOutOfRangeException Unknown(PromotionStage stage) =>
        new(nameof(stage), stage, "The promotion stage has no rule here.");
}
