using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The rules the Void Market, the act transition and the vault keep; see <see cref="RunRestoreRules"/>. The armory's
/// only rule is its requisition's upgrade level, in <see cref="RunUpgradeLevelRules"/>.
/// </summary>
internal static class RunRoomRules
{
    /// <exception cref="UnreachableStateException">A room's state breaks one of the rules.</exception>
    public static void Check(RunMemento memento)
    {
        if (memento.Position.Room.ActiveShop is { } shop)
        {
            CheckShop(shop);
        }

        if (memento.Position.Room.PendingActTransition is { } transition)
        {
            CheckTransition(transition, memento.Position.ActNumber, memento.Loadout.Relics);
        }

        if (memento.Position.Room.ActiveVault is { } vault)
        {
            UnreachableStateException.ThrowUnless(
                vault.SalvageOffer >= 0,
                $"Saved vault offers {vault.SalvageOffer} Salvage; a cache never takes Salvage away.");
        }
    }

    /// <summary>
    /// Every price goes through the shop's pricing, which never asks less than <see cref="ShopPricing.MinimumPrice"/>.
    /// Each offer is numbered by its place in its list, and a reroll keeps the numbers. Only the card in
    /// <see cref="ShopState.ExoticCardSlot"/> is drawn from other factions.
    /// </summary>
    private static void CheckShop(ShopState shop)
    {
        CheckOffers(shop.Cards, static offer => (offer.OfferIndex, offer.Price), "card");
        foreach (ShopCardOffer offer in shop.Cards)
        {
            UnreachableStateException.ThrowUnless(
                !offer.IsExotic || offer.OfferIndex == ShopState.ExoticCardSlot,
                $"Saved Void Market card offer {offer.OfferIndex} is exotic; only offer {ShopState.ExoticCardSlot} is.");
        }

        CheckOffers(shop.Relics, static offer => (offer.OfferIndex, offer.Price), "relic");
        CheckOffers(shop.Items, static offer => (offer.OfferIndex, offer.Price), "item");
        RequireShopPrice(shop.CardRemovalPrice, "card removal");
        RequireShopPrice(shop.RerollPrice, "reroll");
        UnreachableStateException.ThrowUnless(
            shop.RerollCount >= 0,
            $"Saved Void Market has been rerolled {shop.RerollCount} times; the count only counts up.");
    }

    private static void CheckOffers<TOffer>(IReadOnlyList<TOffer> offers, Func<TOffer, (int OfferIndex, int Price)> read, string kind)
    {
        for (int position = 0; position < offers.Count; position++)
        {
            (int offerIndex, int price) = read(offers[position]);
            UnreachableStateException.ThrowUnless(
                offerIndex == position,
                $"Saved Void Market {kind} offer {position} is numbered {offerIndex}; offers are numbered by their place.");
            RequireShopPrice(price, $"{kind} offer {offerIndex}");
        }
    }

    private static void RequireShopPrice(int price, string item) =>
        UnreachableStateException.ThrowUnless(
            price >= ShopPricing.MinimumPrice,
            $"Saved Void Market asks {price} Salvage for its {item}; it never asks less than {ShopPricing.MinimumPrice}.");

    /// <summary>
    /// Beating the boss of any act before the last opens the transition to the next act, paying out Salvage, healing and
    /// raising max HP. Only one of the offered relics can be claimed.
    /// </summary>
    private static void CheckTransition(ActTransitionState transition, int actNumber, IReadOnlyList<RelicDefId> ownedRelics)
    {
        UnreachableStateException.ThrowUnless(
            RunActs.HasNext(actNumber),
            $"Saved run is in a transition in Act {actNumber}; beating the last act's boss wins the run instead.");
        UnreachableStateException.ThrowUnless(
            transition.CompletedActNumber == actNumber,
            $"Saved transition completes Act {transition.CompletedActNumber} in Act {actNumber}; it completes the act the run is in.");
        UnreachableStateException.ThrowUnless(
            transition.NextActNumber == actNumber + 1,
            $"Saved transition leads to Act {transition.NextActNumber} from Act {actNumber}; it leads to the next act.");
        RequireAwardNotNegative(transition.Awards.SalvageAwarded, "Salvage");
        RequireAwardNotNegative(transition.Awards.HpRestored, "HP");
        RequireAwardNotNegative(transition.Awards.MaxHpBonus, "max HP");
        UnreachableStateException.ThrowUnless(
            transition.ClaimedRelicId is not { } claimed || transition.RelicChoices.Contains(claimed),
            $"Saved transition has relic {transition.ClaimedRelicId} claimed, which it didn't offer.");
        UnreachableStateException.ThrowUnless(
            transition.Awards.BonusRelicId is not { } bonus || ownedRelics.Contains(bonus),
            $"Saved transition records bonus relic {transition.Awards.BonusRelicId}, which the run does not own.");
    }

    private static void RequireAwardNotNegative(int award, string what) =>
        UnreachableStateException.ThrowUnless(award >= 0, $"Saved transition awards {award} {what}; a transition never takes {what} away.");
}
