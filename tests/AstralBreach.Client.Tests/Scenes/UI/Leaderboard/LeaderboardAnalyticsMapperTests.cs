using AstralBreach.Application.Rules;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardAnalyticsMapperTests
{
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void MapsHeaderPlaquesMatrixGradeBarsAndModeSplits()
    {
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();

        LeaderboardHeaderModel header = LeaderboardAnalyticsMapper.Header(meta);
        IReadOnlyList<LeaderboardRecordPlaqueModel> plaques = LeaderboardAnalyticsMapper.RecordPlaques(meta);
        IReadOnlyList<LeaderboardMatrixRowModel> matrix = LeaderboardAnalyticsMapper.ConquestMatrix(meta, ShippedContent.Catalog);
        IReadOnlyList<LeaderboardGradeBarModel> grades = LeaderboardAnalyticsMapper.GradeDistribution(meta.Analytics.LeaderboardGradeCounts);
        IReadOnlyList<LeaderboardModeSplitModel> modes = LeaderboardAnalyticsMapper.ModeSplits(meta.Analytics.ModeStandings);

        Assert.Equal("3", header.TotalRuns);
        Assert.Equal("67% (2/3)", header.WinRate);
        Assert.Equal("DEPTH 5", header.BestDepth);
        Assert.Equal("0 / 2 BEST", header.StreakText);
        Assert.Equal(8, plaques.Count);
        Assert.All(plaques.Take(5), static p => Assert.True(p.IsClaimed));
        Assert.Equal(ShippedContent.Catalog.Commanders.Count, matrix.Count);
        Assert.True(matrix.Single(static r => r.CommanderId.Value == "vaelis").ClearedDepths[BreachDepthModifiers.MaxBreachDepth]);
        Assert.Equal(Enum.GetValues<RunGrade>().Length, grades.Count);
        Assert.Equal(3, grades.Sum(static g => g.Count));
        Assert.Equal(2, modes.Count);
        Assert.Equal(2, modes.Single(static m => m.Mode == BattleModeKind.TacticalClash).Runs);
        Assert.Equal(1, modes.Single(static m => m.Mode == BattleModeKind.RealtimeBlitz).Runs);
    }

    [Fact]
    public void PreservesLifetimeMilestonesLowerClearedDepthsAndLifetimeModeWinRatesBeyondWindow()
    {
        MetaSnapshot meta = MetaProgression.UnsavedFromRuns(ShippedContent.Catalog, BeyondWindowRuns()).GetSnapshot();

        IReadOnlyList<LeaderboardRecordPlaqueModel> plaques = LeaderboardAnalyticsMapper.RecordPlaques(meta);
        LeaderboardRecordPlaqueModel elitesPlaque = plaques.Single(static p => p.Title == "MOST ELITES SLAIN");
        LeaderboardRecordPlaqueModel salvagePlaque = plaques.Single(static p => p.Title == "HIGHEST SALVAGE");
        Assert.True(elitesPlaque.IsClaimed);
        Assert.Equal("8 ELITES", elitesPlaque.Value);
        Assert.Null(elitesPlaque.HolderRunId);
        Assert.True(salvagePlaque.IsClaimed);
        Assert.Equal(SalvageAmountText.For(990), salvagePlaque.Value);
        Assert.Null(salvagePlaque.HolderRunId);

        LeaderboardMatrixRowModel vaelisRow = LeaderboardAnalyticsMapper.ConquestMatrix(meta, ShippedContent.Catalog)
            .Single(static r => r.CommanderId.Value == "vaelis");
        Assert.True(vaelisRow.ClearedDepths[0]);
        Assert.True(vaelisRow.ClearedDepths[5]);

        // Lifetime mode split includes all 73 Tactical Clash runs, not just the top 50 leaderboard.
        LeaderboardModeSplitModel clashSplit = LeaderboardAnalyticsMapper.ModeSplits(meta.Analytics.ModeStandings)
            .Single(static m => m.Mode == BattleModeKind.TacticalClash);
        Assert.Equal(meta.Records.TotalRuns, clashSplit.Runs);
        Assert.Equal(LeaderboardAnalyticsMapper.Header(meta).WinRate, clashSplit.WinRateText);
    }

    private static List<RecordedRunInput> BeyondWindowRuns()
    {
        List<RecordedRunInput> runs =
        [
            LeaderboardFilterEngineTests.SampleRun(
                new("vaelis", BattleModeKind.TacticalClash, 0, Victory: true, Elites: 8, HpDelta: 5, Salvage: 990),
                upgrades: 1, BaseTime, seed: 1000UL)
        ];

        for (int i = 1; i <= MetaProfile.MaxLeaderboardRuns; i++)
        {
            runs.Add(LeaderboardFilterEngineTests.SampleRun(
                new("vaelis", BattleModeKind.TacticalClash, 5, Victory: true, Elites: 2, HpDelta: 0, Salvage: 150),
                upgrades: 5, BaseTime.AddMinutes(i), seed: (ulong)(2000 + i)));
        }

        for (int i = 1; i <= MetaProfile.MaxRecentRuns + 2; i++)
        {
            runs.Add(LeaderboardFilterEngineTests.SampleRun(
                new("vexia", BattleModeKind.TacticalClash, 1, Victory: false, Elites: 1, HpDelta: 0, Salvage: 20),
                upgrades: 0, BaseTime.AddHours(1).AddMinutes(i), seed: (ulong)(3000 + i)));
        }

        return runs;
    }

    [Fact]
    public void RubricItemsReflectRuleFiguresCurrentScore()
    {
        IReadOnlyList<LeaderboardRubricItemModel> baseItems = LeaderboardRubricMapper.BaseAndMasteryItems();
        IReadOnlyList<LeaderboardRubricItemModel> featItems = LeaderboardRubricMapper.FeatItems();
        IReadOnlyList<LeaderboardRubricItemModel> gradeItems = LeaderboardRubricMapper.GradeItems();

        Assert.Equal(6, baseItems.Count);
        Assert.Equal(Enum.GetValues<RunScoreFeatKind>().Length, featItems.Count);
        Assert.Equal(6, gradeItems.Count);
        Assert.Contains($"{RuleFigures.Current.Score.Base.VictoryBonus}", baseItems[2].Points, StringComparison.Ordinal);
        ScoreGradeBandFigure topBand = RuleFigures.Current.Score.GradeBands[0];
        Assert.Contains(RunScoreText.FormatScore(topBand.MinScore), gradeItems[0].Points, StringComparison.Ordinal);
    }

    [Fact]
    public void CommanderCardsCarryEquippedCosmeticsAndTrophyPip()
    {
        MetaSnapshot meta = LeaderboardFilterEngineTests.SampleMeta();
        var vaelis = new CommanderDefId("vaelis");
        var crown = new CosmeticDefId("cos_crown_scrapyard_halo");
        var cosmetics = new HeroCosmeticsSnapshot(
            new HashSet<CosmeticDefId> { crown },
            new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
            {
                [vaelis] = new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = crown }
            },
            new Dictionary<CommanderDefId, ActiveCosmeticSetSnapshot>());

        IReadOnlyList<LeaderboardCommanderCardModel> cards =
            LeaderboardAnalyticsMapper.Commanders(meta.CommanderStandings, ShippedContent.Catalog, cosmetics);
        LeaderboardCommanderCardModel vaelisCard = cards.Single(c => c.CommanderId == vaelis);

        Assert.NotNull(vailisCosmetics(vaelisCard).Crown);
        Assert.Equal(crown, vailisCosmetics(vaelisCard).Crown!.Id);
        Assert.Contains("1/4 WORN", vaelisCard.Cosmetics.TrophyPip, StringComparison.Ordinal);
        Assert.Contains($"1/{ShippedContent.Catalog.Cosmetics.Count} TROPHIES", vaelisCard.Cosmetics.TrophyPip, StringComparison.Ordinal);

        static CommanderCosmeticLook vailisCosmetics(LeaderboardCommanderCardModel c) => c.Cosmetics.Look;
    }
}
