using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Resolves cohesive PixelForge artwork for cards, gear and relics so each mechanical family
/// displays a fitting 2.5D diorama alongside unit portraits.
/// </summary>
public static class CardArtResolver
{
    public static Texture2D? ResolveCardArtwork(
        CardType cardType,
        UnitDefId? deployUnitDefId,
        string? augmentSlotCategory = null,
        string? cardName = null,
        string? description = null)
    {
        if (deployUnitDefId.HasValue)
        {
            Texture2D? unitTex = ArtRegistry.GetUnitPortrait(deployUnitDefId.Value);
            if (unitTex is not null)
            {
                return unitTex;
            }
        }

        string text = $"{cardName} {description}";
        return cardType switch
        {
            CardType.Augment => ArtRegistry.GetCardArt(ResolveAugmentKey(augmentSlotCategory, text)),
            CardType.Order => ArtRegistry.GetCardArt(ResolveOrderKey(cardName, description)),
            _ => ArtRegistry.GetCardArt("card_art_relic_cache"),
        };
    }

    public static string ResolveOrderKey(string? cardName, string? description)
    {
        string text = $"{cardName} {description}";
        if (ContainsAny(text, "blight", "spore", "brood", "miasma", "plague", "siphon", "sacrifice"))
            return "card_art_order_blight";
        if (ContainsAny(text, "stasis", "chrono", "time", "temporal", "paradox", "timestream"))
            return "card_art_order_chrono";
        if (ContainsAny(text, "shift", "teleport", "blink", "dash", "step", "thruster"))
            return "card_art_order_shift";
        if (ContainsAny(text, "lance", "beam", "salvo", "orbital", "nova", "cataclysm", "barrage"))
            return "card_art_order_salvo";
        if (ContainsAny(text, "shield", "armor", "dome", "bastion", "aegis", "barrier", "repair"))
            return "card_art_order_shield";
        if (ContainsAny(text, "damage", "burn", "bleed", "strike", "detonate", "cleave", "slam", "execute", "toll"))
            return "card_art_order_strike";
        return "card_art_order_tactical";
    }

    public static string ResolveAugmentKey(string? augmentSlotCategory, string? textFallback = null)
    {
        string normalized = (augmentSlotCategory ?? string.Empty).Trim().ToLowerInvariant();
        if (normalized == "armor") return "card_art_augment_armor";
        if (normalized == "aura") return "card_art_augment_aura";
        if (normalized == "weapon") return "card_art_augment_weapon";

        if (!string.IsNullOrWhiteSpace(textFallback))
        {
            if (ContainsAny(textFallback, "weapon", "halberd", "blade", "cannon", "lance", "spear", "rifle", "edge", "mandible", "pike"))
                return "card_art_augment_weapon";
            if (ContainsAny(textFallback, "flux", "mana", "energy", "capacitor", "reactor", "conduit", "battery", "overclock"))
                return "card_art_augment_flux";
            if (ContainsAny(textFallback, "armor", "plating", "shield", "bulwark", "carapace", "thruster", "harness"))
                return "card_art_augment_armor";
            if (ContainsAny(textFallback, "aura", "field", "regen", "halo", "beacon", "prism", "gyro", "standard", "bloom"))
                return "card_art_augment_aura";
        }

        return "card_art_augment_weapon";
    }

    public static string ResolveGearKey(string? name, string? description) =>
        ResolveAugmentKey(null, $"{name} {description}");

    public static string ResolveSpoilKey(string eyebrow, string? title, string? description) =>
        eyebrow.Contains("RELIC", StringComparison.OrdinalIgnoreCase)
            ? ResolveRelicKey(title, description)
            : ResolveGearKey(title, description);

    public static string ResolveRelicKey(string? name, string? description)
    {
        string text = $"{name} {description}";
        if (ContainsAny(text, "chrono", "compass", "orrery", "astrolabe", "pendulum", "lens", "time", "temporal", "paradox"))
            return "card_art_relic_chrono";
        if (ContainsAny(text, "reactor", "core", "matrix", "battery", "anvil", "furnace", "vat", "med-pod", "star"))
            return "card_art_relic_reactor";
        if (ContainsAny(text, "kill-switch", "blade", "tongs", "chalice", "sigil", "fang", "thruster", "crest", "blight", "catalyst"))
            return "card_art_relic_sigil";
        return "card_art_relic_cache";
    }

    private static bool ContainsAny(string haystack, params string[] needles)
    {
        for (int i = 0; i < needles.Length; i++)
        {
            if (haystack.Contains(needles[i], StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
