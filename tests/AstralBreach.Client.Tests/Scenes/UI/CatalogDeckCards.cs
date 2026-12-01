using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI;

/// <summary>Deck cards of the game's real content, as the run snapshot shows them.</summary>
internal static class CatalogDeckCards
{
    /// <summary>The card at its printed cost, able to take an upgrade that lowers that cost by 1 Energy.</summary>
    public static RunCardSnapshot Upgradable(int runCardId, CardDefinition card) => new(
        runCardId,
        card,
        PrintedCost(card),
        Forge(card, new CardUpgradeSnapshot(Level: 1, new EnergyCostSnapshot(card.Cost.Energy - 1, IsXCost: false, XBonus: 0))),
        UpgradeLevel: 0,
        Enchantment: null,
        EquippedItemIds: []);

    /// <summary>The card once upgraded, able to take no further upgrade.</summary>
    public static RunCardSnapshot Upgraded(int runCardId, CardDefinition card) =>
        new(runCardId, card, PrintedCost(card), Forge(card, upgrade: null), UpgradeLevel: 1, Enchantment: null, EquippedItemIds: []);

    // What the forge can do to the card: give it the upgrade, if any, and bind an enchantment where the run's rule for
    // its kind allows one.
    private static RunCardForgeSnapshot Forge(CardDefinition card, CardUpgradeSnapshot? upgrade) =>
        new(upgrade, RunCardKinds.CanTakeEnchantment(card));

    private static EnergyCostSnapshot PrintedCost(CardDefinition card) => new(card.Cost.Energy, card.Cost.IsXCost, XBonus: 0);
}
