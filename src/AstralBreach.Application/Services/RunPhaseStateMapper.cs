using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies the Domain state of the run's current phase (reward, shop, vault, armory, act transition) into snapshots.</summary>
internal static class RunPhaseStateMapper
{
    public static BattleRewardSnapshot ToSnapshot(BattleRewardState reward, IContentCatalog catalog)
    {
        CardDraft cards = reward.CardDraft;
        MajorSpoils spoils = reward.MajorSpoils;
        return new BattleRewardSnapshot(
            reward.SalvageReward,
            [.. cards.Choices.Select((cardId, index) => Offer(cardId, cards.UpgradeLevel(index), catalog))],
            cards.Claimed,
            spoils.Relic is { } relic ? new ClaimableRewardSnapshot<RelicDefId>(relic, spoils.RelicClaimed) : null,
            spoils.Item is { } item ? new ClaimableRewardSnapshot<ItemDefId>(item, spoils.ItemClaimed) : null,
            reward.CosmeticReward,
            spoils.AllowBoth);
    }

    public static ShopSnapshot ToSnapshot(ShopState shop, IContentCatalog catalog) => new(
        [.. shop.Cards.Select(o => new ShopCardOfferSnapshot(
            o.OfferIndex, o.CardDefId, o.Price, o.IsPurchased, o.IsExotic, o.UpgradeLevel, CostAt(o.CardDefId, o.UpgradeLevel, catalog)))],
        [.. shop.Relics.Select(o => new ShopRelicOfferSnapshot(o.OfferIndex, o.RelicDefId, o.Price, o.IsPurchased))],
        [.. shop.Items.Select(o => new ShopItemOfferSnapshot(o.OfferIndex, o.ItemDefId, o.Price, o.IsPurchased))],
        shop.CardRemovalPrice,
        shop.CardRemovalUsed,
        shop.RerollPrice,
        shop.RerollCount);

    public static VaultCacheSnapshot ToSnapshot(VaultCacheState vault) =>
        new(vault.OfferedItemId, vault.OfferedRelicId, vault.SalvageOffer);

    public static ArmoryRelaySnapshot ToSnapshot(ArmoryRelayState armory, IContentCatalog catalog) => new(
        [.. armory.GearChoices],
        [.. armory.RequisitionCards.Select(cardId => Offer(cardId, armory.RequisitionUpgradeLevel, catalog))]);

    public static ActTransitionSnapshot ToSnapshot(ActTransitionState transition) => new(
        transition.CompletedActNumber,
        transition.NextActNumber,
        new ActTransitionAwardsSnapshot(transition.Awards.SalvageAwarded, transition.Awards.HpRestored, transition.Awards.MaxHpBonus),
        [.. transition.RelicChoices],
        transition.ClaimedRelicId,
        transition.CosmeticReward);

    private static OfferedCardSnapshot Offer(CardDefId cardId, int upgradeLevel, IContentCatalog catalog) =>
        new(cardId, upgradeLevel, CostAt(cardId, upgradeLevel, catalog));

    private static EnergyCostSnapshot CostAt(CardDefId cardId, int upgradeLevel, IContentCatalog catalog) =>
        EnergyCostMapper.AtUpgradeLevel(catalog.GetCard(cardId), upgradeLevel);
}
