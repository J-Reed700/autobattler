using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The chance a drafted or sold Unit card arrives already promoted to Veteran (★★), scaling with the act so late-game
/// drafts keep pace with Veteran and Apex enemy squads.
/// </summary>
internal static class CardStartingTierOdds
{
    private const double Act2RewardChance = 0.12;
    private const double Act3RewardChance = 0.25;
    private const double Act4RewardChance = 0.45;
    private const double Act2ShopChance = 0.10;
    private const double Act3ShopChance = 0.20;
    private const double Act4ShopChance = 0.35;

    public static double ForReward(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => Act2RewardChance,
        3 => Act3RewardChance,
        4 => Act4RewardChance,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no starting tier odds.")
    };

    public static double ForShop(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => Act2ShopChance,
        3 => Act3ShopChance,
        4 => Act4ShopChance,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no shop starting tier odds.")
    };

    public static int RollForUnit(bool canAscend, double veteranChance, DeterministicRng rng) =>
        canAscend && veteranChance > 0.0 && rng.NextDouble() < veteranChance
            ? PromotionTiers.Veteran
            : PromotionTiers.Base;
}
