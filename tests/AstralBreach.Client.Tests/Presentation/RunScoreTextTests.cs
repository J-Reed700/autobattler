using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class RunScoreTextTests
{
    [Fact]
    public void FormatsEveryGradeAndRejectsOutOfRangeGrade()
    {
        foreach (RunGrade grade in Enum.GetValues<RunGrade>())
        {
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.GradeBadge(grade)));
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.GradeTitle(grade)));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.GradeBadge((RunGrade)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.GradeTitle((RunGrade)999));
    }

    [Fact]
    public void FormatsEveryLineKindAndDetailAndRejectsUnknownKind()
    {
        foreach (RunScoreLineKind kind in Enum.GetValues<RunScoreLineKind>())
        {
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.LineLabel(kind)));
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.LineDetail(new RunScoreLineSnapshot(kind, 3, 45))));
        }

        Assert.Equal("75%", RunScoreText.LineDetail(new RunScoreLineSnapshot(RunScoreLineKind.HullIntegrity, 75, 225)));
        Assert.Equal("CLEARED", RunScoreText.LineDetail(new RunScoreLineSnapshot(RunScoreLineKind.VictoryClear, 1, 600)));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.LineLabel((RunScoreLineKind)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.LineDetail(new RunScoreLineSnapshot((RunScoreLineKind)999, 1, 1)));
    }

    [Fact]
    public void FormatsEveryFeatWithRuleFiguresNumbersAndRejectsUnknownFeat()
    {
        ScoreFigures s = RuleFigures.Current.Score;
        foreach (RunScoreFeatKind feat in Enum.GetValues<RunScoreFeatKind>())
        {
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.FeatName(feat)));
            Assert.False(string.IsNullOrWhiteSpace(RunScoreText.FeatDescription(feat)));
        }

        Assert.Contains($"{s.Feats.EliteHunterThreshold}+", RunScoreText.FeatDescription(RunScoreFeatKind.EliteHunter), StringComparison.Ordinal);
        Assert.Contains($"{s.Feats.LeanDoctrineMaxDeckSize}", RunScoreText.FeatDescription(RunScoreFeatKind.LeanDoctrine), StringComparison.Ordinal);
        Assert.Contains($"{s.BonusFeats.VaultTycoonThreshold}", RunScoreText.FeatDescription(RunScoreFeatKind.VaultTycoon), StringComparison.Ordinal);
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.FeatName((RunScoreFeatKind)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreText.FeatDescription((RunScoreFeatKind)999));
    }

    [Fact]
    public void FormatsOutcomesScoresMultipliersAndRankStandings()
    {
        Assert.Equal("VICTORY", RunScoreText.OutcomeBadge(true));
        Assert.Equal("DEFEAT", RunScoreText.OutcomeBadge(false));
        Assert.Equal("WIN", RunScoreText.OutcomeShort(true));
        Assert.Equal("LOSS", RunScoreText.OutcomeShort(false));
        Assert.Equal("5,420", RunScoreText.FormatScore(5420));
        Assert.Equal("×1.50", RunScoreText.FormatMultiplier(150));
        Assert.Equal("×1.50 DEPTH", RunScoreText.DepthMultiplierBadge(150));
        Assert.Equal("#1", RunScoreText.RankBadge(1));
        Assert.Equal("RANK #2", RunScoreText.DossierRankTag(2));
        Assert.Equal("RECENT", RunScoreText.DossierRankTag(null));
        Assert.Equal("NEW #1 RECORD", RunScoreText.RankStanding(1));
        Assert.Equal("RANK #4", RunScoreText.RankStanding(4));
    }
}
