using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class RunScoreEvaluatorTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly JsonContentCatalog Catalog = ShippedContent.Catalog;

    [Fact]
    public void EvaluatesRunSnapshotIdenticallyToMetaProgressionHistoryEntry()
    {
        RunSession session = RunSession.StartNewRun(
            new NewRunRequest(Vaelis, BattleModeKind.TacticalClash, 0x5EED1001UL, 0),
            PushoverContent.Load(),
            new BattleFactory(PushoverContent.Load()),
            new InMemoryRunRepository());
        RunAutopilot.Play(session, new RunPolicy(1));
        RunSnapshot snap = session.GetSnapshot();

        RunScoreSnapshot direct = RunScoreEvaluator.Evaluate(snap);

        MetaProgression meta = MetaProgression.Unsaved(Catalog);
        meta.RecordFinishedRun(session, new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        RunHistorySnapshot recorded = Assert.Single(meta.GetSnapshot().RecentRuns);

        Assert.Equivalent(recorded.Score, direct, strict: true);
    }

    [Fact]
    public void DelegatesHullIntegrityPercentAndBossesDefeatedToDomain()
    {
        var perf = new RunPerformanceSnapshot(60, 80, 100, 12, 1, 0, 1);
        var act2Loss = new RunOutcomeSnapshot(false, ActReached: 2, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 9);
        var victory = new RunOutcomeSnapshot(true, ActReached: 3, BattlesWon: 12, ElitesDefeated: 3, FloorsCleared: 21);

        Assert.Equal(75, RunScoreEvaluator.HullIntegrityPercent(perf));
        Assert.Equal(1, RunScoreEvaluator.BossesDefeated(act2Loss));
        Assert.Equal(3, RunScoreEvaluator.BossesDefeated(victory));
    }
}
