using AstralBreach.Domain.Content;
namespace AstralBreach.Client.Presentation;

/// <summary>
/// Resolves cohesive PixelForge artwork for cards, gear and relics so each mechanical family
/// displays a fitting 2.5D diorama alongside unit portraits.
/// </summary>
public static class CardArtResolver
{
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

    public static string ResolveAugmentKey(ArmamentSlot? augmentSlot, string? textFallback = null)
    {
        switch (augmentSlot)
        {
            case ArmamentSlot.Armor:
                return "card_art_augment_armor";
            case ArmamentSlot.Aura:
                return "card_art_augment_aura";
            case ArmamentSlot.Weapon:
                return "card_art_augment_weapon";
            case ArmamentSlot.Augment:
            case null:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(augmentSlot), augmentSlot, "The slot has no art.");
        }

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

    public static string ResolveSpoilKey(SpoilKind kind, string? title, string? description) => kind switch
    {
        SpoilKind.Relic => ResolveRelicKey(title, description),
        SpoilKind.Gear => ResolveGearKey(title, description),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported spoil kind.")
    };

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
