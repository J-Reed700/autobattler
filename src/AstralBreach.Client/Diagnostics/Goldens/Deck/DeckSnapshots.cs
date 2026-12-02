using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Deck;

/// <summary>
/// Deck viewer states the seeded run can't reach quickly, each made from the run's real snapshot by changing only what
/// the state needs.
/// </summary>
internal static class DeckSnapshots
{
    /// <summary>The run with nothing in its deck, which the run's minimum deck size never allows.</summary>
    public static RunSnapshot EmptyDeck(RunSnapshot run) => run with { Inventory = run.Inventory with { Deck = [] } };

    /// <summary>The run without a relic, which never happens: every run starts with its commander's.</summary>
    public static RunSnapshot NoRelics(RunSnapshot run) => run with { Inventory = run.Inventory with { Relics = [] } };

    /// <summary>The run with its deck's second card bound to <paramref name="enchantment"/>, as a second forge binds it.</summary>
    public static RunSnapshot EnchantedSecondCard(RunSnapshot run, CardEnchantmentDefinition enchantment)
    {
        IReadOnlyList<RunCardSnapshot> deck = run.Inventory.Deck;
        return run with
        {
            Inventory = run.Inventory with { Deck = [deck[0], RoomCards.Enchanted(deck[1], enchantment), .. deck.Skip(2)] }
        };
    }

    /// <summary>The run with a second copy of its stash's first module at the stash's end.</summary>
    public static RunSnapshot FirstModuleTwice(RunSnapshot run)
    {
        IReadOnlyList<ItemDefId> stash = run.Inventory.ItemStash;
        return run with { Inventory = run.Inventory with { ItemStash = [.. stash, stash[0]] } };
    }

    /// <summary>
    /// The stash of <see cref="FirstModuleTwice"/> after the module left it once, which takes out its first copy: the
    /// copy at the end is the one still there.
    /// </summary>
    public static RunSnapshot FirstCopyGone(RunSnapshot run)
    {
        IReadOnlyList<ItemDefId> stash = run.Inventory.ItemStash;
        return run with { Inventory = run.Inventory with { ItemStash = [.. stash.Skip(1), stash[0]] } };
    }
}
