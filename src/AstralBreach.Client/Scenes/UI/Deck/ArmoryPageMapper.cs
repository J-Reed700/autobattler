using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the run's gear to the armory tab: the commander's, the stash's, and that of the cards that can carry it.</summary>
internal static class ArmoryPageMapper
{
    /// <summary>The armory tab, as <paramref name="state"/> holds the run and the armed module.</summary>
    /// <exception cref="KeyNotFoundException">The commander, a card or the stash holds a gear module the catalog lacks.</exception>
    public static ArmoryPageModel Map(DeckViewerState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        DeckViewerSource source = state.Source;
        StashPick? armed = state.Selection.Armed;
        return new ArmoryPageModel(
            Commander(source.Run, armed, source.Catalog),
            Stash(source.Run.Inventory.ItemStash, armed, source.Catalog),
            Deployables(source.Run.Inventory, armed, source.Catalog));
    }

    private static ArmoryCommanderModel Commander(RunSnapshot run, StashPick? armed, IContentCatalog catalog)
    {
        CommanderDefinition commander = run.Commander.Definition;
        IReadOnlyList<ItemDefId> carried = run.Commander.EquippedItemIds;
        int slots = run.Inventory.MaxItemsPerUnit;
        return new ArmoryCommanderModel(
            commander.UnitDefId,
            CommanderText.NameAndTitle(commander),
            string.Create(CultureInfo.InvariantCulture, $"COMMANDER SLOTS  {carried.Count} / {slots}"),
            GearMapper.Mounted(carried, catalog),
            GearMapper.Offer(armed, run.Commander.HasFreeItemSlot, commander.Name, catalog));
    }

    private static ArmoryStashModel Stash(IReadOnlyList<ItemDefId> stash, StashPick? armed, IContentCatalog catalog) => new(
        string.Create(CultureInfo.InvariantCulture, $"CYBERNETIC GEAR STASH  ({stash.Count})"),
        armed.HasValue
            ? "SELECT AN ELIGIBLE TARGET SLOT BELOW OR IN THE DECK TAB"
            : "SELECT AN ITEM MODULE TO MOUNT ON COMMANDER, UNIT, OR BANNER",
        armed.HasValue,
        [.. stash.Select((item, index) => Module(new StashPick(item, index), armed, catalog))]);

    private static StashModuleModel Module(StashPick pick, StashPick? armed, IContentCatalog catalog)
    {
        ItemDefinition item = catalog.GetItem(pick.Item);
        string stats = ItemStatSummaryText.For(item);
        return new StashModuleModel(
            pick,
            item.Rarity,
            $"{BadgeText.For(item.Rarity)} MODULE",
            item.Name,
            item.Description,
            string.IsNullOrEmpty(stats) ? null : stats,
            armed == pick);
    }

    // The deck's cards that can carry gear, each with its slots; null when the deck has none.
    private static ArmoryDeployablesModel? Deployables(RunInventorySnapshot inventory, StashPick? armed, IContentCatalog catalog)
    {
        List<RunCardSnapshot> deployables = [.. inventory.Deck.Where(card => card.Loadout.Gear.CanCarryItems)];
        if (deployables.Count == 0)
        {
            return null;
        }

        return new ArmoryDeployablesModel(
            string.Create(CultureInfo.InvariantCulture, $"UNIT & BANNER GEAR SLOTS  ({deployables.Count} DEPLOYABLES)"),
            [.. deployables.Select(card => Row(card, armed, inventory.MaxItemsPerUnit, catalog))]);
    }

    private static ArmoryTargetRowModel Row(RunCardSnapshot card, StashPick? armed, int slots, IContentCatalog catalog)
    {
        CardType type = card.Definition.Play.CardType;
        int carried = card.Loadout.Gear.EquippedItemIds.Count;
        string header = string.Create(CultureInfo.InvariantCulture, $"{CardStartingTierText.WithBadge(BadgeText.For(type), card.Loadout.StartingTier)}  ·  SLOTS {carried}/{slots}");
        return new ArmoryTargetRowModel(
            type,
            CardNameText.WithUpgrade(card.Definition.Name, card.Loadout.UpgradeLevel),
            GearMapper.Card(card, header, armed, catalog));
    }
}
