namespace AstralBreach.Domain.Content;

/// <summary>What a card costs to play, as printed: its Energy, unless it spends all there is, and its Ember.</summary>
/// <param name="Energy">The Energy the card costs before upgrades; unused by an X-cost card.</param>
/// <param name="IsXCost">Whether the card spends all the Energy there is, which sets its X.</param>
/// <param name="Ember">The Ember the card costs.</param>
public sealed record CardCost(int Energy, bool IsXCost = false, int Ember = 0)
{
    /// <summary>
    /// The Energy the card costs after <paramref name="upgrades"/> upgrades: each takes one off its cost, never below
    /// zero. An X-cost card costs no fixed Energy.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgrades"/> is not a valid card upgrade level.</exception>
    public int EnergyAfter(int upgrades)
    {
        CardUpgradeLevel.Require(upgrades, nameof(upgrades));
        return IsXCost ? 0 : Math.Max(0, Energy - upgrades);
    }

    /// <summary>What an X-cost card adds to the X it is cast with after <paramref name="upgrades"/> upgrades: one each. Other cards have no X.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="upgrades"/> is not a valid card upgrade level.</exception>
    public int XBonusAfter(int upgrades)
    {
        CardUpgradeLevel.Require(upgrades, nameof(upgrades));
        return IsXCost ? upgrades : 0;
    }
}
