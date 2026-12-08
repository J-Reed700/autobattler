using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The stars and names a promotion stage is shown by, for a deck card's starting tier and a unit's tier in battle alike.
/// The stars come from the stage's own figure, so no table here restates how many a stage shows.
/// </summary>
public static class PromotionStageText
{
    private const char Star = '★';

    /// <summary>The stars a unit or card at <paramref name="stage"/> shows.</summary>
    public static string Stars(PromotionStage stage) => new(Star, stage.Stars());

    /// <summary>The stars a unit or card at <paramref name="tier"/> shows.</summary>
    public static string Stars(int tier) => Stars(PromotionTiers.StageOf(tier));

    /// <summary>The stars and name of <paramref name="stage"/>, e.g. <c>"★★ Veteran"</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stage"/> is past Apex, which no stage name covers.</exception>
    public static string Named(PromotionStage stage)
    {
        string name = stage switch
        {
            PromotionStage.Base => "Base",
            PromotionStage.Veteran => "Veteran",
            PromotionStage.Apex => "Apex",
            PromotionStage.PastApex => throw new ArgumentOutOfRangeException(nameof(stage), stage, "No stage name covers the tiers past Apex."),
            _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Unknown promotion stage.")
        };
        return $"{Stars(stage)} {name}";
    }

    /// <summary>The stars and name of the stage <paramref name="tier"/> stands at.</summary>
    public static string Named(int tier) => Named(PromotionTiers.StageOf(tier));
}
