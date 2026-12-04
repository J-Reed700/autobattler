using System.Globalization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>What a card's or an offer's badge prints for its type, rarity or upgrade level.</summary>
public static class BadgeText
{
    /// <summary>The badge for <paramref name="value"/>: its name in capitals, e.g. "UNIT" or "RARE".</summary>
    public static string For<TValue>(TValue value)
        where TValue : struct, Enum => value.ToString().ToUpperInvariant();

    /// <summary>The badge for a card's rarity, e.g. "RARE"; null for a Starter card, which shows none.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rarity"/> is not a defined rarity.</exception>
    public static string? ForCardRarity(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => null,
        CardRarity.Common or CardRarity.Rare or CardRarity.Heroic => For(rarity),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a card rarity.")
    };

    /// <summary>The badge of a card offered already upgraded, e.g. "+1 UPGRADED".</summary>
    public static string ForUpgrade(int upgradeLevel) => string.Create(CultureInfo.InvariantCulture, $"+{upgradeLevel} UPGRADED");
}
