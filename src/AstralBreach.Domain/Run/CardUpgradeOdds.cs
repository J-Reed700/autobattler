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
}
