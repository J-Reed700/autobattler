using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI.Market;

/// <summary>The real content the market tests stock their shops with, and the snapshots a market is shown from.</summary>
internal sealed class MarketSamples
{
    public MarketSamples(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Catalog = catalog;
    }

    public IContentCatalog Catalog { get; }

    /// <summary>A Common Aegis banner, costing 1.</summary>
    public CardDefinition Banner => Catalog.GetCard(new CardDefId("card_mana_relay"));

    /// <summary>A Starter Aegis unit deploying the railgunner, costing 3.</summary>
    public CardDefinition Unit => Catalog.GetCard(new CardDefId("card_railgunner"));

    /// <summary>A Common neutral order, deploying no unit and costing 1.</summary>
    public CardDefinition Order => Catalog.GetCard(new CardDefId("card_siphon_surge"));

    /// <summary>A Common gear module.</summary>
    public ItemDefinition Fang => Catalog.GetItem(new ItemDefId("item_vampiric_fang"));

    /// <summary>A Rare relic.</summary>
    public RelicDefinition Reaper => Catalog.GetRelic(new RelicDefId("void_reaper"));

    public RelicDefinition Cipher => Catalog.GetRelic(new RelicDefId("merchants_cipher"));

    /// <summary>
    /// A market selling nothing and taking nothing off its prices, whose purge costs 75 and restock 25, both in reach,
    /// and whose purge has a card to take.
    /// </summary>
    public static ShopSnapshot EmptyShop => new(
        Cards: [],
        Relics: [],
        Items: [],
        new ShopCardRemovalSnapshot(InReach(75), Used: false, DeckCanLoseCard: true),
        RerollPrice: InReach(25),
        RerollCount: 0,
        Discount: 0);

    /// <summary>A price the run's Salvage covers.</summary>
    public static ShopPriceSnapshot InReach(int amount) => new(amount, IsAffordable: true);

    /// <summary>A price the run's Salvage doesn't cover.</summary>
    public static ShopPriceSnapshot OutOfReach(int amount) => new(amount, IsAffordable: false);

    /// <summary>The card offered at its printed cost and level, unsold and from the commander's faction.</summary>
    public static ShopCardOfferSnapshot CardOffer(int offerIndex, CardDefinition card, ShopPriceSnapshot price) =>
        new(offerIndex, card.Id, price, IsPurchased: false, IsExotic: false, UpgradeLevel: 0, new EnergyCostSnapshot(card.Cost.Energy, card.Cost.IsXCost, XBonus: 0));

    public static RunInventorySnapshot Inventory(int salvage, IReadOnlyList<RunCardSnapshot> deck, IReadOnlyList<RelicDefinition> relics) =>
        new(salvage, deck, relics, ItemStash: [], MinimumDeckSize: 2, MaxItemsPerUnit: 2);

    /// <summary>The card in the deck at its printed cost and level, with no enchantment.</summary>
    public static RunCardSnapshot DeckCard(int runCardId, CardDefinition card) =>
        new(
            runCardId,
            card,
            new EnergyCostSnapshot(card.Cost.Energy, card.Cost.IsXCost, XBonus: 0),
            new RunCardForgeSnapshot(Upgrade: null, RunCardKinds.CanTakeEnchantment(card)),
            UpgradeLevel: 0,
            Enchantment: null,
            EquippedItemIds: []);
}
