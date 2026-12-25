using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The relics the run owns, in the order it gained them, the items in its stash, and the items the commander carries.
/// Items on deck cards ride with the cards; see <see cref="RunCardEntry.EquippedItemIds"/>.
/// </summary>
public sealed record RunLoadout(ImmutableArray<RelicDefId> Relics, ImmutableArray<ItemDefId> ItemStash, ImmutableArray<ItemDefId> CommanderItems)
{
    /// <summary>The commander and each card carry at most this many items.</summary>
    public const int MaxItemsPerUnit = 2;

    /// <summary>The relic the run began with: the first one owned. The run never loses it.</summary>
    /// <exception cref="InvalidOperationException">The loadout owns no relic.</exception>
    public RelicDefId StartingRelic => Relics.IsEmpty
        ? throw new InvalidOperationException("The loadout owns no relic, so it has no starting relic.")
        : Relics[0];

    /// <summary>Every owned relic but the starting relic, in the order they were gained.</summary>
    public ImmutableArray<RelicDefId> RelicsGained => Relics.Remove(StartingRelic);

    public static RunLoadout Starting(RelicDefId startingRelic, IEnumerable<ItemDefId> stash) => new([startingRelic], [.. stash], []);

    public static bool HasFreeItemSlot(int itemsCarried) => itemsCarried < MaxItemsPerUnit;

    /// <summary>A relic already owned is not owned twice.</summary>
    public RunLoadout Gaining(RelicDefId relicId) => Relics.Contains(relicId) ? this : this with { Relics = Relics.Add(relicId) };

    public RunLoadout Stashing(ItemDefId itemId) => this with { ItemStash = ItemStash.Add(itemId) };

    public RunLoadout StashingAll(IEnumerable<ItemDefId> itemIds) => this with { ItemStash = ItemStash.AddRange(itemIds) };

    /// <summary>One copy of <paramref name="itemId"/> leaves the stash.</summary>
    public RunLoadout Unstashing(ItemDefId itemId) => this with { ItemStash = ItemStash.Remove(itemId) };

    /// <summary>One copy of <paramref name="itemId"/> leaves the commander's equipped gear.</summary>
    public RunLoadout LosingCommanderItem(ItemDefId itemId) => this with { CommanderItems = CommanderItems.Remove(itemId) };

    /// <summary>Removes <paramref name="relicId"/> from the owned relics.</summary>
    /// <exception cref="InvalidOperationException"><paramref name="relicId"/> is the starting relic or is not owned.</exception>
    public RunLoadout LosingRelic(RelicDefId relicId)
    {
        if (relicId == StartingRelic)
        {
            throw new InvalidOperationException($"The starting relic '{relicId.Value}' cannot be removed.");
        }

        if (!Relics.Contains(relicId))
        {
            throw new InvalidOperationException($"Relic '{relicId.Value}' is not owned by this loadout.");
        }

        return this with { Relics = Relics.Remove(relicId) };
    }
}
