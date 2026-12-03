using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the gear a deck card or the commander carries, and the armed module's offer of a free slot to it.</summary>
internal static class GearMapper
{
    /// <summary>
    /// <paramref name="card"/>'s gear slots under <paramref name="header"/>: the items it carries, and the armed module,
    /// offered while one of its <paramref name="slots"/> is free.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The card carries, or is offered, a gear module the catalog lacks.</exception>
    public static CardGearModel Card(RunCardSnapshot card, string header, StashPick? armed, int slots, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(card);
        IReadOnlyList<ItemDefId> carried = card.Loadout.Gear.EquippedItemIds;
        return new CardGearModel(
            card.RunCardId,
            header,
            Mounted(carried, catalog),
            Offer(armed, carried.Count < slots, card.Definition.Name, catalog));
    }

    /// <summary>The buttons that unequip <paramref name="items"/>, in the order they were equipped.</summary>
    /// <exception cref="KeyNotFoundException">One of the items is a gear module the catalog lacks.</exception>
    public static IReadOnlyList<MountedModuleModel> Mounted(IReadOnlyList<ItemDefId> items, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. items.Select(item => Mounted(item, catalog))];
    }

    /// <summary>
    /// The armed module, offered to <paramref name="target"/> when it has a free slot; null when no module is armed or
    /// the target has no free slot.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The armed module, offered, is a gear module the catalog lacks.</exception>
    public static MountOfferModel? Offer(StashPick? armed, bool hasFreeSlot, string target, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if (armed is not { } pick || !hasFreeSlot)
        {
            return null;
        }

        ItemDefinition item = catalog.GetItem(pick.Item);
        return new MountOfferModel(pick.Item, $"Equip {item.Name} onto {target}\n{item.Description}");
    }

    private static MountedModuleModel Mounted(ItemDefId itemId, IContentCatalog catalog)
    {
        ItemDefinition item = catalog.GetItem(itemId);
        return new MountedModuleModel(
            itemId,
            $"⚙ {item.Name}  [×]",
            $"{item.Name} ({BadgeText.For(item.Rarity)})\n{item.Description}\nClick to unequip to stash.");
    }
}
