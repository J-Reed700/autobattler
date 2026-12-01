using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// A Forge Enchantment's name marked with the enchantment glyph, as a deck card's badge and the forge's list of
/// enchantments show it.
/// </summary>
public static class EnchantmentBadgeText
{
    /// <summary>The marked name, e.g. "✦ Bastion".</summary>
    public static string For(string enchantmentName) => $"✦ {enchantmentName}";

    /// <summary>The marked name of the enchantment <paramref name="card"/> carries, or null when it carries none.</summary>
    public static string? ForCard(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return string.IsNullOrEmpty(card.Loadout.Enchantment?.Name) ? null : For(card.Loadout.Enchantment.Name);
    }
}
