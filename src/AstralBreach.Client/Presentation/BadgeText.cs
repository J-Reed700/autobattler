using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>What a card's or an offer's badge prints for its type, rarity, faction or upgrade level.</summary>
public static class BadgeText
{
    /// <summary>The badge for <paramref name="value"/>: its name in capitals, e.g. "UNIT" or "RARE".</summary>
    public static string For<TValue>(TValue value)
        where TValue : struct, Enum => value.ToString().ToUpperInvariant();

    /// <summary>The badge for a card's faction tag, e.g. "AEGIS".</summary>
    public static string ForFaction(string factionTag)
    {
        ArgumentNullException.ThrowIfNull(factionTag);
        return factionTag.ToUpperInvariant();
    }

    /// <summary>The badge of a card offered already upgraded, e.g. "+1 UPGRADED".</summary>
    public static string ForUpgrade(int upgradeLevel) => string.Create(CultureInfo.InvariantCulture, $"+{upgradeLevel} UPGRADED");
}
