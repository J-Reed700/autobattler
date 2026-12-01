using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

/// <summary>What a card the dossier is shown for carries, beyond what the hand's test cards set.</summary>
internal static class DossierCards
{
    /// <summary><paramref name="card"/> deploying the unit <paramref name="unitDefId"/>.</summary>
    public static CardSnapshot Deploying(this CardSnapshot card, string unitDefId) =>
        card with { Payload = card.Payload with { DeployUnitDefId = new UnitDefId(unitDefId) } };

    /// <summary><paramref name="card"/> enchanted with the enchantment <paramref name="enchantmentId"/>, named <paramref name="name"/>.</summary>
    public static CardSnapshot EnchantedWith(this CardSnapshot card, string enchantmentId, string name) =>
        card with { Loadout = card.Loadout with { EnchantmentId = new EnchantmentDefId(enchantmentId), EnchantmentName = name } };

    /// <summary><paramref name="card"/> with the items <paramref name="itemIds"/> equipped.</summary>
    public static CardSnapshot Equipped(this CardSnapshot card, params string[] itemIds) =>
        card with { Loadout = card.Loadout with { EquippedItemIds = [.. itemIds.Select(id => new ItemDefId(id))] } };
}
