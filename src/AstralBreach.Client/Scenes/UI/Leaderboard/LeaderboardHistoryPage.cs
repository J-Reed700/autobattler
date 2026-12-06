using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>History &amp; Scoring Guide tab: latest expeditions chronologically alongside scoring rules.</summary>
internal sealed class LeaderboardHistoryPage
{
    private readonly VBoxContainer _recentList;
    private readonly VBoxContainer _guideHost;
    private readonly Label _recentHeading;
    private readonly Action<RunId> _inspectRun;

    public LeaderboardHistoryPage(VBoxContainer host, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(signals);
        _inspectRun = signals.Navigation.InspectRun;

        var split = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            Visible = false
        };
        split.AddThemeConstantOverride("separation", 12);
        Page = split;
        host.AddChild(split);

        var leftCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(620.0f, 0.0f) };
        leftCol.AddThemeConstantOverride("separation", 6);
        split.AddChild(leftCol);

        _recentHeading = new Label { Text = "LATEST EXPEDITIONS" };
        AstralUiKit.StyleMonoLabel(_recentHeading, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        leftCol.AddChild(_recentHeading);

        _recentList = AddScrollList(leftCol);
        _guideHost = AddScrollList(AddGuideColumn(split));
    }

    public Control Page { get; }

    public void Show(LeaderboardState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        _recentHeading.Text = string.Create(
            CultureInfo.InvariantCulture,
            $"RECENT EXPEDITIONS (LATEST {state.Meta.Limits.MaxRecentRuns} OF {state.Meta.Records.TotalRuns})");

        NodeChildren.Clear(_guideHost);
        BuildGuide(_guideHost);
        NodeChildren.Clear(_recentList);
        if (state.Meta.RecentRuns.Count == 0)
        {
            VBoxContainer empty = LeaderboardChrome.AddTray(_recentList, AstralPalette.Hairline, padX: 16, padY: 24, separation: 4);
            var lbl = new Label { Text = "No completed expeditions recorded yet.", HorizontalAlignment = HorizontalAlignment.Center };
            AstralUiKit.StyleBodyLabel(lbl, 12, AstralPalette.TextMuted);
            empty.AddChild(lbl);
            return;
        }

        int lastAct = RuleFigures.Current.Run.LastAct;
        foreach (RunHistorySnapshot run in state.Meta.RecentRuns)
        {
            AddHistoryRow(run, lastAct);
        }
    }

    public void Clear()
    {
        NodeChildren.Clear(_recentList);
        NodeChildren.Clear(_guideHost);
    }

    private void AddHistoryRow(RunHistorySnapshot run, int totalActs)
    {
        Color accent = run.Outcome.Victory ? AstralPalette.HpGreen : AstralPalette.EnemyAccent;
        HBoxContainer row = LeaderboardChrome.AddHorizontalTray(_recentList, AstralPalette.Hairline, padX: 10, padY: 6, separation: 10);
        row.AddChild(AstralUiKit.CreateAccentStrip(accent, 2.0f, vertical: true));

        Label outcomeLbl = LeaderboardChrome.CreateColumnLabel(RunScoreText.OutcomeBadge(run.Outcome.Victory), 62.0f, HorizontalAlignment.Left, accent, 10);
        AstralUiKit.StyleMonoLabel(outcomeLbl, 10, accent, bold: true);
        row.AddChild(outcomeLbl);

        var nameLbl = new Label { Text = run.CommanderName, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true };
        AstralUiKit.StyleBodyLabel(nameLbl, 12, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(nameLbl);

        row.AddChild(LeaderboardChrome.CreateColumnLabel(RunScoreText.GradeBadge(run.Score.Grade), 28.0f, HorizontalAlignment.Center, LeaderboardPalette.GradeColor(run.Score.Grade), 11));
        row.AddChild(LeaderboardChrome.CreateColumnLabel(RunScoreText.FormatScore(run.Score.TotalScore), 54.0f, HorizontalAlignment.Right, AstralPalette.TierApexGold, 11));
        row.AddChild(LeaderboardChrome.CreateColumnLabel(BreachDepthText.Badge(run.Settings.BreachDepth), 56.0f, HorizontalAlignment.Right, AstralPalette.TextSecondary, 10));
        row.AddChild(LeaderboardChrome.CreateColumnLabel($"ACT {run.Outcome.ActReached}/{totalActs}", 54.0f, HorizontalAlignment.Right, AstralPalette.TextMuted, 10));
        row.AddChild(LeaderboardChrome.CreateColumnLabel(BattleModeText.Badge(run.Settings.Mode), 44.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 10));

        Button btn = AstralUiKit.CreateGhostButton("INSPECT", minHeight: 24.0f, fontSize: 9);
        btn.Pressed += () => _inspectRun(run.Settings.RunId);
        row.AddChild(btn);
    }

    private static VBoxContainer AddGuideColumn(HBoxContainer split)
    {
        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(440.0f, 0.0f) };
        col.AddThemeConstantOverride("separation", 6);
        split.AddChild(col);

        var heading = new Label { Text = "SCORING FORMULA & GRADE THRESHOLDS" };
        AstralUiKit.StyleMonoLabel(heading, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        col.AddChild(heading);
        return col;
    }

    private static VBoxContainer AddScrollList(VBoxContainer parent)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        parent.AddChild(scroll);

        var list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 5);
        scroll.AddChild(list);
        return list;
    }

    private static void BuildGuide(VBoxContainer host)
    {
        AddRubricSection(host, "BASE & MASTERY POINTS", LeaderboardRubricMapper.BaseAndMasteryItems(), AstralPalette.PlayerAccent);
        AddRubricSection(host, "TACTICAL FEAT BONUSES", LeaderboardRubricMapper.FeatItems(), AstralPalette.TierApexGold);
        AddRubricSection(host, "GRADE BANDS & DEPTH MULTIPLIERS", LeaderboardRubricMapper.GradeItems(), AstralPalette.AccentBrass);
    }

    private static void AddRubricSection(
        VBoxContainer host,
        string heading,
        IReadOnlyList<LeaderboardRubricItemModel> items,
        Color accent)
    {
        VBoxContainer tray = LeaderboardChrome.AddTray(host, AstralPalette.HairlineStrong, padX: 10, padY: 8, separation: 4);
        var title = new Label { Text = heading };
        AstralUiKit.StyleMonoLabel(title, 9, accent, bold: true, letterSpacing: 1);
        tray.AddChild(title);

        foreach (LeaderboardRubricItemModel item in items)
        {
            var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 8);
            tray.AddChild(row);

            row.AddChild(LeaderboardChrome.CreateColumnLabel(item.Name, 128.0f, HorizontalAlignment.Left, AstralPalette.TextPrimary, 10));
            row.AddChild(LeaderboardChrome.CreateColumnLabel(item.Points, 64.0f, HorizontalAlignment.Right, accent, 10));

            var detail = new Label { Text = item.Detail, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, AutowrapMode = TextServer.AutowrapMode.WordSmart };
            AstralUiKit.StyleBodyLabel(detail, 10, AstralPalette.TextMuted);
            row.AddChild(detail);
        }
    }
}
