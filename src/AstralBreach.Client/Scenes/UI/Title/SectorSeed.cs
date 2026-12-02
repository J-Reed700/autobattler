using System.Globalization;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The sector seed a run embarks with: a positive number typed into the seed field is the seed itself, any other text
/// is hashed into one, and a blank field embarks with the seed the title offers.
/// </summary>
internal static class SectorSeed
{
    /// <summary>The longest text the seed field takes.</summary>
    public const int MaxLength = 24;

    // RANDOMIZE rolls a seed of six to nine digits.
    private const long SmallestRoll = 100000;
    private const long RollCeiling = 999999999;

    /// <summary>The seed <paramref name="text"/> embarks with, trimmed; <paramref name="offered"/> when it is blank.</summary>
    public static ulong Parse(string? text, ulong offered)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return offered;
        }

        string trimmed = text.Trim();
        if (ulong.TryParse(trimmed, out ulong numericSeed) && numericSeed > 0)
        {
            return numericSeed;
        }

        // Deterministic FNV-1a 64-bit hash for text seeds.
        ulong hash = 14695981039346656037UL;
        foreach (char c in trimmed)
        {
            hash ^= c;
            hash *= 1099511628211UL;
        }

        return hash == 0 ? 1UL : hash;
    }

    /// <summary>A seed for RANDOMIZE to offer, drawn from <paramref name="random"/>.</summary>
    public static ulong Roll(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return (ulong)random.NextInt64(SmallestRoll, RollCeiling);
    }

    /// <summary>How the seed field shows <paramref name="seed"/>.</summary>
    public static string Text(ulong seed) => seed.ToString(CultureInfo.InvariantCulture);
}
