using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The chance a card in a run comes upgraded, which grows with the act.</summary>
internal static class CardUpgradeOdds
{
    /// <summary>How far below a battle reward's chance a card on sale comes upgraded, once the acts' chances have grown apart.</summary>
    private const double ShopChanceBelowReward = 0.05;

    /// <summary>The last act in which a card on sale comes upgraded as often as a battle reward's.</summary>
    private const int LastActShopMatchesReward = 2;

    private const double EarlyRewardChance = 0.25;
    private const double LateRewardChance = 0.50;
    private const double MythicRewardChance = 0.75;
    private const double VoidRewardChance = 0.90;

    /// <summary>The chance a battle reward's card comes upgraded outside a sector that upgrades every one.</summary>
    public static double ForReward(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => EarlyRewardChance,
        3 => LateRewardChance,
        4 => MythicRewardChance,
        5 => VoidRewardChance,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no card upgrade odds.")
    };

    /// <summary>The chance a card on sale comes upgraded: a battle reward's in the first acts, then a little below it.</summary>
    public static double ForShop(int actNumber) => actNumber <= LastActShopMatchesReward
        ? ForReward(actNumber)
        : ForReward(actNumber) - ShopChanceBelowReward;

    /// <summary>
    /// Rolls the upgrade level of a card offered at <paramref name="chance"/> (0 to 1 inclusive): certain odds (0 or 1)
    /// return without drawing from <paramref name="rng"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="chance"/> is outside 0 to 1 or NaN.</exception>
    public static int RollLevel(double chance, DeterministicRng rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        if (double.IsNaN(chance) || chance is < 0.0 or > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(chance), chance, "A card upgrade chance must be between 0 and 1.");
        }

        bool upgraded = chance == 1.0 || (chance > 0.0 && rng.NextDouble() < chance);
        return upgraded ? CardUpgradeLevel.Upgraded : 0;
    }

    /// <summary>Rolls the upgrade level of a reward or shrine card offered in Act <paramref name="actNumber"/>.</summary>
    public static int RollForReward(int actNumber, DeterministicRng rng) => RollLevel(ForReward(actNumber), rng);

    /// <summary>Rolls the upgrade level of a Void Market card offered in Act <paramref name="actNumber"/>.</summary>
    public static int RollForShop(int actNumber, DeterministicRng rng) => RollLevel(ForShop(actNumber), rng);
}
