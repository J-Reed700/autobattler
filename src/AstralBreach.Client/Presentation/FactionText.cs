using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>What every screen calls a faction: one full name, shown on its badges and in their tooltips alike.</summary>
public static class FactionText
{
    /// <summary>The full name of the faction tagged <paramref name="factionTag"/>, e.g. "ABYSSAL VERDANCE".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The tag names no faction.</exception>
    public static string FullName(string factionTag)
    {
        ArgumentNullException.ThrowIfNull(factionTag);
        return factionTag.ToLowerInvariant() switch
        {
            FactionTags.Neutral => "NEUTRAL",
            "aegis" => "AEGIS DIRECTORATE",
            "ossuary" => "ABYSSAL VERDANCE",
            "chrono" => "CHRONO-SYNDICATE",
            "forge" => "STARFORGED CITADEL",
            "eclipse" => "TWIN ECLIPSE",
            "kinetic" => "KINETIC VANGUARD",
            _ => throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Not a faction tag.")
        };
    }
}
