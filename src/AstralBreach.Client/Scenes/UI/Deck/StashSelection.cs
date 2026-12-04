using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The stash module the player has armed to equip, if any. It lasts across tab and filter switches, follows its item
/// when a new snapshot moves it in the stash, and is dropped once the stash no longer holds that item.
/// </summary>
internal sealed class StashSelection
{
    /// <summary>The armed module; null when none is.</summary>
    public StashPick? Armed { get; private set; }

    /// <summary>Arms <paramref name="pick"/>, or disarms it when it is the armed module.</summary>
    public void Toggle(StashPick pick) => Armed = Armed == pick ? null : pick;

    /// <summary>Disarms the armed module.</summary>
    public void Clear() => Armed = null;

    /// <summary>
    /// Keeps the armed module in step with <paramref name="stash"/>: it stays where the stash still holds its item, moves
    /// to the item's first place when the item has moved, and is dropped when the stash no longer holds the item.
    /// </summary>
    public void Reconcile(IReadOnlyList<ItemDefId> stash)
    {
        ArgumentNullException.ThrowIfNull(stash);
        if (Armed is not { } armed || Holds(stash, armed))
        {
            return;
        }

        int moved = IndexOf(stash, armed.Item);
        Armed = moved < 0 ? null : armed with { Index = moved };
    }

    private static bool Holds(IReadOnlyList<ItemDefId> stash, StashPick pick) =>
        pick.Index >= 0 && pick.Index < stash.Count && stash[pick.Index] == pick.Item;

    private static int IndexOf(IReadOnlyList<ItemDefId> stash, ItemDefId item)
    {
        for (int i = 0; i < stash.Count; i++)
        {
            if (stash[i] == item)
            {
                return i;
            }
        }

        return -1;
    }
}
