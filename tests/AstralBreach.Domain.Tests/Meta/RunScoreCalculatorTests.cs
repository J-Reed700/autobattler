using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>Covers itemized score calculation, all 8 feats with exact bonuses, multipliers, grades, and tie-breaking.</summary>
public sealed class RunScoreCalculatorTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CardDefId SampleCard = new("card_test");
    private static readonly RelicDefId SampleRelic = new("relic_test");
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly ImmutableArray<(string Name, RunScoreFeatKind Feat, int ExpectedPoints, Func<RunHistoryEntry> Build)> EarnedFeatCases =
    [
        ("ApexDepthClear", RunScoreFeatKind.ApexDepthClear, RunScoreTuning.ApexDepthClearBonus,
            static () => Recompute(BaseWin() with { Identity = BaseWin().Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth } })),
        ("UnbrokenHull", RunScoreFeatKind.UnbrokenHull, RunScoreTuning.UnbrokenHullBonus,
            static () => Recompute(BaseWin() with { Performance = BaseWin().Performance with { RemainingHp = 80, MaxHp = 80 } })),
        ("EliteHunter", RunScoreFeatKind.EliteHunter, RunScoreTuning.EliteHunterBonus,
            static () => Recompute(BaseDefeat() with { Outcome = BaseDefeat().Outcome with { BattlesWon = 6, ElitesDefeated = RunScoreTuning.EliteHunterThreshold } })),
        ("LeanDoctrine", RunScoreFeatKind.LeanDoctrine, RunScoreTuning.LeanDoctrineBonus,
            static () => WithDeckSize(BaseWin(), RunScoreTuning.LeanDoctrineMaxDeckSize)),
        ("RelicSovereign", RunScoreFeatKind.RelicSovereign, RunScoreTuning.RelicSovereignBonus,
            static () => WithRelics(BaseDefeat(), RunScoreTuning.RelicSovereignThreshold)),
        ("MasterForged", RunScoreFeatKind.MasterForged, RunScoreTuning.MasterForgedBonus,
            static () => Recompute(BaseDefeat() with { Performance = BaseDefeat().Performance with { UpgradedCards = 4, EnchantedCards = 2 } })),
        ("BlitzCommander", RunScoreFeatKind.BlitzCommander, RunScoreTuning.BlitzCommanderBonus,
            static () => Recompute(BaseWin() with { Identity = BaseWin().Identity with { Mode = BattleModeKind.RealtimeBlitz } })),
        ("VaultTycoon", RunScoreFeatKind.VaultTycoon, RunScoreTuning.VaultTycoonBonus,
            static () => Recompute(BaseDefeat() with { Performance = BaseDefeat().Performance with { FinalSalvage = RunScoreTuning.VaultTycoonThreshold } }))
    ];

    private static readonly ImmutableArray<(string Name, RunScoreFeatKind Feat, Func<RunHistoryEntry> Build)> MissedFeatCases =
    [
        ("ApexDepthClear below max depth", RunScoreFeatKind.ApexDepthClear,
            static () => Recompute(BaseWin() with { Identity = BaseWin().Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth - 1 } })),
        ("UnbrokenHull 1 HP missing", RunScoreFeatKind.UnbrokenHull,
            static () => Recompute(BaseWin() with { Performance = BaseWin().Performance with { RemainingHp = 79, MaxHp = 80 } })),
        ("EliteHunter 1 below threshold", RunScoreFeatKind.EliteHunter,
            static () => Recompute(BaseWin() with { Outcome = BaseWin().Outcome with { ElitesDefeated = RunScoreTuning.EliteHunterThreshold - 1 } })),
        ("LeanDoctrine 1 card too large", RunScoreFeatKind.LeanDoctrine,
            static () => WithDeckSize(BaseWin(), RunScoreTuning.LeanDoctrineMaxDeckSize + 1)),
        ("LeanDoctrine requires victory", RunScoreFeatKind.LeanDoctrine,
            static () => WithDeckSize(BaseDefeat(), RunScoreTuning.LeanDoctrineMaxDeckSize)),
        ("RelicSovereign 1 relic short", RunScoreFeatKind.RelicSovereign,
            static () => WithRelics(BaseWin(), RunScoreTuning.RelicSovereignThreshold - 1)),
        ("MasterForged 1 below threshold", RunScoreFeatKind.MasterForged,
            static () => Recompute(BaseWin() with { Performance = BaseWin().Performance with { UpgradedCards = 3, EnchantedCards = 2 } })),
        ("BlitzCommander requires victory", RunScoreFeatKind.BlitzCommander,
            static () => Recompute(BaseDefeat() with { Identity = BaseDefeat().Identity with { Mode = BattleModeKind.RealtimeBlitz } })),
        ("VaultTycoon 1 salvage short", RunScoreFeatKind.VaultTycoon,
            static () => Recompute(BaseWin() with { Performance = BaseWin().Performance with { FinalSalvage = RunScoreTuning.VaultTycoonThreshold - 1 } }))
    ];

    public static TheoryData<string> EarnedFeatNames() => new(EarnedFeatCases.Select(static c => c.Name));
    public static TheoryData<string> MissedFeatNames() => new(MissedFeatCases.Select(static c => c.Name));

    [Fact]
    public void EvaluatesAllBaseAndMasteryCategoriesFromTuningWeights()
    {
        RunHistoryEntry entry = RunHistoryEntry.Create(
            BaseWin().Identity with { BreachDepth = 3 },
            new RunOutcome(true, 3, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 18),
            new RunPerformance(75, 100, 81, 16, UpgradedCards: 2, EnchantedCards: 1, EquippedGearCount: 3),
            new RunBuildSummary([SampleRelic, SampleRelic], [.. Enumerable.Repeat(SampleCard, 16)]),
            BaseTime);

        RunScoreBreakdown breakdown = entry.Score;
        Dictionary<RunScoreLineKind, RunScoreLine> lines = breakdown.Lines.ToDictionary(static l => l.Kind);

        Assert.Equal(11, lines.Count);
        Assert.Equal((18, 18 * RunScoreTuning.PointsPerFloorCleared), (lines[RunScoreLineKind.FloorsCleared].Count, lines[RunScoreLineKind.FloorsCleared].Points));
        Assert.Equal((10, 10 * RunScoreTuning.PointsPerBattleWon), (lines[RunScoreLineKind.BattlesWon].Count, lines[RunScoreLineKind.BattlesWon].Points));
        Assert.Equal((2, 2 * RunScoreTuning.PointsPerEliteDefeated), (lines[RunScoreLineKind.ElitesDefeated].Count, lines[RunScoreLineKind.ElitesDefeated].Points));
        Assert.Equal((RunActs.StandardFinal, RunActs.StandardFinal * RunScoreTuning.PointsPerBossDefeated), (lines[RunScoreLineKind.BossesDefeated].Count, lines[RunScoreLineKind.BossesDefeated].Points));
        Assert.Equal((1, RunScoreTuning.VictoryBonus), (lines[RunScoreLineKind.VictoryClear].Count, lines[RunScoreLineKind.VictoryClear].Points));
        Assert.Equal(75, lines[RunScoreLineKind.HullIntegrity].Count);
        Assert.Equal((2, 2 * RunScoreTuning.PointsPerRelic), (lines[RunScoreLineKind.RelicHoard].Count, lines[RunScoreLineKind.RelicHoard].Points));
        Assert.Equal((2, 2 * RunScoreTuning.PointsPerUpgradedCard), (lines[RunScoreLineKind.CardUpgrades].Count, lines[RunScoreLineKind.CardUpgrades].Points));
        Assert.Equal((1, RunScoreTuning.PointsPerEnchantedCard), (lines[RunScoreLineKind.CardEnchantments].Count, lines[RunScoreLineKind.CardEnchantments].Points));
        Assert.Equal((3, 3 * RunScoreTuning.PointsPerEquippedGear), (lines[RunScoreLineKind.EquippedGear].Count, lines[RunScoreLineKind.EquippedGear].Points));
        Assert.Equal((81, 81 / RunScoreTuning.SalvagePerPoint), (lines[RunScoreLineKind.SalvageReserve].Count, lines[RunScoreLineKind.SalvageReserve].Points));
        Assert.Equal(BreachDepthModifiers.ForDepth(3).ScoreMultiplierPercent, breakdown.DepthMultiplierPercent);
        Assert.Equal(RunScoreCalculator.GradeFor(breakdown.TotalScore), breakdown.Grade);
    }

    [Fact]
    public void DepthMultiplierAppliesToFeatPointsAsWellAsBaseAndMastery()
    {
        RunHistoryEntry clashAtStandard = BaseWin();
        RunHistoryEntry blitzAtStandard = Recompute(clashAtStandard with
        {
            Identity = clashAtStandard.Identity with { Mode = BattleModeKind.RealtimeBlitz }
        });
        RunHistoryEntry clashAtDepth3 = Recompute(clashAtStandard with
        {
            Identity = clashAtStandard.Identity with { BreachDepth = 3 }
        });
        RunHistoryEntry blitzAtDepth3 = Recompute(blitzAtStandard with
        {
            Identity = blitzAtStandard.Identity with { BreachDepth = 3 }
        });

        // The Blitz Commander feat is all that differs within each pair, so it must be worth more where the
        // multiplier is higher; were feats left out of the multiplier it would be worth the same at both depths.
        Assert.True(
            BreachDepthModifiers.ForDepth(3).ScoreMultiplierPercent >
            BreachDepthModifiers.ForDepth(clashAtStandard.Identity.BreachDepth).ScoreMultiplierPercent);
        Assert.Equal(clashAtDepth3.Score.BaseAndMasteryPoints, blitzAtDepth3.Score.BaseAndMasteryPoints);
        Assert.Equal(RunScoreTuning.BlitzCommanderBonus, blitzAtDepth3.Score.FeatPoints - clashAtDepth3.Score.FeatPoints);
        Assert.True(
            blitzAtDepth3.Score.TotalScore - clashAtDepth3.Score.TotalScore >
            blitzAtStandard.Score.TotalScore - clashAtStandard.Score.TotalScore);
    }

    [Fact]
    public void HullIntegrityPercentRoundsToNearestWholePercent()
    {
        var twoThirds = new RunPerformance(2, 3, 0, 1, 0, 0, 0);
        var oneThird = new RunPerformance(1, 3, 0, 1, 0, 0, 0);

        Assert.Equal(67, RunScoreCalculator.HullIntegrityPercent(twoThirds));
        Assert.Equal(33, RunScoreCalculator.HullIntegrityPercent(oneThird));

        RunScoreBreakdown fullWin = RunScoreCalculator.Evaluate(
            BaseWin().Identity with { BreachDepth = 0 },
            BaseWin().Outcome,
            BaseWin().Performance with { RemainingHp = 100, MaxHp = 100 },
            BaseWin().Build);
        RunScoreBreakdown roundedWin = RunScoreCalculator.Evaluate(
            BaseWin().Identity with { BreachDepth = 0 },
            BaseWin().Outcome,
            BaseWin().Performance with { RemainingHp = 2, MaxHp = 3 },
            BaseWin().Build);

        Assert.Equal(RunScoreTuning.MaxHullIntegrityBonus, fullWin.Lines.Single(static l => l.Kind == RunScoreLineKind.HullIntegrity).Points);
        Assert.Equal(67, roundedWin.Lines.Single(static l => l.Kind == RunScoreLineKind.HullIntegrity).Count);
    }

    [Fact]
    public void DefeatExcludesVictoryAndHullLinesAndCountsOnlyClearedActBosses()
    {
        RunHistoryEntry act2Loss = BaseDefeat();

        RunScoreBreakdown breakdown = act2Loss.Score;

        Assert.DoesNotContain(breakdown.Lines, static l => l.Kind == RunScoreLineKind.VictoryClear);
        Assert.DoesNotContain(breakdown.Lines, static l => l.Kind == RunScoreLineKind.HullIntegrity);
        Assert.Equal(1, breakdown.Lines.Single(static l => l.Kind == RunScoreLineKind.BossesDefeated).Count);
        Assert.Empty(breakdown.Feats);
    }

    [Fact]
    public void CountsStandardExtractionAsThreeBossesAndMythicClearAsFour()
    {
        var act3Win = new RunOutcome(Victory: true, ActReached: RunActs.StandardFinal, BattlesWon: 10, ElitesDefeated: 2, FloorsCleared: 36);
        var act4Win = new RunOutcome(Victory: true, ActReached: RunActs.MythicFinal, BattlesWon: 12, ElitesDefeated: 3, FloorsCleared: 39);
        var act5Win = new RunOutcome(Victory: true, ActReached: RunActs.Total, BattlesWon: 16, ElitesDefeated: 5, FloorsCleared: 45);
        var act5Loss = new RunOutcome(Victory: false, ActReached: RunActs.Total, BattlesWon: 15, ElitesDefeated: 5, FloorsCleared: 44);

        Assert.Equal(RunActs.StandardFinal, RunScoreCalculator.BossesDefeated(act3Win));
        Assert.Equal(RunActs.MythicFinal, RunScoreCalculator.BossesDefeated(act4Win));
        Assert.Equal(RunActs.Total, RunScoreCalculator.BossesDefeated(act5Win));
        Assert.Equal(RunActs.MythicFinal, RunScoreCalculator.BossesDefeated(act5Loss));
    }

    [Theory]
    [MemberData(nameof(EarnedFeatNames))]
    public void AwardsFeatWithExactTuningBonusWhenThresholdIsMet(string caseName)
    {
        (_, RunScoreFeatKind expectedFeat, int expectedPoints, Func<RunHistoryEntry> build) =
            EarnedFeatCases.Single(c => c.Name == caseName);

        RunScoreBreakdown breakdown = build().Score;

        RunScoreFeat feat = Assert.Single(breakdown.Feats);
        Assert.Equal(expectedFeat, feat.Kind);
        Assert.Equal(expectedPoints, feat.Points);
        Assert.Equal(expectedPoints, breakdown.FeatPoints);
    }

    [Theory]
    [MemberData(nameof(MissedFeatNames))]
    public void WithholdsFeatJustBelowBoundaryOrWithoutVictory(string caseName)
    {
        (_, RunScoreFeatKind missedFeat, Func<RunHistoryEntry> build) = MissedFeatCases.Single(c => c.Name == caseName);

        RunScoreBreakdown breakdown = build().Score;

        Assert.DoesNotContain(breakdown.Feats, feat => feat.Kind == missedFeat);
    }

    [Fact]
    public void GradeThresholdsAndDepthMultipliersMatchOwners()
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

        foreach (BreachDepthModifiers depth in BreachDepthModifiers.All)
        {
            Assert.Equal(depth.ScoreMultiplierPercent, RunScoreCalculator.DepthMultiplierPercent(depth.Depth));
        }

        Assert.Equal(RunGrade.S, RunGrades.Higher(RunGrade.B, RunGrade.S));
        Assert.True(RunGrades.IsAtLeast(RunGrade.SPlus, RunGrade.S));
        Assert.False(RunGrades.IsAtLeast(RunGrade.B, RunGrade.A));
    }

    [Fact]
    public void InvalidInputsThrowExplicitly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreCalculator.DepthMultiplierPercent(BreachDepthModifiers.MinBreachDepth - 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreCalculator.DepthMultiplierPercent(BreachDepthModifiers.MaxBreachDepth + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RunScoreCalculator.HullIntegrityPercent(new RunPerformance(0, 0, 0, 1, 0, 0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunGrades.Higher((RunGrade)99, RunGrade.A));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunGrades.IsAtLeast(RunGrade.A, (RunGrade)99));
        Assert.Throws<ArgumentNullException>(() => LeaderboardRanker.Instance.Compare(null, BaseWin()));
        Assert.Throws<ArgumentNullException>(() => LeaderboardRanker.Instance.Compare(BaseWin(), null));
    }

    [Fact]
    public void LeaderboardRankerBreaksTiesAtEveryLevelUsingStoredScores()
    {
        RunHistoryEntry higherScore = WithStoredScore(BaseDefeat(), "1-score", 4000);
        RunHistoryEntry winTie = WithStoredScore(BaseWin(), "2-victory", 2000);
        RunHistoryEntry defeatTie = WithStoredScore(BaseDefeat(), "9-zdefeat", 2000);
        RunHistoryEntry deeperDefeat = WithStoredScore(
            BaseDefeat() with { Identity = BaseDefeat().Identity with { BreachDepth = 4 } },
            "4-depth",
            2000);
        RunHistoryEntry moreFloorsDefeat = WithStoredScore(
            BaseDefeat() with { Outcome = BaseDefeat().Outcome with { FloorsCleared = 9 } },
            "5-floors",
            2000);
        RunHistoryEntry moreElitesDefeat = WithStoredScore(
            BaseDefeat() with { Outcome = BaseDefeat().Outcome with { ElitesDefeated = 2 } },
            "6-elites",
            2000);
        RunHistoryEntry newerDefeat = WithStoredScore(
            BaseDefeat() with { CompletedAtUtc = BaseTime.AddMinutes(5) },
            "7-newer",
            2000);
        RunHistoryEntry idAlphaDefeat = WithStoredScore(BaseDefeat(), "8-alpha", 2000);
        RunHistoryEntry idBetaDefeat = WithStoredScore(BaseDefeat(), "9-beta", 2000);

        List<RunHistoryEntry> sorted =
        [
            idBetaDefeat, idAlphaDefeat, newerDefeat, moreElitesDefeat,
            moreFloorsDefeat, deeperDefeat, defeatTie, winTie, higherScore
        ];
        sorted.Sort(LeaderboardRanker.Instance);

        Assert.Equal(
            ["1-score", "2-victory", "4-depth", "5-floors", "6-elites", "7-newer", "8-alpha", "9-beta", "9-zdefeat"],
            sorted.Select(static e => e.Identity.RunId.Value));
    }

    private static RunHistoryEntry Recompute(RunHistoryEntry template) =>
        RunHistoryEntry.Create(template.Identity, template.Outcome, template.Performance, template.Build, template.CompletedAtUtc);

    private static RunHistoryEntry WithStoredScore(RunHistoryEntry template, string id, int totalScore) =>
        template with
        {
            Identity = template.Identity with { RunId = new RunId(id) },
            Score = template.Score with { TotalScore = totalScore, Grade = RunScoreCalculator.GradeFor(totalScore) }
        };

    private static RunHistoryEntry BaseWin() => RunHistoryEntry.Create(
        new RunIdentity(new RunId("win"), 42UL, Vaelis, BattleModeKind.TacticalClash, 0),
        new RunOutcome(true, 3, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 8),
        new RunPerformance(50, 80, FinalSalvage: 0, DeckSize: 16, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
        new RunBuildSummary([SampleRelic], [.. Enumerable.Repeat(SampleCard, 16)]),
        BaseTime);

    private static RunHistoryEntry BaseDefeat() => RunHistoryEntry.Create(
        BaseWin().Identity with { RunId = new RunId("loss") },
        new RunOutcome(false, ActReached: 2, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 8),
        BaseWin().Performance with { RemainingHp = 0 },
        BaseWin().Build,
        BaseTime);

    private static RunHistoryEntry WithDeckSize(RunHistoryEntry entry, int size) => RunHistoryEntry.Create(
        entry.Identity,
        entry.Outcome,
        entry.Performance with { DeckSize = size },
        entry.Build with { DeckCardIds = [.. Enumerable.Repeat(SampleCard, size)] },
        entry.CompletedAtUtc);

    private static RunHistoryEntry WithRelics(RunHistoryEntry entry, int relics) => RunHistoryEntry.Create(
        entry.Identity,
        entry.Outcome,
        entry.Performance,
        entry.Build with { RelicIds = [.. Enumerable.Repeat(SampleRelic, relics)] },
        entry.CompletedAtUtc);
}
