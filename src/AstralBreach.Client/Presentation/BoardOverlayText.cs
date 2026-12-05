using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>The words the board's overlay draws over its hexes: an enemy's predicted strike and a breach's badge.</summary>
public static class BoardOverlayText
{
    /// <summary>The badge of a strike that deals <paramref name="damage"/>, e.g. "12 DMG".</summary>
    public static string ForStrike(int damage) => string.Create(CultureInfo.InvariantCulture, $"{damage} DMG");

    /// <summary>The badge of an ability that deals <paramref name="damage"/>, e.g. "★ 12".</summary>
    public static string ForAbility(int damage) => string.Create(CultureInfo.InvariantCulture, $"★ {damage}");

    /// <summary>The badge of a breach that opens at pulse <paramref name="spawnPulse"/>, e.g. "BREACH P2".</summary>
    public static string ForBreach(int spawnPulse) => string.Create(CultureInfo.InvariantCulture, $"BREACH P{spawnPulse}");
}
