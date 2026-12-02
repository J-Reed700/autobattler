using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The ids the explorer's refused commands name: content that exists but isn't on offer or in hand, and ids no
/// content defines. Real content is taken in id order so every run names the same ids.
/// </summary>
internal sealed class ContentPicks
{
    /// <summary>A run card id no deck reaches: runs hand out ids from 1, one per card joining the deck.</summary>
    public const int MissingRunCardId = 9999;

    private readonly CardDefId[] _cards;
    private readonly RelicDefId[] _relics;
    private readonly ItemDefId[] _items;

    public ContentPicks(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _cards = [.. catalog.Cards.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        _relics = [.. catalog.Relics.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        _items = [.. catalog.Items.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        Enchantments = [.. catalog.Enchantments.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
    }

    public static ItemDefId MissingItem { get; } = new("item_probe_missing");

    public static EnchantmentDefId MissingEnchantment { get; } = new("ench_probe_missing");

    public IReadOnlyList<EnchantmentDefId> Enchantments { get; }

    public CardDefId CardNotIn(IEnumerable<CardDefId> offered)
    {
        var excluded = offered.ToHashSet();
        return _cards.First(id => !excluded.Contains(id));
    }

    public RelicDefId RelicNotIn(IEnumerable<RelicDefId> offered)
    {
        var excluded = offered.ToHashSet();
        return _relics.First(id => !excluded.Contains(id));
    }

    /// <summary>An item that exists but isn't <paramref name="offered"/>; null when the content has no such item.</summary>
    public ItemDefId? ItemNotIn(IEnumerable<ItemDefId> offered)
    {
        var excluded = offered.ToHashSet();
        return _items.Where(id => !excluded.Contains(id)).Select(static id => (ItemDefId?)id).FirstOrDefault();
    }

    /// <summary>
    /// An item the run holds nowhere: not in the stash, not on the commander, not on any card; null when the content has
    /// no such item.
    /// </summary>
    public ItemDefId? ItemHeldNowhere(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return ItemNotIn(snapshot.Inventory.ItemStash
            .Concat(snapshot.Commander.EquippedItemIds)
            .Concat(snapshot.Inventory.Deck.SelectMany(static card => card.Loadout.Gear.EquippedItemIds)));
    }

    /// <summary>Whether <paramref name="card"/> can carry items and take an enchantment.</summary>
    public static bool IsHolder(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return card.Definition.Play.CardType is CardType.Unit or CardType.Banner;
    }
}
