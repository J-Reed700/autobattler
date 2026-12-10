using System.Globalization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The words the board's overlay draws over its hexes: an enemy's predicted strike and a breach's badge.</summary>
public static class BoardOverlayText
{
    /// <summary>The badge shown beside a player unit's bars when incoming enemy damage is fatal.</summary>
    public const string Lethal = "LETHAL";

    /// <summary>The badge of a strike that deals <paramref name="damage"/>, e.g. "12 DMG".</summary>
    public static string ForStrike(int damage) => string.Create(CultureInfo.InvariantCulture, $"{damage} DMG");

    /// <summary>The badge of an ability that deals <paramref name="damage"/>, e.g. "CAST 12".</summary>
    public static string ForAbility(int damage) => string.Create(CultureInfo.InvariantCulture, $"CAST {damage}");

    /// <summary>The badge of an enemy intent with <paramref name="reason"/> dealing <paramref name="damage"/>.</summary>
    public static string ForIntent(TargetReason reason, int damage, bool willCastAbilitySoon)
    {
        if (reason == TargetReason.Role)
        {
            return willCastAbilitySoon ? ForAbility(damage) : ForStrike(damage);
        }

        string core = reason switch
        {
            TargetReason.Guarded => string.Create(CultureInfo.InvariantCulture, $"GUARD {damage}"),
            TargetReason.Taunted => string.Create(CultureInfo.InvariantCulture, $"TAUNT {damage}"),
            TargetReason.Threat => string.Create(CultureInfo.InvariantCulture, $"AGGRO {damage}"),
            TargetReason.CommanderHunt => string.Create(CultureInfo.InvariantCulture, $"HUNT {damage}"),
            TargetReason.CommanderDefense => string.Create(CultureInfo.InvariantCulture, $"DEFEND {damage}"),
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason."),
        };
        return willCastAbilitySoon ? $"CAST · {core}" : core;
    }

    /// <summary>The badge of a breach that opens at pulse <paramref name="spawnPulse"/>, e.g. "BREACH P2".</summary>
    public static string ForBreach(int spawnPulse) => string.Create(CultureInfo.InvariantCulture, $"BREACH P{spawnPulse}");
}
