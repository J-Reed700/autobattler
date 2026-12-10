namespace AstralBreach.Domain.Content;

/// <summary>
/// The faction tags the rules know by name. A card, relic or commander names its faction by tag, and each is
/// built with its tag: neutral is a tag like any other, never what a missing one means.
/// </summary>
public static class FactionTags
{
    /// <summary>The tag of a card or relic that belongs to no faction, which fits every commander's run.</summary>
    public const string Neutral = "neutral";

    /// <summary>Whether <paramref name="factionTag"/> is the neutral tag, in any letter case.</summary>
    public static bool IsNeutral(string factionTag) => string.Equals(factionTag, Neutral, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Whether content tagged <paramref name="contentFactionTag"/> fits a commander of
    /// <paramref name="commanderFactionTag"/>: matching faction (in any letter case) or neutral.
    /// </summary>
    public static bool FitsCommander(string contentFactionTag, string commanderFactionTag) =>
        string.Equals(contentFactionTag, commanderFactionTag, StringComparison.OrdinalIgnoreCase)
        || IsNeutral(contentFactionTag);
}
