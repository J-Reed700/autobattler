using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// A run played from its first node to its end through battles, rewards, forge camps, markets and shrines. The
/// <see cref="FullRunFixture"/> plays it once; each test asks about one thing the run did.
/// </summary>
public sealed class FullRunTests : IClassFixture<FullRunFixture>
{
    private readonly FullRunFixture _run;

    public FullRunTests(FullRunFixture run) => _run = run;

    [Fact]
    public void TheSeedSearchPlansARouteThroughTheFirstAct()
    {
        Assert.NotEmpty(_run.Plan.FirstActPath);
    }

    [Fact]
    public void TheRunWinsBattlesAndClaimsTheirRewards()
    {
        Assert.True(_run.Visits.ClaimedBattleReward, "Expected to complete at least one battle and claim rewards.");
    }

    [Fact]
    public void TheRunVisitsAForgeCamp()
    {
        Assert.True(_run.Visits.VisitedForge, "Expected to visit at least one ForgeCamp node.");
    }

    [Fact]
    public void TheRunVisitsAVoidMarket()
    {
        Assert.True(_run.Visits.VisitedMarket, "Expected to visit at least one VoidMarket node.");
    }

    [Fact]
    public void TheRunVisitsAnAnomalyShrine()
    {
        Assert.True(_run.Visits.VisitedShrine, "Expected to visit at least one AnomalyShrine node.");
    }

    [Fact]
    public void TheRunEndsInVictoryOrDefeat()
    {
        Assert.True(
            _run.FinalPhase is RunPhase.Victory or RunPhase.Defeat,
            $"Expected terminal run phase Victory or Defeat, got {_run.FinalPhase}.");
    }

    [Fact]
    public void AnEndedRunLeavesNoSaveBehind()
    {
        Assert.Equal(SaveLoadStatus.NotFound, _run.SaveStatus);
        Assert.False(_run.SaveFileExists);
    }
}
