using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The chance a drafted or sold Unit card arrives already promoted to Veteran or Apex, scaling with the act so
/// late-game drafts keep pace with Veteran and Apex enemy squads.
/// </summary>
public static class CardStartingTierOdds
{
    private const double Act2RewardPromotedChance = 0.20;
    private const double Act3RewardPromotedChance = 0.30;
    private const double Act4RewardPromotedChance = 0.45;
    private const double Act5RewardPromotedChance = 0.65;
    private const double Act4RewardApexChance = 0.10;
    private const double Act5RewardApexChance = 0.20;

    private const double Act2ShopPromotedChance = 0.16;
    private const double Act3ShopPromotedChance = 0.24;
    private const double Act4ShopPromotedChance = 0.35;
    private const double Act5ShopPromotedChance = 0.50;
    private const double Act4ShopApexChance = 0.08;
    private const double Act5ShopApexChance = 0.15;

    /// <summary>The chances a battle reward's Unit card arrives promoted or Apex in Act <paramref name="actNumber"/>.</summary>
    private static (double Promoted, double Apex) ForReward(int actNumber) => actNumber switch
    {
        1 => (0.0, 0.0),
        2 => (Act2RewardPromotedChance, 0.0),
        3 => (Act3RewardPromotedChance, 0.0),
        4 => (Act4RewardPromotedChance, Act4RewardApexChance),
        5 => (Act5RewardPromotedChance, Act5RewardApexChance),
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no starting tier odds.")
    };

    /// <summary>The chances a Void Market's Unit card is on sale promoted or Apex in Act <paramref name="actNumber"/>.</summary>
    private static (double Promoted, double Apex) ForShop(int actNumber) => actNumber switch
    {
        1 => (0.0, 0.0),
        2 => (Act2ShopPromotedChance, 0.0),
        3 => (Act3ShopPromotedChance, 0.0),
        4 => (Act4ShopPromotedChance, Act4ShopApexChance),
        5 => (Act5ShopPromotedChance, Act5ShopApexChance),
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no shop starting tier odds.")
    };

    /// <summary>
    /// The starting tier <paramref name="card"/> arrives at: Apex with <c>odds.Apex</c>, Veteran with the remainder
    /// of <c>odds.Promoted</c>, else Base. A card that cannot ascend, or zero odds, draws nothing from <paramref name="rng"/>.
    /// </summary>
    private static int RollFor(CardDefinition card, (double Promoted, double Apex) odds, DeterministicRng rng)
    {
        if (!card.CanAscend || odds.Promoted <= 0.0)
        {
            return PromotionTiers.Base;
        }

        double roll = rng.NextDouble();
        return roll < odds.Apex ? PromotionTiers.Apex
            : roll < odds.Promoted ? PromotionTiers.Veteran
            : PromotionTiers.Base;
    }

    /// <summary>The starting tier a battle reward's <paramref name="card"/> drops at in Act <paramref name="actNumber"/>.</summary>
    public static int RollForReward(CardDefinition card, int actNumber, DeterministicRng rng) =>
        RollFor(card, ForReward(actNumber), rng);

    /// <summary>The starting tier a Void Market's <paramref name="card"/> is on sale at in Act <paramref name="actNumber"/>.</summary>
    public static int RollForShop(CardDefinition card, int actNumber, DeterministicRng rng) =>
        RollFor(card, ForShop(actNumber), rng);
}
