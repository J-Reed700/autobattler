using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Copies the Domain state of the run's current phase (reward, shop, vault, armory, act transition) into snapshots. The
/// shop's carries the run's answers to it: which of its prices the Salvage covers, whether the deck can lose a card to
/// the purge, and the discount the owned relics give. The reward's says which major spoil a claim forfeited, which the
/// battle offers, and whether they are settled.
/// </summary>
internal static class RunPhaseStateMapper
{
    public static BattleRewardSnapshot ToSnapshot(BattleRewardState reward, IContentCatalog catalog)
    {
        CardDraft cards = reward.CardDraft;
        return new BattleRewardSnapshot(
            reward.SalvageReward,
            [.. cards.Choices.Select((cardId, index) => Offer(cardId, cards.UpgradeLevel(index), cards.StartingTier(index), catalog))],
            cards.Claimed,
            ToSnapshot(reward.MajorSpoils),
            reward.CosmeticReward);
    }

    public static ShopSnapshot ToSnapshot(ShopState shop, RunAggregate run, IContentCatalog catalog) => new(
        [.. shop.Cards.Select(o => new ShopCardOfferSnapshot(
            o.OfferIndex,
            Offer(o.CardDefId, o.UpgradeLevel, o.StartingTier, catalog),
            Price(o.Price, run),
            o.IsPurchased,
            o.IsExotic))],
        [.. shop.Relics.Select(o => new ShopRelicOfferSnapshot(o.OfferIndex, o.RelicDefId, Price(o.Price, run), o.IsPurchased))],
        [.. shop.Items.Select(o => new ShopItemOfferSnapshot(o.OfferIndex, o.ItemDefId, Price(o.Price, run), o.IsPurchased))],
        new ShopCardRemovalSnapshot(Price(shop.CardRemovalPrice, run), shop.CardRemovalUsed, run.DeckCanLoseCard),
        Price(shop.RerollPrice, run),
        shop.RerollCount,
        run.ShopPricing.Discount);

    public static VaultCacheSnapshot ToSnapshot(VaultCacheState vault) =>
        new(vault.OfferedItemId, vault.OfferedRelicId, vault.SalvageOffer);

    public static ArmoryRelaySnapshot ToSnapshot(ArmoryRelayState armory, IContentCatalog catalog) => new(
        [.. armory.GearChoices],
        [.. armory.RequisitionCards.Select(cardId => Offer(cardId, armory.RequisitionUpgradeLevel, ArmoryRelayState.RequisitionStartingTier, catalog))]);

    public static ActTransitionSnapshot ToSnapshot(ActTransitionState transition) => new(
        transition.CompletedActNumber,
        transition.NextActNumber,
        new ActTransitionAwardsSnapshot(
            transition.Awards.SalvageAwarded,
            transition.Awards.HpRestored,
            transition.Awards.MaxHpBonus,
            transition.Awards.AwakenedBounty is { } bounty ? new AwakenedBountySnapshot(bounty.RelicId, bounty.Salvage) : null),
        [.. transition.RelicChoices],
        transition.ClaimedRelicId,
        transition.CosmeticReward,
        new ActTransitionThresholdSnapshot(transition.Kind, transition.CanExtract));

    private static ShopPriceSnapshot Price(int price, RunAggregate run) => new(price, run.CanAfford(price));

    private static MajorSpoilsSnapshot ToSnapshot(MajorSpoils spoils) => new(
        spoils.Relic is { } relic ? new ClaimableRewardSnapshot<RelicDefId>(relic, spoils.RelicClaimed, IsForfeited(spoils.RelicRefusal)) : null,
        spoils.Item is { } item ? new ClaimableRewardSnapshot<ItemDefId>(item, spoils.ItemClaimed, IsForfeited(spoils.ItemRefusal)) : null,
        spoils.AllowBoth,
        OfferOf(spoils),
        IsSettled(spoils));

    /// <summary>A major spoil is forfeited when the one claim the battle allows went to the other.</summary>
    private static bool IsForfeited(RunOperationError refusal) => refusal == RunOperationError.MajorSpoilAlreadyChosen;

    /// <summary>The major spoils are settled once neither can be claimed any more, whatever the reason.</summary>
    private static bool IsSettled(MajorSpoils spoils) =>
        spoils.RelicRefusal != RunOperationError.None && spoils.ItemRefusal != RunOperationError.None;

    private static MajorSpoilsOffer OfferOf(MajorSpoils spoils) =>
        spoils.Relic is null || spoils.Item is null ? MajorSpoilsOffer.AtMostOne
        : spoils.AllowBoth ? MajorSpoilsOffer.Both
        : MajorSpoilsOffer.EitherOne;

    private static OfferedCardSnapshot Offer(CardDefId cardId, int upgradeLevel, int startingTier, IContentCatalog catalog) =>
        new(cardId, upgradeLevel, startingTier, CostAt(cardId, upgradeLevel, catalog), catalog.GetCard(cardId).IsHero(catalog.Units));

    private static EnergyCostSnapshot CostAt(CardDefId cardId, int upgradeLevel, IContentCatalog catalog) =>
        EnergyCostMapper.AtUpgradeLevel(catalog.GetCard(cardId), upgradeLevel);
}
