using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The chance a drafted or sold Unit card arrives already promoted to Veteran, scaling with the act so late-game
/// drafts keep pace with Veteran and Apex enemy squads.
/// </summary>
public static class CardStartingTierOdds
{
    private const double Act2RewardChance = 0.12;
    private const double Act3RewardChance = 0.25;
    private const double Act4RewardChance = 0.45;
    private const double Act5RewardChance = 0.65;
    private const double Act2ShopChance = 0.10;
    private const double Act3ShopChance = 0.20;
    private const double Act4ShopChance = 0.35;
    private const double Act5ShopChance = 0.50;

    /// <summary>The chance a battle reward's Unit card arrives promoted in Act <paramref name="actNumber"/>.</summary>
    private static double ForReward(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => Act2RewardChance,
        3 => Act3RewardChance,
        4 => Act4RewardChance,
        5 => Act5RewardChance,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no starting tier odds.")
    };

    /// <summary>The chance a Void Market's Unit card is on sale promoted in Act <paramref name="actNumber"/>.</summary>
    private static double ForShop(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => Act2ShopChance,
        3 => Act3ShopChance,
        4 => Act4ShopChance,
        5 => Act5ShopChance,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no shop starting tier odds.")
    };

    /// <summary>
    /// The starting tier <paramref name="card"/> arrives at: Veteran with <paramref name="veteranChance"/> when the card
    /// can ascend, else Base. A card that cannot ascend, or a zero chance, draws nothing from <paramref name="rng"/>.
    /// </summary>
    private static int RollFor(CardDefinition card, double veteranChance, DeterministicRng rng) =>
        card.CanAscend && veteranChance > 0.0 && rng.NextDouble() < veteranChance
            ? PromotionTiers.Veteran
            : PromotionTiers.Base;

    /// <summary>The starting tier a battle reward's <paramref name="card"/> drops at in Act <paramref name="actNumber"/>.</summary>
    public static int RollForReward(CardDefinition card, int actNumber, DeterministicRng rng) =>
        RollFor(card, ForReward(actNumber), rng);

    /// <summary>The starting tier a Void Market's <paramref name="card"/> is on sale at in Act <paramref name="actNumber"/>.</summary>
    public static int RollForShop(CardDefinition card, int actNumber, DeterministicRng rng) =>
        RollFor(card, ForShop(actNumber), rng);
}
