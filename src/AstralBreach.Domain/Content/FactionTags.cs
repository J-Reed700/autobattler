using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Rules for how <see cref="FactionTag"/> values match commanders: neutral content fits every commander's run.
/// </summary>
public static class FactionTags
{
    /// <summary>The tag of a card or relic that belongs to no faction, which fits every commander's run.</summary>
    public const FactionTag Neutral = FactionTag.Neutral;

    /// <summary>Whether <paramref name="factionTag"/> is <see cref="FactionTag.Neutral"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="factionTag"/> is undefined.</exception>
    public static bool IsNeutral(FactionTag factionTag) => factionTag switch
    {
        FactionTag.Neutral => true,
        FactionTag.Aegis or FactionTag.Ossuary or FactionTag.Chrono or FactionTag.Forge or FactionTag.Eclipse or FactionTag.Kinetic => false,
        _ => throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Undefined faction tag.")
    };

    /// <summary>
    /// Whether content tagged <paramref name="contentFactionTag"/> fits a commander of
    /// <paramref name="commanderFactionTag"/>: matching faction or neutral.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Either faction tag is undefined.</exception>
    public static bool FitsCommander(FactionTag contentFactionTag, FactionTag commanderFactionTag)
    {
        _ = IsNeutral(commanderFactionTag);
        return IsNeutral(contentFactionTag) || contentFactionTag == commanderFactionTag;
    }
}
