using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// Turns the run's inventory and its open armory into what the armory relay shows: every gear module and schematic the
/// armory offers, as many as it offers and in its order, and every deck card, which can be replicated while an armory
/// is open.
/// </summary>
internal static class ArmoryRelayMapper
{
    /// <summary>What the armory relay shows of <paramref name="inventory"/> and of the run's open armory, if any.</summary>
    /// <exception cref="KeyNotFoundException">The armory offers a gear module the catalog lacks.</exception>
    public static ArmoryRelayModel Map(RunInventorySnapshot inventory, ArmoryRelaySnapshot? armory, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);
        IReadOnlyList<RunCardSnapshot> deck = inventory.Deck;
        return new ArmoryRelayModel(
            deck.Count.ToString(CultureInfo.InvariantCulture),
            armory is null ? [] : [.. armory.GearChoices.Select(itemId => Gear(itemId, catalog.GetItem(itemId)))],
            armory is null ? [] : [.. armory.RequisitionCards.Select(offer => Requisition(offer, catalog))],
            new ArmoryReplicateModel([.. deck.Select(DeckCard)], Enabled: armory is not null));
    }

    /// <summary>The card of the gear module offered as <paramref name="offered"/>, which the catalog defines as <paramref name="item"/>.</summary>
    public static ArmoryGearModel Gear(ItemDefId offered, ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        string stats = ItemStatSummaryText.For(item);
        return new ArmoryGearModel(
            offered,
            item.Rarity,
            item.Name,
            BadgeText.For(item.Rarity),
            stats.Length == 0 ? null : stats,
            item.Description);
    }

    /// <summary>
    /// The tile of the schematic <paramref name="offer"/> offers. One the catalog lacks is shown by its id, as a Common
    /// unit with no description.
    /// </summary>
    public static ArmoryRequisitionModel Requisition(OfferedCardSnapshot offer, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ArgumentNullException.ThrowIfNull(catalog);
        CardDefinition? card = catalog.Cards.TryGetValue(offer.CardDefId, out CardDefinition? found) ? found : null;
        CardType type = card?.Play.CardType ?? CardType.Unit;
        CardRarity rarity = card?.Rarity ?? CardRarity.Common;
        string name = CardNameText.WithUpgrade(card?.Name ?? offer.CardDefId.Value, offer.UpgradeLevel);
        string description = card?.Description ?? string.Empty;
        return new ArmoryRequisitionModel(
            offer.CardDefId,
            new ArmoryCardFaceModel(type, rarity, CardCostText.For(offer.Cost), BadgeText.For(type), BadgeText.For(rarity), name, description),
            offer.UpgradeLevel > 0 ? BadgeText.ForUpgrade(offer.UpgradeLevel) : null,
            new CardArtSubject(type, card?.Play.DeployUnitDefId, name, description));
    }

    /// <summary>The replicate tile of <paramref name="card"/>, which shows no rarity badge for a Starter card.</summary>
    public static ArmoryDeckCardModel DeckCard(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        CardDefinition definition = card.Definition;
        CardType type = definition.Play.CardType;
        CardRarity rarity = definition.Rarity;
        return new ArmoryDeckCardModel(
            card.RunCardId,
            new ArmoryCardFaceModel(
                type,
                rarity,
                CardCostText.For(card.Cost),
                BadgeText.For(type),
                rarity == CardRarity.Starter ? null : BadgeText.For(rarity),
                CardNameText.WithUpgrade(definition.Name, card.UpgradeLevel),
                definition.Description),
            EnchantmentBadgeText.ForCard(card));
    }
}
