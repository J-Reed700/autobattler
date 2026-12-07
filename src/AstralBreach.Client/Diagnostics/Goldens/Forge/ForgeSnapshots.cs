using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Forge;

/// <summary>
/// Forge states the seeded run can't reach quickly, each made from the forge's real snapshot by changing only the deck
/// cards or the hull the state needs.
/// </summary>
internal static class ForgeSnapshots
{
    /// <summary>The forge with every deck card upgraded as far as it goes.</summary>
    public static RunSnapshot NothingUpgradable(RunSnapshot forge) =>
        WithDeck(forge, forge.Inventory.Deck.Select(card => card with { Forge = card.Forge with { Upgrade = null } }));

    /// <summary>The forge with no card in the deck the run says can take an enchantment, which leaves no Unit or Banner.</summary>
    public static RunSnapshot NoUnitOrBanner(RunSnapshot forge) =>
        WithDeck(forge, forge.Inventory.Deck.Where(static card => !card.Forge.CanTakeEnchantment));

    /// <summary>The forge with the deck's first card bound to <paramref name="enchantment"/>.</summary>
    public static RunSnapshot FirstCardEnchanted(RunSnapshot forge, CardEnchantmentDefinition enchantment) =>
        WithDeck(forge, forge.Inventory.Deck.Select((card, index) => index == 0 ? RoomCards.Enchanted(card, enchantment) : card));

    /// <summary>
    /// The forge with the commander's hull down to a quarter of its max, low enough for the readout's warning color, and
    /// the rest's repair worked out from there.
    /// </summary>
    public static RunSnapshot LowHull(RunSnapshot forge)
    {
        RunCommanderSnapshot commander = forge.Commander;
        int hull = commander.MaxHp / 4;
        ForgeRestSnapshot rest = commander.ForgeRest with { HpAfter = Math.Min(commander.MaxHp, hull + commander.ForgeRest.Heal) };
        return forge with { Commander = commander with { CurrentHp = hull, ForgeRest = rest } };
    }

    private static RunSnapshot WithDeck(RunSnapshot forge, IEnumerable<RunCardSnapshot> deck)
    {
        RunCardSnapshot[] nextDeck = [.. deck];
        HashSet<Domain.Primitives.RunCardId> ids = nextDeck.Select(static c => c.RunCardId).ToHashSet();
        ForgeCampSnapshot? nextForge = forge.PhaseState.ActiveForge is { } active
            ? new ForgeCampSnapshot(active.AscensionOffers
                .Select(offer => offer with
                {
                    AscensionOptions = offer.AscensionOptions
                        .Where(option => ids.Contains(option.TargetCardId))
                        .Select(option => option with
                        {
                            EligibleSacrificeCardIds = option.EligibleSacrificeCardIds.Where(ids.Contains).ToList()
                        })
                        .ToList()
                })
                .ToList())
            : null;
        return forge with
        {
            Inventory = forge.Inventory with { Deck = nextDeck },
            PhaseState = forge.PhaseState with
            {
                Stops = forge.PhaseState.Stops with { ActiveForge = nextForge }
            }
        };
    }
}
