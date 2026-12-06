using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardAnalyticsMapperTests
{
    [Fact]
    public void MapsHeaderPlaquesMatrixGradeBarsAndModeSplits()
    {
        MetaSnapshot meta = LeaderboardStateTests.SampleMeta();

        LeaderboardHeaderModel header = LeaderboardAnalyticsMapper.Header(meta);
        IReadOnlyList<LeaderboardRecordPlaqueModel> plaques = LeaderboardAnalyticsMapper.RecordPlaques(meta);
        IReadOnlyList<LeaderboardMatrixRowModel> matrix = LeaderboardAnalyticsMapper.ConquestMatrix(meta, ShippedContent.Catalog);
        IReadOnlyList<LeaderboardGradeBarModel> grades = LeaderboardAnalyticsMapper.GradeDistribution(meta.Leaderboard);
        IReadOnlyList<LeaderboardModeSplitModel> modes = LeaderboardAnalyticsMapper.ModeSplits(meta.Leaderboard);

        Assert.Equal("3", header.TotalRuns);
        Assert.Equal("67% (2/3)", header.WinRate);
        Assert.Equal("DEPTH 5", header.BestDepth);
        Assert.Equal("1 / 2 BEST", header.StreakText);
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
    public void RubricItemsReflectRuleFiguresCurrentScore()
    {
        IReadOnlyList<LeaderboardRubricItemModel> baseItems = LeaderboardRubricMapper.BaseAndMasteryItems();
        IReadOnlyList<LeaderboardRubricItemModel> featItems = LeaderboardRubricMapper.FeatItems();
        IReadOnlyList<LeaderboardRubricItemModel> gradeItems = LeaderboardRubricMapper.GradeItems();

        Assert.Equal(6, baseItems.Count);
        Assert.Equal(Enum.GetValues<RunScoreFeatKind>().Length, featItems.Count);
        Assert.Equal(6, gradeItems.Count);
        Assert.Contains($"{RuleFigures.Current.Score.Base.VictoryBonus}", baseItems[2].Points, StringComparison.Ordinal);
        Assert.Contains("5,000", gradeItems[0].Points, StringComparison.Ordinal);
    }
}
