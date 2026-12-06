using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>Covers itemized score calculation, all 8 feats and their boundaries, multipliers, grades, and tie-breaking.</summary>
public sealed class RunScoreCalculatorTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CardDefId SampleCard = new("card_test");
    private static readonly RelicDefId SampleRelic = new("relic_test");
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly ImmutableArray<(string Name, RunScoreFeatKind Feat, Func<RunHistoryEntry> Build)> EarnedFeatCases =
    [
        ("ApexDepthClear", RunScoreFeatKind.ApexDepthClear, static () => BaseWin() with { Identity = BaseWin().Identity with { BreachDepth = 5 } }),
        ("UnbrokenHull", RunScoreFeatKind.UnbrokenHull, static () => BaseWin() with { Performance = BaseWin().Performance with { RemainingHp = 80, MaxHp = 80 } }),
        ("EliteHunter", RunScoreFeatKind.EliteHunter, static () => BaseDefeat() with { Outcome = BaseDefeat().Outcome with { BattlesWon = 6, ElitesDefeated = RunScoreTuning.EliteHunterThreshold } }),
        ("LeanDoctrine", RunScoreFeatKind.LeanDoctrine, static () => WithDeckSize(BaseWin(), RunScoreTuning.LeanDoctrineMaxDeckSize)),
        ("RelicSovereign", RunScoreFeatKind.RelicSovereign, static () => WithRelics(BaseDefeat(), RunScoreTuning.RelicSovereignThreshold)),
        ("MasterForged", RunScoreFeatKind.MasterForged, static () => BaseDefeat() with { Performance = BaseDefeat().Performance with { UpgradedCards = 4, EnchantedCards = 2 } }),
        ("BlitzCommander", RunScoreFeatKind.BlitzCommander, static () => BaseWin() with { Identity = BaseWin().Identity with { Mode = BattleModeKind.RealtimeBlitz } }),
        ("VaultTycoon", RunScoreFeatKind.VaultTycoon, static () => BaseDefeat() with { Performance = BaseDefeat().Performance with { FinalSalvage = RunScoreTuning.VaultTycoonThreshold } })
    ];

    private static readonly ImmutableArray<(string Name, RunScoreFeatKind Feat, Func<RunHistoryEntry> Build)> MissedFeatCases =
    [
        ("ApexDepthClear below max depth", RunScoreFeatKind.ApexDepthClear, static () => BaseWin() with { Identity = BaseWin().Identity with { BreachDepth = 4 } }),
        ("UnbrokenHull 1 HP missing", RunScoreFeatKind.UnbrokenHull, static () => BaseWin() with { Performance = BaseWin().Performance with { RemainingHp = 79, MaxHp = 80 } }),
        ("EliteHunter 1 below threshold", RunScoreFeatKind.EliteHunter, static () => BaseWin() with { Outcome = BaseWin().Outcome with { ElitesDefeated = RunScoreTuning.EliteHunterThreshold - 1 } }),
        ("LeanDoctrine 1 card too large", RunScoreFeatKind.LeanDoctrine, static () => WithDeckSize(BaseWin(), RunScoreTuning.LeanDoctrineMaxDeckSize + 1)),
        ("LeanDoctrine requires victory", RunScoreFeatKind.LeanDoctrine, static () => WithDeckSize(BaseDefeat(), RunScoreTuning.LeanDoctrineMaxDeckSize)),
        ("RelicSovereign 1 relic short", RunScoreFeatKind.RelicSovereign, static () => WithRelics(BaseWin(), RunScoreTuning.RelicSovereignThreshold - 1)),
        ("MasterForged 1 below threshold", RunScoreFeatKind.MasterForged, static () => BaseWin() with { Performance = BaseWin().Performance with { UpgradedCards = 3, EnchantedCards = 2 } }),
        ("BlitzCommander requires victory", RunScoreFeatKind.BlitzCommander, static () => BaseDefeat() with { Identity = BaseDefeat().Identity with { Mode = BattleModeKind.RealtimeBlitz } }),
        ("VaultTycoon 1 salvage short", RunScoreFeatKind.VaultTycoon, static () => BaseWin() with { Performance = BaseWin().Performance with { FinalSalvage = RunScoreTuning.VaultTycoonThreshold - 1 } })
    ];

    public static TheoryData<string> EarnedFeatNames() => new(EarnedFeatCases.Select(static c => c.Name));
    public static TheoryData<string> MissedFeatNames() => new(MissedFeatCases.Select(static c => c.Name));

    [Fact]
    public void EvaluatesAllBaseMasteryLinesAndMultipliesByDepth()
    {
        RunHistoryEntry entry = BaseWin() with
        {
            Identity = BaseWin().Identity with { BreachDepth = 3 },
            Outcome = new RunOutcome(true, 3, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 18),
            Performance = new RunPerformance(75, 100, 81, 16, UpgradedCards: 2, EnchantedCards: 1, EquippedGearCount: 3),
            Build = new RunBuildSummary([SampleRelic, SampleRelic], [.. Enumerable.Repeat(SampleCard, 16)])
        };

        RunScoreBreakdown breakdown = RunScoreCalculator.Evaluate(entry);

        int expectedBase = (18 * RunScoreTuning.PointsPerFloorCleared)
            + (10 * RunScoreTuning.PointsPerBattleWon)
            + (2 * RunScoreTuning.PointsPerEliteDefeated)
            + (RunActs.Total * RunScoreTuning.PointsPerBossDefeated)
            + RunScoreTuning.VictoryBonus
            + (int)Math.Round(75 * (double)RunScoreTuning.MaxHullIntegrityBonus / 100.0)
            + (2 * RunScoreTuning.PointsPerRelic)
            + (2 * RunScoreTuning.PointsPerUpgradedCard)
            + (1 * RunScoreTuning.PointsPerEnchantedCard)
            + (3 * RunScoreTuning.PointsPerEquippedGear)
            + (81 / RunScoreTuning.SalvagePerPoint);

        int expectedTotal = (expectedBase * RunScoreTuning.DepthMultiplierPercents[3]) / 100;
        Assert.Equal(expectedBase, breakdown.BaseAndMasteryPoints);
        Assert.Equal(0, breakdown.FeatPoints);
        Assert.Equal(RunScoreTuning.DepthMultiplierPercents[3], breakdown.DepthMultiplierPercent);
        Assert.Equal(expectedTotal, breakdown.TotalScore);
        Assert.Equal(RunScoreCalculator.GradeFor(expectedTotal), breakdown.Grade);
        Assert.Equal(11, breakdown.Lines.Count);
    }

    [Fact]
    public void DefeatExcludesVictoryAndHullLinesAndCountsOnlyClearedActBosses()
    {
        RunHistoryEntry act2Loss = BaseDefeat();

        RunScoreBreakdown breakdown = RunScoreCalculator.Evaluate(act2Loss);

        Assert.DoesNotContain(breakdown.Lines, static l => l.Kind == RunScoreLineKind.VictoryClear);
        Assert.DoesNotContain(breakdown.Lines, static l => l.Kind == RunScoreLineKind.HullIntegrity);
        Assert.Equal(1, breakdown.Lines.Single(static l => l.Kind == RunScoreLineKind.BossesDefeated).Count);
        Assert.Empty(breakdown.Feats);
    }

    [Theory]
    [MemberData(nameof(EarnedFeatNames))]
    public void AwardsFeatWhenThresholdIsMet(string caseName)
    {
        (_, RunScoreFeatKind expectedFeat, Func<RunHistoryEntry> build) = EarnedFeatCases.Single(c => c.Name == caseName);

        RunScoreBreakdown breakdown = RunScoreCalculator.Evaluate(build());

        Assert.Contains(breakdown.Feats, feat => feat.Kind == expectedFeat && feat.Points > 0);
    }

    [Theory]
    [MemberData(nameof(MissedFeatNames))]
    public void WithholdsFeatJustBelowBoundaryOrWithoutVictory(string caseName)
    {
        (_, RunScoreFeatKind missedFeat, Func<RunHistoryEntry> build) = MissedFeatCases.Single(c => c.Name == caseName);

        RunScoreBreakdown breakdown = RunScoreCalculator.Evaluate(build());

        Assert.DoesNotContain(breakdown.Feats, feat => feat.Kind == missedFeat);
    }

    [Fact]
    public void GradeThresholdsMatchBoundaries()
    {
        Assert.Equal(RunGrade.SPlus, RunScoreCalculator.GradeFor(RunScoreTuning.GradeSPlusMin));
        Assert.Equal(RunGrade.S, RunScoreCalculator.GradeFor(RunScoreTuning.GradeSPlusMin - 1));
        Assert.Equal(RunGrade.S, RunScoreCalculator.GradeFor(RunScoreTuning.GradeSMin));
        Assert.Equal(RunGrade.A, RunScoreCalculator.GradeFor(RunScoreTuning.GradeSMin - 1));
        Assert.Equal(RunGrade.A, RunScoreCalculator.GradeFor(RunScoreTuning.GradeAMin));
        Assert.Equal(RunGrade.B, RunScoreCalculator.GradeFor(RunScoreTuning.GradeAMin - 1));
        Assert.Equal(RunGrade.B, RunScoreCalculator.GradeFor(RunScoreTuning.GradeBMin));
        Assert.Equal(RunGrade.C, RunScoreCalculator.GradeFor(RunScoreTuning.GradeBMin - 1));
        Assert.Equal(RunGrade.C, RunScoreCalculator.GradeFor(RunScoreTuning.GradeCMin));
        Assert.Equal(RunGrade.D, RunScoreCalculator.GradeFor(RunScoreTuning.GradeCMin - 1));
    }

    [Fact]
    public void InvalidInputsThrowExplicitly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreCalculator.DepthMultiplierPercent(BreachDepthModifiers.MinBreachDepth - 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreCalculator.DepthMultiplierPercent(BreachDepthModifiers.MaxBreachDepth + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RunScoreCalculator.HullIntegrityPercent(new RunPerformance(0, 0, 0, 1, 0, 0, 0)));
    }

    [Fact]
    public void LeaderboardRankerBreaksTiesDeterministically()
    {
        RunHistoryEntry higherFloorTie = BaseWin() with { Identity = BaseWin().Identity with { RunId = new RunId("b") }, Outcome = BaseWin().Outcome with { FloorsCleared = 9 } };
        RunHistoryEntry newerTie = BaseWin() with { Identity = BaseWin().Identity with { RunId = new RunId("c") }, CompletedAtUtc = BaseTime.AddMinutes(5) };
        RunHistoryEntry olderTie = BaseWin() with { Identity = BaseWin().Identity with { RunId = new RunId("a") } };

        List<RunHistoryEntry> sorted = [olderTie, higherFloorTie, newerTie];
        sorted.Sort(LeaderboardRanker.Instance);

        Assert.Equal("b", sorted[0].Identity.RunId.Value);
        Assert.Equal("c", sorted[1].Identity.RunId.Value);
        Assert.Equal("a", sorted[2].Identity.RunId.Value);
    }

    private static RunHistoryEntry BaseWin() => new(
        new RunIdentity(new RunId("win"), 42UL, Vaelis, BattleModeKind.TacticalClash, 0),
        new RunOutcome(true, 3, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 8),
        new RunPerformance(50, 80, FinalSalvage: 0, DeckSize: 16, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
        new RunBuildSummary([SampleRelic], [.. Enumerable.Repeat(SampleCard, 16)]),
        BaseTime);

    private static RunHistoryEntry BaseDefeat() => BaseWin() with
    {
        Identity = BaseWin().Identity with { RunId = new RunId("loss") },
        Outcome = new RunOutcome(false, ActReached: 2, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 8),
        Performance = BaseWin().Performance with { RemainingHp = 0 }
    };

    private static RunHistoryEntry WithDeckSize(RunHistoryEntry entry, int size) => entry with
    {
        Performance = entry.Performance with { DeckSize = size },
        Build = entry.Build with { DeckCardIds = [.. Enumerable.Repeat(SampleCard, size)] }
    };

    private static RunHistoryEntry WithRelics(RunHistoryEntry entry, int relics) => entry with
    {
        Build = entry.Build with { RelicIds = [.. Enumerable.Repeat(SampleRelic, relics)] }
    };
}
