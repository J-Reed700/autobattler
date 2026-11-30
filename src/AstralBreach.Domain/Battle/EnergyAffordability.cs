using AstralBreach.Domain.Deck;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// What the player's Energy pays for and how much of it they read, decided once for card play, the aggregate's
/// spending and the battle snapshot.
/// Real-time regeneration makes Energy fractional, so a sum that should be whole can fall a rounding error short of
/// it; a sliver of slack keeps that from refusing a cost the player can pay.
/// </summary>
public static class EnergyAffordability
{
    private const double RoundingSlack = 1e-9;

    /// <summary>Whether <paramref name="energy"/> pays <paramref name="cost"/>.</summary>
    public static bool Covers(double energy, int cost) => energy + RoundingSlack >= cost;

    /// <summary>The whole Energy in <paramref name="energy"/>, which is what an X-cost card spends.</summary>
    public static int WholeEnergy(double energy) => (int)Math.Floor(energy + RoundingSlack);

    /// <summary>
    /// <paramref name="energy"/> as the player reads it, floored to tenths with the slack <see cref="WholeEnergy"/>
    /// allows: it never shows a whole Energy the player can't spend, nor hides one they can.
    /// </summary>
    public static double ShownInTenths(double energy) => Math.Floor((energy + RoundingSlack) * 10) / 10;

    /// <summary>
    /// Whether <paramref name="energy"/> pays for playing <paramref name="card"/>: an X-cost card needs an X above
    /// zero, any other card its effective cost.
    /// </summary>
    public static bool CanPayFor(double energy, CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.IsXCost ? XValue(energy, card) > 0 : Covers(energy, card.EffectiveCost);
    }

    /// <summary>The Energy playing <paramref name="card"/> spends: all the whole Energy for an X-cost card, else its effective cost.</summary>
    public static int CostToPlay(double energy, CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.IsXCost ? WholeEnergy(energy) : card.EffectiveCost;
    }

    /// <summary>
    /// The X an X-cost card is cast with: the whole Energy it spends plus its <see cref="CardInstance.XBonus"/>. Other
    /// cards have none.
    /// </summary>
    public static int XValue(double energy, CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.IsXCost ? WholeEnergy(energy) + card.XBonus : 0;
    }
}
