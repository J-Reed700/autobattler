using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>What every screen calls a faction: one full name, shown on its badges and in their tooltips alike.</summary>
public static class FactionText
{
    /// <summary>The full name of the faction tagged <paramref name="factionTag"/>, e.g. "ABYSSAL VERDANCE".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The tag names no faction.</exception>
    public static string FullName(FactionTag factionTag) => factionTag switch
    {
        FactionTag.Neutral => "NEUTRAL",
        FactionTag.Aegis => "AEGIS DIRECTORATE",
        FactionTag.Ossuary => "ABYSSAL VERDANCE",
        FactionTag.Chrono => "CHRONO-SYNDICATE",
        FactionTag.Forge => "STARFORGED CITADEL",
        FactionTag.Eclipse => "TWIN ECLIPSE",
        FactionTag.Kinetic => "KINETIC VANGUARD",
        _ => throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Not a faction tag.")
    };
}
