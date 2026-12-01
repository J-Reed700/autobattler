using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The unit inspector's words that units and cards share: its empty state, its badges' tooltips, its section headings,
/// and the cards of the augments and items a unit or card carries.
/// </summary>
public static class DossierText
{
    /// <summary>The title of the inspector while nothing is hovered.</summary>
    public const string PlaceholderTitle = "TACTICAL DOSSIER";

    /// <summary>The hint under the title while nothing is hovered.</summary>
    public const string PlaceholderHint =
        "Hover any unit on the hex battlefield or card in hand to inspect combat telemetry and keywords.";

    /// <summary>The heading over the items a unit or card carries.</summary>
    public const string GearHeader = "CYBERNETIC GEAR";

    /// <summary>The heading over the keywords a card's text names.</summary>
    public const string KeywordsHeader = "CODEX KEYWORDS";

    /// <summary>The tooltip of a badge that opens <paramref name="entry"/> in the Codex, naming the entry when there is one.</summary>
    public static string CodexTooltip(GlossaryEntry? entry) =>
        entry is not null ? $"{entry.Title} — Click to open Codex" : "Click to open Codex";

    /// <summary>The badge naming an augment's armament slot, <paramref name="slot"/>, e.g. "[WEAPON]".</summary>
    public static string SlotBadge(string slot) => $"[{slot}]";

    /// <summary>The title of an item's card: its <paramref name="name"/> and <paramref name="rarity"/>, e.g. "Servo Gauntlet · RARE".</summary>
    public static string Gear(string name, ItemRarity rarity) => $"{name} · {BadgeText.For(rarity)}";
}
