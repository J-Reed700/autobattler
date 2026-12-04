using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Reward;

public sealed class SpoilsHeadingTests
{
    [Fact]
    public void AnApexVictoryClaimsBoth()
    {
        Assert.Equal(
            new SpoilsHeading("APEX ELITE VICTORY — CLAIM BOTH RELIC AND CYBERNETIC GEAR", BattleTone.EnemyAccent),
            SpoilsHeading.For(Spoils(MajorSpoilsOffer.Both, settled: false)));
    }

    [Fact]
    public void AnEliteVictoryOffersAChoice()
    {
        Assert.Equal(
            new SpoilsHeading("ELITE SPOILS — CHOOSE 1: RELIC OR CYBERNETIC GEAR", BattleTone.AccentBrass),
            SpoilsHeading.For(Spoils(MajorSpoilsOffer.EitherOne, settled: false)));
    }

    [Fact]
    public void AMadeChoiceSaysTheSpoilIsClaimed()
    {
        Assert.Equal(
            new SpoilsHeading("ELITE SPOIL CLAIMED", BattleTone.AccentBrass),
            SpoilsHeading.For(Spoils(MajorSpoilsOffer.EitherOne, settled: true)));
    }

    [Fact]
    public void ASingleSpoilHasNoHeading()
    {
        Assert.Null(SpoilsHeading.For(Spoils(MajorSpoilsOffer.AtMostOne, settled: false)));
    }

    [Fact]
    public void AnUnknownOfferThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SpoilsHeading.For(Spoils((MajorSpoilsOffer)999, settled: false)));
    }

    private static MajorSpoilsSnapshot Spoils(MajorSpoilsOffer offer, bool settled) => new(
        new ClaimableRewardSnapshot<RelicDefId>(new RelicDefId("void_reaper"), Claimed: false, Forfeited: false),
        new ClaimableRewardSnapshot<ItemDefId>(new ItemDefId("item_executioners_edge"), Claimed: false, Forfeited: false),
        AllowBoth: offer == MajorSpoilsOffer.Both,
        offer,
        settled);
}
