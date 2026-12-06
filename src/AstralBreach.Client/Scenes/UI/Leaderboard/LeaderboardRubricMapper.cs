using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Builds scoring weights, feat rules, multipliers, and grade cutoffs from <see cref="RuleFigures.Current"/>.</summary>
internal static class LeaderboardRubricMapper
{
    public static IReadOnlyList<LeaderboardRubricItemModel> BaseAndMasteryItems()
    {
        ScoreFigures s = RuleFigures.Current.Score;
        return
        [
            new("Floors / Battles", string.Create(CultureInfo.InvariantCulture, $"+{s.Base.PerFloorCleared} / +{s.Base.PerBattleWon}"), "Per cleared floor and won encounter"),
            new("Elites / Bosses", string.Create(CultureInfo.InvariantCulture, $"+{s.Base.PerEliteDefeated} / +{s.Base.PerBossDefeated}"), "Per elite and act boss vanquished"),
            new("Victory & Hull", string.Create(CultureInfo.InvariantCulture, $"+{s.Base.VictoryBonus} / up to +{s.Base.MaxHullIntegrityBonus}"), "Campaign clear bonus plus remaining HP %"),
            new("Relics / Upgrades", string.Create(CultureInfo.InvariantCulture, $"+{s.Mastery.PerRelic} / +{s.Mastery.PerUpgradedCard}"), "Per recovered relic and upgraded card"),
            new("Enchants / Gear", string.Create(CultureInfo.InvariantCulture, $"+{s.Mastery.PerEnchantedCard} / +{s.Mastery.PerEquippedGear}"), "Per enchanted card and equipped item"),
            new("Salvage Reserve", string.Create(CultureInfo.InvariantCulture, $"+1 per {s.Mastery.SalvagePerPoint}"), "Unspent Salvage banked at run end")
        ];
    }

    public static IReadOnlyList<LeaderboardRubricItemModel> FeatItems()
    {
        RunScoreFeatKind[] kinds =
        [
            RunScoreFeatKind.ApexDepthClear,
            RunScoreFeatKind.UnbrokenHull,
            RunScoreFeatKind.EliteHunter,
            RunScoreFeatKind.LeanDoctrine,
            RunScoreFeatKind.RelicSovereign,
            RunScoreFeatKind.MasterForged,
            RunScoreFeatKind.BlitzCommander,
            RunScoreFeatKind.VaultTycoon
        ];
        return [.. kinds.Select(k => new LeaderboardRubricItemModel(RunScoreText.FeatName(k), "FEAT", RunScoreText.FeatDescription(k)))];
    }

    public static IReadOnlyList<LeaderboardRubricItemModel> GradeItems()
    {
        ScoreGradeFigures g = RuleFigures.Current.Score.Grades;
        IReadOnlyList<int> mults = RuleFigures.Current.Score.DepthMultiplierPercents;
        string depthSummary = string.Join(" · ", mults.Select((pct, d) => $"D{d} {RunScoreText.FormatMultiplier(pct)}"));
        return
        [
            new(RunScoreText.GradeBadge(RunGrade.SPlus), $"{RunScoreText.FormatScore(g.SPlusMin)}+", RunScoreText.GradeTitle(RunGrade.SPlus)),
            new(RunScoreText.GradeBadge(RunGrade.S), $"{RunScoreText.FormatScore(g.SMin)}+", RunScoreText.GradeTitle(RunGrade.S)),
            new(RunScoreText.GradeBadge(RunGrade.A), $"{RunScoreText.FormatScore(g.AMin)}+", RunScoreText.GradeTitle(RunGrade.A)),
            new(RunScoreText.GradeBadge(RunGrade.B), $"{RunScoreText.FormatScore(g.BMin)}+", RunScoreText.GradeTitle(RunGrade.B)),
            new(RunScoreText.GradeBadge(RunGrade.C), $"{RunScoreText.FormatScore(g.CMin)}+", RunScoreText.GradeTitle(RunGrade.C)),
            new("DEPTH MULTIPLIERS", "FINAL", depthSummary)
        ];
    }
}
