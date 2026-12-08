using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The Void Market's refusals: offers that don't exist, offers the run can't afford, and a removal of a card that
/// isn't in the deck (refused for the salvage first when the run can't pay for a removal).
/// </summary>
internal sealed class ShopProbes(ExplorationContext context)
{
    public void ProbeEntry(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        RunRecorder recorder = context.Recorder;
        ShopSnapshot shop = RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveShop, snapshot.Phase);
        int cards = shop.Cards.Count;
        int relics = shop.Relics.Count;
        recorder.Refused($"buy card #{cards}", RunOperationError.InvalidOfferIndex, s => s.BuyShopCard(cards));
        recorder.Refused($"buy relic #{relics}", RunOperationError.InvalidOfferIndex, s => s.BuyShopRelic(relics));
        recorder.Refused($"buy item #-1", RunOperationError.InvalidOfferIndex, s => s.BuyShopItem(-1));
        ProbeUnaffordable(snapshot.Inventory.Salvage, shop);
        ProbeRemovalOfMissingCard(snapshot, shop);
    }

    public void ProbeRemovalUsed(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        RunCardId card = snapshot.Inventory.Deck[0].RunCardId;
        context.Recorder.Refused($"remove card {card} (removal used)", RunOperationError.CardRemovalAlreadyUsed, s => s.RemoveShopCard(card));
    }

    private void ProbeUnaffordable(int salvage, ShopSnapshot shop)
    {
        RunRecorder recorder = context.Recorder;
        if (shop.Cards.FirstOrDefault(o => o.Price.Amount > salvage) is { } card)
        {
            recorder.Refused($"buy card #{card.OfferIndex} for {card.Price.Amount}", RunOperationError.InsufficientSalvage,
                s => s.BuyShopCard(card.OfferIndex));
        }

        if (shop.Relics.FirstOrDefault(o => o.Price.Amount > salvage) is { } relic)
        {
            recorder.Refused($"buy relic #{relic.OfferIndex} for {relic.Price.Amount}", RunOperationError.InsufficientSalvage,
                s => s.BuyShopRelic(relic.OfferIndex));
        }

        if (shop.Items.FirstOrDefault(o => o.Price.Amount > salvage) is { } item)
        {
            recorder.Refused($"buy item #{item.OfferIndex} for {item.Price.Amount}", RunOperationError.InsufficientSalvage,
                s => s.BuyShopItem(item.OfferIndex));
        }

        if (shop.RerollPrice.Amount > salvage)
        {
            recorder.Refused($"reroll for {shop.RerollPrice.Amount}", RunOperationError.InsufficientSalvage, s => s.RerollShop());
        }
    }

    private void ProbeRemovalOfMissingCard(RunSnapshot snapshot, ShopSnapshot shop)
    {
        RunCardId noCard = ContentPicks.MissingRunCardId;
        RunOperationError expected = snapshot.Inventory.Deck.Count <= snapshot.Inventory.MinimumDeckSize
            ? RunOperationError.DeckAtMinimumSize
            : snapshot.Inventory.Salvage < shop.CardRemoval.Price.Amount
                ? RunOperationError.InsufficientSalvage
                : RunOperationError.RunCardNotFound;
        context.Recorder.Refused($"remove card {noCard} for {shop.CardRemoval.Price.Amount}", expected, s => s.RemoveShopCard(noCard));
    }
}
