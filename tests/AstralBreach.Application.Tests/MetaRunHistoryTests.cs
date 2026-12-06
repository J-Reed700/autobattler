using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class MetaRunHistoryTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly JsonContentCatalog Catalog = ShippedContent.Catalog;

    [Fact]
    public void RecordingFinishedRunCapturesStoredScoreHullIntegrityAndStanding()
    {
        RunSession session = RunSession.StartNewRun(
            new NewRunRequest(Vaelis, BattleModeKind.TacticalClash, 0x5EED1001UL, 0),
            PushoverContent.Load(),
            new BattleFactory(PushoverContent.Load()),
            new InMemoryRunRepository());
        RunAutopilot.Play(session, new RunPolicy(1));
        RunSnapshot snap = session.GetSnapshot();

        MetaProgression meta = MetaProgression.Unsaved(Catalog);
        meta.RecordFinishedRun(session, new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));

        RunStandingSnapshot standing = meta.StandingOf(snap.Settings.RunId);
        RunHistorySnapshot recorded = Assert.Single(meta.GetSnapshot().RecentRuns);
        Assert.Equal(snap.Settings.RunId, standing.RunId);
        Assert.Equal(1, standing.LeaderboardRank);
        Assert.Equivalent(recorded.Score, standing.Score, strict: true);
        Assert.Equal(
            RunScoreCalculator.HullIntegrityPercent(
                new RunPerformance(snap.Commander.CurrentHp, snap.Commander.MaxHp, 0, 1, 0, 0, 0)),
            recorded.Telemetry.Performance.Hull.IntegrityPercent);
    }

    [Fact]
    public void StandingOfUnknownRunThrowsKeyNotFound()
    {
        MetaProgression meta = MetaProgression.Unsaved(Catalog);

        Assert.Throws<KeyNotFoundException>(() => meta.StandingOf(new RunId("nonexistent")));
    }
}
