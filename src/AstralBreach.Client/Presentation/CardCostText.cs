using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// A card's Energy cost written the way every screen shows it: the Energy a fixed-cost card takes to play, or "X" for a
/// card that spends all the Energy, with the bonus an upgraded X-cost card adds shown as "X+1".
/// </summary>
public static class CardCostText
{
    /// <summary>The Energy cost of a card in the deck, on offer, or in the battle hand.</summary>
    public static string For(EnergyCostSnapshot cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        if (!cost.IsXCost)
        {
            return cost.EffectiveCost.ToString(CultureInfo.InvariantCulture);
        }

        return cost.XBonus > 0 ? string.Create(CultureInfo.InvariantCulture, $"X+{cost.XBonus}") : "X";
    }
}
