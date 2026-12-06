using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Top title strip, close button, and career KPI telemetry bar for the Breach Leaderboard.</summary>
internal sealed class LeaderboardHeaderBar
{
    private readonly Label _bestScore;
    private readonly Label _winRate;
    private readonly Label _bestDepth;
    private readonly Label _streak;
    private readonly Label _totalRuns;

    public LeaderboardHeaderBar(VBoxContainer column, Action close)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(close);

        AddTitleRow(column, close);

        HBoxContainer statsRow = LeaderboardChrome.AddHorizontalTray(column, AstralPalette.Hairline, padX: 16, padY: 8, separation: 14);
        _bestScore = AddCell(statsRow, "BEST SCORE", "0", AstralPalette.TierApexGold);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(28.0f));
        _winRate = AddCell(statsRow, "WIN RATE", "0% (0/0)", AstralPalette.HpGreen);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(28.0f));
        _bestDepth = AddCell(statsRow, "BEST DEPTH", "NONE", AstralPalette.AccentBrass);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(28.0f));
        _streak = AddCell(statsRow, "WIN STREAK", "0 / 0 BEST", AstralPalette.PlayerAccent);
        statsRow.AddChild(AstralUiKit.CreateVerticalRule(28.0f));
        _totalRuns = AddCell(statsRow, "TOTAL RUNS", "0", AstralPalette.TextPrimary);
    }

    public void Show(LeaderboardHeaderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        string gradeSuffix = model.BestGrade is { } g ? $" [{RunScoreText.GradeBadge(g)}]" : string.Empty;
        _bestScore.Text = $"{model.BestScore}{gradeSuffix}";
        _winRate.Text = model.WinRate;
        _bestDepth.Text = model.BestDepth;
        _streak.Text = model.StreakText;
        _totalRuns.Text = model.TotalRuns;
    }

    private static void AddTitleRow(VBoxContainer column, Action close)
    {
        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 12);
        column.AddChild(headerRow);

        VBoxContainer titleBox = AstralUiKit.CreateSectionHeader(
            "ASTRAL BREACH · HALL OF RECORDS",
            "BREACH LEADERBOARD",
            AstralPalette.AccentBrass);
        titleBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        headerRow.AddChild(titleBox);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE", minHeight: 34.0f, fontSize: 11);
        closeBtn.CustomMinimumSize = new Vector2(96.0f, 34.0f);
        closeBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        closeBtn.Pressed += close;
        headerRow.AddChild(closeBtn);
    }

    private static Label AddCell(HBoxContainer row, string eyebrow, string initialValue, Color color)
    {
        VBoxContainer cell = AstralUiKit.CreateTelemetryCell(eyebrow, initialValue, out Label value, color, valueFontSize: 16);
        cell.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(cell);
        return value;
    }
}
