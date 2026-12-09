using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests;

/// <summary>The act transition's snapshot says what an awakened boss's bounty paid, as the Domain paid it.</summary>
public sealed class AwakenedBountySnapshotTests
{
    [Fact]
    public void ABountyThatGrantedARelicNamesIt()
    {
        var relic = new RelicDefId("relic_bounty");
        var bounty = new AwakenedBossBounty(relic);

        Assert.Equal(new AwakenedBountySnapshot(relic, bounty.Salvage), AwardsPaying(bounty).AwakenedBounty);
    }

    [Fact]
    public void ABountyPaidInSalvageCarriesTheSalvage()
    {
        var bounty = new AwakenedBossBounty(RelicId: null);
        Assert.NotEqual(0, bounty.Salvage);

        Assert.Equal(new AwakenedBountySnapshot(RelicId: null, bounty.Salvage), AwardsPaying(bounty).AwakenedBounty);
    }

    [Fact]
    public void ABossLeftAsleepPaidNoBounty()
    {
        Assert.Null(AwardsPaying(bounty: null).AwakenedBounty);
    }

    private static ActTransitionAwardsSnapshot AwardsPaying(AwakenedBossBounty? bounty) =>
        RunPhaseStateMapper.ToSnapshot(new ActTransitionState(
            CompletedActNumber: 1,
            NextActNumber: 2,
            new ActTransitionAwards(SalvageAwarded: 40, HpRestored: 30, MaxHpBonus: 10, bounty),
            RelicChoices: [],
            ClaimedRelicId: null,
            CosmeticReward: null)).Awards;
}
