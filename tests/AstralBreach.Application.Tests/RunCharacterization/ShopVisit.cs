using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Shops at a Void Market. Visits rotate between four plans: leave without buying (so salvage builds up for later
/// visits), collect relics around a reroll, reroll then buy a card and the items, and buy everything affordable
/// across two rerolls. Each plan that buys or removes a card repeats the purchase or removal to see it refused.
/// </summary>
internal sealed class ShopVisit(ExplorationContext context)
{
    private const int Plans = 4;
    private readonly ShopProbes _probes = new(context);
    private int _visits = context.Run.RotationOffset;

    public void Play()
    {
        _probes.ProbeEntry(context.Snapshot());
        switch (_visits++ % Plans)
        {
            case 1:
                CollectRelics();
                break;
            case 2:
                BuyCardAndItems();
                break;
            case 3:
                BuyEverything();
                break;
        }

        context.Recorder.Do($"leave shop", s => s.LeaveShop());
    }

    private void CollectRelics()
    {
        BuyAffordable(static shop => shop.Relics.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Relic, repeat: true);
        Reroll();
        BuyAffordable(static shop => shop.Relics.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Relic, repeat: false);
        RemoveCard(preferEquipped: true);
    }

    private void BuyCardAndItems()
    {
        Reroll();
        ShopSnapshot shop = CurrentShop(out int salvage);
        ShopCardOfferSnapshot[] affordable = [.. shop.Cards.Where(o => !o.IsPurchased && o.Price.Amount <= salvage)];
        if (affordable.Length > 0)
        {
            ShopCardOfferSnapshot card = affordable[_visits % affordable.Length];
            Buy(ShopPurchaseKind.Card, card.OfferIndex, card.Price.Amount, repeat: true);
        }

        BuyAffordable(static s => s.Items.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Item, repeat: true);
        RemoveCard(preferEquipped: false);
    }

    private void BuyEverything()
    {
        for (int reroll = 0; reroll < 2; reroll++)
        {
            BuyAffordable(static s => s.Cards.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Card, repeat: false);
            BuyAffordable(static s => s.Items.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Item, repeat: false);
            BuyAffordable(static s => s.Relics.Select(static o => (o.OfferIndex, o.Price.Amount, o.IsPurchased)), ShopPurchaseKind.Relic, repeat: false);
            Reroll();
        }
    }

    private void BuyAffordable(
        Func<ShopSnapshot, IEnumerable<(int OfferIndex, int Price, bool IsPurchased)>> offers,
        ShopPurchaseKind kind,
        bool repeat)
    {
        int count = offers(CurrentShop(out _)).Count();
        for (int index = 0; index < count; index++)
        {
            ShopSnapshot shop = CurrentShop(out int salvage);
            (int offerIndex, int price, bool purchased) = offers(shop).ElementAt(index);
            if (!purchased && price <= salvage)
            {
                Buy(kind, offerIndex, price, repeat);
                repeat = false;
            }
        }
    }

    private void Buy(ShopPurchaseKind kind, int offerIndex, int price, bool repeat)
    {
        string what = kind.ToString().ToLowerInvariant();
        context.Recorder.Do($"buy {what} #{offerIndex} for {price}", s => Purchase(s, kind, offerIndex));
        if (repeat)
        {
            context.Recorder.Refused($"buy {what} #{offerIndex} again", RunOperationError.OfferAlreadyPurchased, s => Purchase(s, kind, offerIndex));
        }
    }

    private static RunOperationResult Purchase(RunSession session, ShopPurchaseKind kind, int offerIndex) => kind switch
    {
        ShopPurchaseKind.Card => session.BuyShopCard(offerIndex),
        ShopPurchaseKind.Relic => session.BuyShopRelic(offerIndex),
        _ => session.BuyShopItem(offerIndex)
    };

    private void Reroll()
    {
        ShopSnapshot shop = CurrentShop(out int salvage);
        if (shop.RerollPrice.Amount <= salvage)
        {
            context.Recorder.Do($"reroll for {shop.RerollPrice.Amount}", s => s.RerollShop());
        }
    }

    private void RemoveCard(bool preferEquipped)
    {
        RunSnapshot snapshot = context.Snapshot();
        ShopSnapshot shop = RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveShop, snapshot.Phase);
        IReadOnlyList<RunCardSnapshot> deck = snapshot.Inventory.Deck;
        if (snapshot.Inventory.Salvage < shop.CardRemoval.Price.Amount || deck.Count <= snapshot.Inventory.MinimumDeckSize)
        {
            return;
        }

        RunCardSnapshot removed = (preferEquipped ? deck.FirstOrDefault(static c => c.Loadout.Gear.EquippedItemIds.Count > 0) : null)
            ?? deck.FirstOrDefault(static c => c.Definition.Rarity == CardRarity.Starter)
            ?? deck[^1];
        context.Recorder.Do($"remove card {removed.RunCardId} for {shop.CardRemoval.Price.Amount}", s => s.RemoveShopCard(removed.RunCardId));
        _probes.ProbeRemovalUsed(context.Snapshot());
    }

    private ShopSnapshot CurrentShop(out int salvage)
    {
        RunSnapshot snapshot = context.Snapshot();
        salvage = snapshot.Inventory.Salvage;
        return RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveShop, snapshot.Phase);
    }
}
