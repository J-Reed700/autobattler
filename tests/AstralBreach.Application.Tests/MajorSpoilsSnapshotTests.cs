using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The reward snapshot answers the relic-or-item rule from the run's own refusals: which major spoil is forfeited, which
/// choice the two make, and whether any is left to claim. A screen reads these instead of working the rule out itself.
/// </summary>
public sealed class MajorSpoilsSnapshotTests
{
    private static readonly RelicDefId Relic = new("relic_test");
    private static readonly ItemDefId Item = new("item_test");

    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void ABattleWithoutMajorSpoilsHasNoneLeftToClaim()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(null, false, null, false, AllowBoth: false));

        Assert.Null(spoils.Relic);
        Assert.Null(spoils.Item);
        Assert.Equal(MajorSpoilsOffer.AtMostOne, spoils.Offer);
        Assert.True(spoils.Settled);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ALoneRelicIsLeftToClaimUntilItIsClaimed(bool claimed)
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, claimed, null, false, AllowBoth: false));

        Assert.Equal(new ClaimableRewardSnapshot<RelicDefId>(Relic, claimed, Forfeited: false), spoils.Relic);
        Assert.Equal(MajorSpoilsOffer.AtMostOne, spoils.Offer);
        Assert.Equal(claimed, spoils.Settled);
    }

    [Fact]
    public void ALoneItemIsLeftToClaimUntilItIsClaimed()
    {
        MajorSpoilsSnapshot open = Snapshot(new MajorSpoils(null, false, Item, false, AllowBoth: false));
        MajorSpoilsSnapshot taken = Snapshot(new MajorSpoils(null, false, Item, true, AllowBoth: false));

        Assert.Equal(new ClaimableRewardSnapshot<ItemDefId>(Item, false, Forfeited: false), open.Item);
        Assert.False(open.Settled);
        Assert.True(taken.Settled);
    }

    [Fact]
    public void TwoExclusiveSpoilsOfferEitherOneAndNeitherIsForfeitedBeforeAClaim()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, false, Item, false, AllowBoth: false));

        Assert.Equal(MajorSpoilsOffer.EitherOne, spoils.Offer);
        Assert.False(spoils.Relic!.Forfeited);
        Assert.False(spoils.Item!.Forfeited);
        Assert.False(spoils.Settled);
    }

    [Fact]
    public void ClaimingTheRelicForfeitsTheExclusiveItemAndSettlesTheSpoils()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, true, Item, false, AllowBoth: false));

        Assert.Equal(new ClaimableRewardSnapshot<RelicDefId>(Relic, true, Forfeited: false), spoils.Relic);
        Assert.Equal(new ClaimableRewardSnapshot<ItemDefId>(Item, false, Forfeited: true), spoils.Item);
        Assert.True(spoils.Settled);
    }

    [Fact]
    public void ClaimingTheItemForfeitsTheExclusiveRelicAndSettlesTheSpoils()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, false, Item, true, AllowBoth: false));

        Assert.Equal(new ClaimableRewardSnapshot<RelicDefId>(Relic, false, Forfeited: true), spoils.Relic);
        Assert.Equal(new ClaimableRewardSnapshot<ItemDefId>(Item, true, Forfeited: false), spoils.Item);
        Assert.True(spoils.Settled);
    }

    [Fact]
    public void AnApexBattleOffersBothAndForfeitsNeitherAfterOneClaim()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, true, Item, false, AllowBoth: true));

        Assert.Equal(MajorSpoilsOffer.Both, spoils.Offer);
        Assert.False(spoils.Item!.Forfeited);
        Assert.False(spoils.Settled);
    }

    [Fact]
    public void AnApexBattleSettlesItsSpoilsOnceBothAreClaimed()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, true, Item, true, AllowBoth: true));

        Assert.Equal(MajorSpoilsOffer.Both, spoils.Offer);
        Assert.True(spoils.Settled);
    }

    [Fact]
    public void AnApexBattleThatDroppedOneSpoilHasNothingToChooseBetween()
    {
        MajorSpoilsSnapshot spoils = Snapshot(new MajorSpoils(Relic, false, null, false, AllowBoth: true));

        Assert.True(spoils.AllowBoth);
        Assert.Equal(MajorSpoilsOffer.AtMostOne, spoils.Offer);
        Assert.False(spoils.Settled);
    }

    private MajorSpoilsSnapshot Snapshot(MajorSpoils spoils) =>
        RunPhaseStateMapper.ToSnapshot(new BattleRewardState(25, new CardDraft([], [], [], Claimed: false), spoils, CosmeticReward: null), _catalog).MajorSpoils;
}
