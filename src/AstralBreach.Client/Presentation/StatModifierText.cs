using System.Globalization;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Formats <see cref="StatModifier"/> bonuses into compact uppercase stat tokens for items and augments.
/// </summary>
internal static class StatModifierText
{
    internal const double NegligibleBonus = 1e-6;

    /// <summary>Appends non-zero base combat stats from <paramref name="bonuses"/> in dossier order.</summary>
    public static void AppendCore(List<string> parts, StatModifier bonuses)
    {
        ArgumentNullException.ThrowIfNull(parts);
        AddInt(parts, bonuses.MaxHp, "HP");
        AddInt(parts, bonuses.Attack, "ATK");
        AddInt(parts, bonuses.Flux, "FLX");
        AddInt(parts, bonuses.Armor, "ARM");
    }

    /// <summary>Appends non-zero secondary combat stats from <paramref name="bonuses"/> in dossier order.</summary>
    public static void AppendSecondary(List<string> parts, StatModifier bonuses)
    {
        ArgumentNullException.ThrowIfNull(parts);
        AddDecimal(parts, bonuses.Haste, "HST");
        AddPercent(parts, bonuses.CritChance, "CRIT");
        AddPercent(parts, bonuses.Leech, "LEECH");
        AddDecimal(parts, bonuses.ManaRegen, "MANA/s");
        AddInt(parts, bonuses.Range, "RNG");
    }

    public static void AddInt(List<string> parts, int value, string suffix)
    {
        if (value != 0)
        {
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{(value > 0 ? "+" : string.Empty)}{value} {suffix}"));
        }
    }

    public static void AddDecimal(List<string> parts, double value, string suffix)
    {
        if (Math.Abs(value) > NegligibleBonus)
        {
            string sign = value > 0 ? "+" : string.Empty;
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{sign}{value.ToString("0.##", CultureInfo.InvariantCulture)} {suffix}"));
        }
    }

    public static void AddPercent(List<string> parts, double fraction, string suffix, bool signed = true)
    {
        if (Math.Abs(fraction) > NegligibleBonus)
        {
            int pct = (int)Math.Round(fraction * 100.0);
            string sign = signed && pct > 0 ? "+" : string.Empty;
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{sign}{pct}% {suffix}"));
        }
    }
}
