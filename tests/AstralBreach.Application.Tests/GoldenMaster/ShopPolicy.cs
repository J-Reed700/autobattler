using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Void Market behavior for the run autopilot: per visit, buy at most one card, one relic and one item
/// (cheapest-index affordable offer), remove a starter card, reroll once, then leave. Each step returns
/// null when it does not apply, so the first step that does act decides the action.
/// </summary>
internal sealed class ShopPolicy
{
    private readonly HashSet<ShopPurchaseKind> _boughtThisVisit = [];
    private (int Act, MapNodeId? Node) _visit;

    public string Act(RunSession session, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(snapshot);
        StartVisitIfNew(snapshot);
        ShopSnapshot shop = RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveShop, snapshot.Phase);

        return TryBuyCard(session, shop, snapshot.Inventory.Salvage)
            ?? TryBuyRelic(session, shop, snapshot.Inventory.Salvage)
            ?? TryBuyItem(session, shop, snapshot.Inventory.Salvage)
            ?? TryRemoveCard(session, shop, snapshot)
            ?? TryReroll(session, shop, snapshot.Inventory.Salvage)
            ?? RunPolicy.Do(session.LeaveShop(), "leave shop");
    }

    private string? TryBuyCard(RunSession session, ShopSnapshot shop, int salvage)
    {
        ShopCardOfferSnapshot? offer = shop.Cards.FirstOrDefault(o => !o.IsPurchased && o.Price.Amount <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Card)
            ? RunPolicy.Do(session.BuyShopCard(offer.OfferIndex), RunPolicy.Describe($"buy card {offer.Card.CardDefId} #{offer.OfferIndex}"))
            : null;
    }

    private string? TryBuyRelic(RunSession session, ShopSnapshot shop, int salvage)
    {
        ShopRelicOfferSnapshot? offer = shop.Relics.FirstOrDefault(o => !o.IsPurchased && o.Price.Amount <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Relic)
            ? RunPolicy.Do(session.BuyShopRelic(offer.OfferIndex), RunPolicy.Describe($"buy relic {offer.RelicDefId} #{offer.OfferIndex}"))
            : null;
    }

    private string? TryBuyItem(RunSession session, ShopSnapshot shop, int salvage)
    {
        ShopItemOfferSnapshot? offer = shop.Items.FirstOrDefault(o => !o.IsPurchased && o.Price.Amount <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Item)
            ? RunPolicy.Do(session.BuyShopItem(offer.OfferIndex), RunPolicy.Describe($"buy item {offer.ItemDefId} #{offer.OfferIndex}"))
            : null;
    }

    private static string? TryRemoveCard(RunSession session, ShopSnapshot shop, RunSnapshot snapshot)
    {
        bool canRemove = !shop.CardRemoval.Used &&
            snapshot.Inventory.Salvage >= shop.CardRemoval.Price.Amount &&
            snapshot.Inventory.Deck.Count > snapshot.Inventory.MinimumDeckSize;
        if (!canRemove)
        {
            return null;
        }

        RunCardSnapshot removed = snapshot.Inventory.Deck.FirstOrDefault(c => c.Definition.Rarity == CardRarity.Starter) ?? snapshot.Inventory.Deck[0];
        return RunPolicy.Do(session.RemoveShopCard(removed.RunCardId), RunPolicy.Describe($"remove card {removed.RunCardId}"));
    }

    private static string? TryReroll(RunSession session, ShopSnapshot shop, int salvage) =>
        shop.RerollCount == 0 && salvage >= shop.RerollPrice.Amount
            ? RunPolicy.Do(session.RerollShop(), "reroll")
            : null;

    private void StartVisitIfNew(RunSnapshot snapshot)
    {
        (int, MapNodeId?) visit = (snapshot.Progress.ActNumber, snapshot.Map.Route.CurrentNodeId);
        if (visit != _visit)
        {
            _visit = visit;
            _boughtThisVisit.Clear();
        }
    }
}
