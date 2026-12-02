using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>Deck cards changed the way a golden scene's made state needs them.</summary>
internal static class RoomCards
{
    /// <summary><paramref name="card"/> bound to <paramref name="enchantment"/>, as the forge would leave it.</summary>
    public static RunCardSnapshot Enchanted(RunCardSnapshot card, CardEnchantmentDefinition enchantment)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card with { Loadout = card.Loadout with { Enchantment = enchantment } };
    }
}
