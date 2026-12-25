namespace AstralBreach.Domain.Content;

/// <summary>The one level a card can be upgraded to, and the single owner of upgrade-level validation and queries.</summary>
public static class CardUpgradeLevel
{
    /// <summary>The level of an upgraded card; an unupgraded card is at 0.</summary>
    public const int Upgraded = 1;

    /// <summary>Whether a card can be at <paramref name="upgradeLevel"/>: unupgraded (0) or <see cref="Upgraded"/>.</summary>
    public static bool IsUpgradeLevel(int upgradeLevel) => upgradeLevel is >= 0 and <= Upgraded;

    /// <summary>Throws if <paramref name="upgradeLevel"/> is not a valid card upgrade level.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgradeLevel"/> is neither 0 nor <see cref="Upgraded"/>.</exception>
    public static void Require(int upgradeLevel, string paramName)
    {
        if (!IsUpgradeLevel(upgradeLevel))
        {
            throw new ArgumentOutOfRangeException(
                paramName, upgradeLevel, $"A card is unupgraded (0) or upgraded ({Upgraded}).");
        }
    }

    /// <summary>Whether a card at <paramref name="upgradeLevel"/> can still take its upgrade to <see cref="Upgraded"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgradeLevel"/> is not a valid card upgrade level.</exception>
    public static bool CanBeUpgradedFrom(int upgradeLevel)
    {
        Require(upgradeLevel, nameof(upgradeLevel));
        return upgradeLevel < Upgraded;
    }

    /// <summary>Whether a card at <paramref name="upgradeLevel"/> has already taken its upgrade.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgradeLevel"/> is not a valid card upgrade level.</exception>
    public static bool IsUpgraded(int upgradeLevel) => !CanBeUpgradedFrom(upgradeLevel);
}
