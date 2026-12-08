using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Armory;

/// <summary>
/// Armory states the seeded run can't reach quickly, each made from the armory's real snapshot by changing only what
/// the state needs.
/// </summary>
internal static class ArmorySnapshots
{
    /// <summary>
    /// The armory with its first schematic offered upgraded, and the deck's first card bound to
    /// <paramref name="enchantment"/>.
    /// </summary>
    public static RunSnapshot UpgradedOfferAndEnchantedCard(RunSnapshot armory, CardEnchantmentDefinition enchantment)
    {
        ArmoryRelaySnapshot relay = Relay(armory);
        IReadOnlyList<OfferedCardSnapshot> cards = relay.RequisitionCards;
        IReadOnlyList<RunCardSnapshot> deck = armory.Inventory.Deck;
        return armory with
        {
            PhaseState = armory.PhaseState with
            {
                Stops = armory.PhaseState.Stops with
                {
                    ActiveArmory = relay with { RequisitionCards = [cards[0] with { UpgradeLevel = 1 }, .. cards.Skip(1)] }
                }
            },
            Inventory = armory.Inventory with { Deck = [RoomCards.Enchanted(deck[0], enchantment), .. deck.Skip(1)] }
        };
    }

    /// <summary>The armory screen's snapshot with no armory in it.</summary>
    public static RunSnapshot NoArmory(RunSnapshot armory) => armory with
    {
        PhaseState = armory.PhaseState with { Stops = armory.PhaseState.Stops with { ActiveArmory = null } }
    };

    /// <summary>The armory with nothing in the deck.</summary>
    public static RunSnapshot EmptyDeck(RunSnapshot armory) => armory with { Inventory = armory.Inventory with { Deck = [] } };

    private static ArmoryRelaySnapshot Relay(RunSnapshot armory) =>
        armory.PhaseState.Stops.ActiveArmory ?? throw new InvalidOperationException("The snapshot has no armory to change.");
}
