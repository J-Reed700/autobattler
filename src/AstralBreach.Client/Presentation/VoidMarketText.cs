using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>The Void Market's offers, restock and discount worded from the shop snapshot.</summary>
public static class VoidMarketText
{
    /// <summary>The restock button while there is no market to restock.</summary>
    public const string RestockUnavailable = "RESTOCK — N/A";

    /// <summary>The restock button at its price, e.g. "RESTOCK — 25 ◈".</summary>
    public static string Restock(int price) => $"RESTOCK — {SalvageAmountText.For(price)}";

    /// <summary>A schematic offer's Energy cost badge, e.g. "2 ⚡".</summary>
    public static string OfferCost(EnergyCostSnapshot cost) => $"{CardCostText.For(cost)} ⚡";

    /// <summary>An offer's price, e.g. "40 ◈", or "SOLD" once it's bought.</summary>
    public static string OfferPrice(int price, bool sold) => sold ? "SOLD" : SalvageAmountText.For(price);

    /// <summary>An offer's button: "SOLD" once it's bought, else "ACQUIRE" while the player can afford it, else "LOCKED".</summary>
    public static string BuyButton(bool sold, bool affordable)
    {
        if (sold)
        {
            return "SOLD";
        }

        return affordable ? "ACQUIRE" : "LOCKED";
    }

    /// <summary>
    /// The discount badge for the market's <paramref name="discount"/>, a share from 0 to 1 that all the run's relics
    /// give together, so it names none of them, e.g. "DISCOUNT -25%".
    /// </summary>
    public static string DiscountBadge(double discount) =>
        string.Create(CultureInfo.InvariantCulture, $"DISCOUNT -{Percent(discount)}%");

    /// <summary>
    /// The badge's tooltip for the market's <paramref name="discount"/>, e.g. "Your relics take 25% off all Void Market
    /// and Chassis Purge prices.".
    /// </summary>
    public static string DiscountTooltip(double discount) =>
        string.Create(CultureInfo.InvariantCulture, $"Your relics take {Percent(discount)}% off all Void Market and Chassis Purge prices.");

    private static int Percent(double discount) => (int)Math.Round(discount * 100, MidpointRounding.AwayFromZero);
}
