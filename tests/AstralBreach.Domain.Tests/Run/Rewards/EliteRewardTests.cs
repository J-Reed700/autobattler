using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>The reward a won elite opens, after a skirmish already won: its salvage, its card choices and the relic it offers.</summary>
public sealed class EliteRewardTests
{
    private readonly RunAggregate _run;

    public EliteRewardTests()
    {
        ActMap map = TestMaps.SkirmishEliteBoss();
        _run = Start(VanguardWorld.Commander(), map, 777UL, VanguardWorld.Content(VanguardWorld.Commander(), map));
        WinTheSkirmishAndReturnToTheMap();
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 72, NoCosmetics));
    }

    [Fact]
    public void AWonEliteOpensTheRewardPaysItsSalvageAndCountsTheElite()
    {
        Assert.Equal(RunPhase.BattleReward, _run.Phase);
        Assert.Equal(80 + BattleSalvage.SkirmishReward + BattleSalvage.EliteReward, _run.Salvage);
        Assert.Equal(2, _run.BattlesWon);
        Assert.Equal(1, _run.ElitesDefeated);
    }

    [Fact]
    public void AWonEliteOffersThreeCardsAndARelicTheRunDoesNotHold()
    {
        Assert.NotNull(_run.PendingReward);
        Assert.Equal(3, _run.PendingReward.CardDraft.Choices.Count);
        Assert.NotNull(_run.PendingReward.MajorSpoils.Relic);
        Assert.DoesNotContain(_run.PendingReward.MajorSpoils.Relic.Value, _run.Relics);
    }

    [Fact]
    public void TheOfferedRelicIsClaimedIntoTheRunsRelics()
    {
        RelicDefId offeredRelic = _run.PendingReward!.MajorSpoils.Relic!.Value;

        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());
        Assert.Contains(offeredRelic, _run.Relics);
        Assert.True(_run.PendingReward.MajorSpoils.RelicClaimed);
    }

    [Fact]
    public void TheRelicCanBeClaimedOnlyOnce()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());

        Assert.Equal(RunOperationError.RelicAlreadyClaimed, _run.ClaimRewardRelic());
    }

    [Fact]
    public void FinishingTheEliteRewardReturnsToTheMap()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());

        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }

    private void WinTheSkirmishAndReturnToTheMap()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 85, NoCosmetics));
        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(_run.PendingReward!.CardDraft.Choices[0]));
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
    }
}
