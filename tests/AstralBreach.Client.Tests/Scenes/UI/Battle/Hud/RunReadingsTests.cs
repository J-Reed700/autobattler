using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class RunReadingsTests
{
    private readonly RunSnapshot _run = TestRuns.Start(ShippedContent.Catalog).GetSnapshot();

    [Fact]
    public void AnEarlyActReadsPlainlyAndARunAtNoDepthShowsNone()
    {
        RunSnapshot run = _run with { Progress = _run.Progress with { ActNumber = 2, TotalActs = 3 } };

        Assert.Equal(new RunReadings("2/3", BattleTone.TextPrimary, Depth: null), RunReadings.For(run));
    }

    [Theory]
    [InlineData(3, 3)]
    [InlineData(4, 4)]
    public void TheRunsFinalActReadsInBrass(int act, int totalActs)
    {
        RunSnapshot run = _run with { Progress = _run.Progress with { ActNumber = act, TotalActs = totalActs } };

        Assert.Equal(BattleTone.AccentBrass, RunReadings.For(run).ActTone);
    }

    [Fact]
    public void AnActBeforeTheRunsLastReadsPlainly()
    {
        RunSnapshot run = _run with { Progress = _run.Progress with { ActNumber = 3, TotalActs = 4 } };

        Assert.Equal(new RunReadings("3/4", BattleTone.TextPrimary, Depth: null), RunReadings.For(run));
    }

    [Fact]
    public void ARunInTheBreachReadsItsDepth()
    {
        RunSnapshot run = _run with { Settings = _run.Settings with { BreachDepth = 4 } };

        Assert.Equal(RunTelemetryMapper.Depth(4), RunReadings.For(run).Depth);
    }
}
