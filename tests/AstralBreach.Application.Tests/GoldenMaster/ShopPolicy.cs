using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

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
        ShopState shop = RunPhaseState.Require(snapshot.ActiveShop, snapshot.Phase);

        return TryBuyCard(session, shop, snapshot.Salvage)
            ?? TryBuyRelic(session, shop, snapshot.Salvage)
            ?? TryBuyItem(session, shop, snapshot.Salvage)
            ?? TryRemoveCard(session, shop, snapshot)
            ?? TryReroll(session, shop, snapshot.Salvage)
            ?? RunPolicy.Do(session.LeaveShop(), "leave shop");
    }

    private string? TryBuyCard(RunSession session, ShopState shop, int salvage)
    {
        ShopCardOffer? offer = shop.Cards.FirstOrDefault(o => !o.IsPurchased && o.Price <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Card)
            ? RunPolicy.Do(session.BuyShopCard(offer.OfferIndex), RunPolicy.Describe($"buy card {offer.CardDefId} #{offer.OfferIndex}"))
            : null;
    }

    private string? TryBuyRelic(RunSession session, ShopState shop, int salvage)
    {
        ShopRelicOffer? offer = shop.Relics.FirstOrDefault(o => !o.IsPurchased && o.Price <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Relic)
            ? RunPolicy.Do(session.BuyShopRelic(offer.OfferIndex), RunPolicy.Describe($"buy relic {offer.RelicDefId} #{offer.OfferIndex}"))
            : null;
    }

    private string? TryBuyItem(RunSession session, ShopState shop, int salvage)
    {
        ShopItemOffer? offer = (shop.Items ?? []).FirstOrDefault(o => !o.IsPurchased && o.Price <= salvage);
        return offer is not null && _boughtThisVisit.Add(ShopPurchaseKind.Item)
            ? RunPolicy.Do(session.BuyShopItem(offer.OfferIndex), RunPolicy.Describe($"buy item {offer.ItemDefId} #{offer.OfferIndex}"))
            : null;
    }

    private static string? TryRemoveCard(RunSession session, ShopState shop, RunSnapshot snapshot)
    {
        bool canRemove = !shop.CardRemovalUsed &&
            snapshot.Salvage >= shop.CardRemovalPrice &&
            snapshot.Deck.Count > RunAggregate.MinimumDeckSize;
        if (!canRemove)
        {
            return null;
        }

        RunCardSnapshot removed = snapshot.Deck.FirstOrDefault(c => c.Rarity == CardRarity.Starter) ?? snapshot.Deck[0];
        return RunPolicy.Do(session.RemoveShopCard(removed.RunCardId), RunPolicy.Describe($"remove card {removed.RunCardId}"));
    }

    private static string? TryReroll(RunSession session, ShopState shop, int salvage) =>
        shop.RerollCount == 0 && salvage >= shop.RerollPrice
            ? RunPolicy.Do(session.RerollShop(), "reroll")
            : null;

    private void StartVisitIfNew(RunSnapshot snapshot)
    {
        (int, MapNodeId?) visit = (snapshot.ActNumber, snapshot.CurrentNodeId);
        if (visit != _visit)
        {
            _visit = visit;
            _boughtThisVisit.Clear();
        }
    }
}
