using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Trading at the open Void Market: buying each offer at most once, rerolling the stock, removing one deck card per
/// visit, and leaving. Nothing is bought on credit.
/// </summary>
internal static class ShopTransactions
{
    public static RunChange BuyCard(RunState state, RunContent content, int offerIndex) => InShop(state, shop =>
    {
        int listIndex = ListIndex(shop.Cards, offerIndex, static offer => offer.OfferIndex);
        if (listIndex < 0)
        {
            return RunChange.Refused(RunOperationError.InvalidOfferIndex);
        }

        ShopCardOffer offer = shop.Cards[listIndex];
        RunOperationError refusal = PurchaseRefusal(state, offer.IsPurchased, offer.Price);
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(DraftedCards.JoiningAtTier(state.Paying(offer.Price), content, offer.CardDefId, offer.UpgradeLevel, offer.StartingTier)
                .In(new ShopRoom(shop with { Cards = Replaced(shop.Cards, listIndex, offer with { IsPurchased = true }) })));
    });

    public static RunChange BuyRelic(RunState state, int offerIndex) => InShop(state, shop =>
    {
        int listIndex = ListIndex(shop.Relics, offerIndex, static offer => offer.OfferIndex);
        if (listIndex < 0)
        {
            return RunChange.Refused(RunOperationError.InvalidOfferIndex);
        }

        ShopRelicOffer offer = shop.Relics[listIndex];
        RunOperationError refusal = PurchaseRefusal(state, offer.IsPurchased, offer.Price);
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state.Paying(offer.Price) with { Loadout = state.Loadout.Gaining(offer.RelicDefId) })
                .In(new ShopRoom(shop with { Relics = Replaced(shop.Relics, listIndex, offer with { IsPurchased = true }) })));
    });

    public static RunChange BuyItem(RunState state, int offerIndex) => InShop(state, shop =>
    {
        int listIndex = ListIndex(shop.Items, offerIndex, static offer => offer.OfferIndex);
        if (listIndex < 0)
        {
            return RunChange.Refused(RunOperationError.InvalidOfferIndex);
        }

        ShopItemOffer offer = shop.Items[listIndex];
        RunOperationError refusal = PurchaseRefusal(state, offer.IsPurchased, offer.Price);
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state.Paying(offer.Price) with { Loadout = state.Loadout.Stashing(offer.ItemDefId) })
                .In(new ShopRoom(shop with { Items = Replaced(shop.Items, listIndex, offer with { IsPurchased = true }) })));
    });

    public static RunChange Reroll(RunState state, RunContent content) => InShop(state, shop =>
    {
        if (!state.Resources.CanAfford(shop.RerollPrice))
        {
            return RunChange.Refused(RunOperationError.InsufficientSalvage);
        }

        (RunState restockedState, ShopState restocked) = ShopStock.Restock(state.Paying(shop.RerollPrice), content, shop);
        return RunChange.To(restockedState.In(new ShopRoom(restocked)));
    });

    /// <summary>The removed card's items go back to the stash.</summary>
    public static RunChange RemoveCard(RunState state, RunCardId runCardId) => InShop(state, shop =>
    {
        RunOperationError refusal = shop.CardRemovalUsed ? RunOperationError.CardRemovalAlreadyUsed
            : !state.Deck.CanLoseCard ? RunOperationError.DeckAtMinimumSize
            : !state.Resources.CanAfford(shop.CardRemovalPrice) ? RunOperationError.InsufficientSalvage
            : RunOperationError.None;
        if (refusal != RunOperationError.None)
        {
            return RunChange.Refused(refusal);
        }

        return state.Deck.Find(runCardId) is { } card
            ? RunChange.To((state.Paying(shop.CardRemovalPrice) with
            {
                Loadout = state.Loadout.StashingAll(card.EquippedItemIds),
                Deck = state.Deck.Removing(card)
            }).In(new ShopRoom(shop with { CardRemovalUsed = true })))
            : RunChange.Refused(RunOperationError.RunCardNotFound);
    });

    public static RunChange Leave(RunState state) => state.Position.Phase == RunPhase.VoidMarket
        ? RunChange.To(state.BackOnMap())
        : RunChange.Refused(RunOperationError.WrongPhase);

    private static RunChange InShop(RunState state, Func<ShopState, RunChange> transaction) =>
        state.Position.Room is ShopRoom room ? transaction(room.Shop) : RunChange.Refused(RunOperationError.NoActiveShop);

    private static RunOperationError PurchaseRefusal(RunState state, bool isPurchased, int price) =>
        isPurchased ? RunOperationError.OfferAlreadyPurchased
        : !state.Resources.CanAfford(price) ? RunOperationError.InsufficientSalvage
        : RunOperationError.None;

    /// <summary>Where in <paramref name="offers"/> the offer numbered <paramref name="offerIndex"/> is; -1 when none is.</summary>
    private static int ListIndex<TOffer>(IReadOnlyList<TOffer> offers, int offerIndex, Func<TOffer, int> number)
    {
        for (int i = 0; i < offers.Count; i++)
        {
            if (number(offers[i]) == offerIndex)
            {
                return i;
            }
        }

        return -1;
    }

    private static ImmutableArray<TOffer> Replaced<TOffer>(IReadOnlyList<TOffer> offers, int listIndex, TOffer offer) =>
        ImmutableArray.CreateRange(offers).SetItem(listIndex, offer);
}
