using System.Globalization;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Records &amp; Analytics tab: 8 milestone plaques, 6x6 Breach Depth matrix, grade histogram, and mode split.</summary>
internal sealed class LeaderboardRecordsPage
{
    private readonly VBoxContainer _content;
    private readonly Action<RunId> _inspectRun;

    public LeaderboardRecordsPage(VBoxContainer host, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(signals);
        _inspectRun = signals.Navigation.InspectRun;

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            Visible = false
        };
        Page = scroll;
        host.AddChild(scroll);

        _content = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _content.AddThemeConstantOverride("separation", 12);
        scroll.AddChild(_content);
    }

    public Control Page { get; }

    public void Show(LeaderboardState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        NodeChildren.Clear(_content);

        AddSectionHeading("PERSONAL MILESTONES & HALL OF FAME");
        AddPlaques(LeaderboardAnalyticsMapper.RecordPlaques(state.Meta));

        IReadOnlyList<LeaderboardMatrixRowModel> matrix = LeaderboardAnalyticsMapper.ConquestMatrix(state.Meta, state.Catalog);
        AddMatrixSection(matrix);

        var bottomSplit = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        bottomSplit.AddThemeConstantOverride("separation", 12);
        _content.AddChild(bottomSplit);

        AddGradeHistogram(
            bottomSplit,
            LeaderboardAnalyticsMapper.GradeDistribution(state.Meta.Analytics.LeaderboardGradeCounts),
            state.Meta.Limits.MaxLeaderboardRuns);
        AddModeSplit(bottomSplit, LeaderboardAnalyticsMapper.ModeSplits(state.Meta.Analytics.ModeStandings));
    }

    public void Clear() => NodeChildren.Clear(_content);

    private void AddPlaques(IReadOnlyList<LeaderboardRecordPlaqueModel> plaques)
    {
        var grid = new GridContainer { Columns = 4, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 8);
        grid.AddThemeConstantOverride("v_separation", 8);
        _content.AddChild(grid);

        foreach (LeaderboardRecordPlaqueModel plaque in plaques)
        {
            Color border = plaque.IsClaimed ? AstralPalette.AccentBrass : AstralPalette.Hairline;
            VBoxContainer card = LeaderboardChrome.AddTray(grid, border, padX: 10, padY: 8, separation: 4);

            var title = new Label { Text = plaque.Title };
            AstralUiKit.StyleMonoLabel(title, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
            card.AddChild(title);

            var value = new Label { Text = plaque.Value };
            AstralUiKit.StyleMonoLabel(value, 16, plaque.IsClaimed ? AstralPalette.TierApexGold : AstralPalette.TextMuted, bold: true);
            card.AddChild(value);

            var holder = new Label { Text = plaque.HolderText, ClipText = true };
            AstralUiKit.StyleBodyLabel(holder, 11, AstralPalette.TextSecondary);
            card.AddChild(holder);

            if (plaque.HolderRunId is { } runId)
            {
                Button inspectBtn = AstralUiKit.CreateGhostButton("INSPECT RUN", minHeight: 24.0f, fontSize: 9);
                inspectBtn.Pressed += () => _inspectRun(runId);
                card.AddChild(inspectBtn);
            }
        }
    }

    private void AddMatrixSection(IReadOnlyList<LeaderboardMatrixRowModel> rows)
    {
        int totalCleared = rows.Sum(static r => r.ClearedCount);
        int totalCells = rows.Count * BreachDepthModifiers.AllDepths.Length;
        AddSectionHeading(string.Create(CultureInfo.InvariantCulture, $"BREACH CONQUEST MATRIX ({totalCleared} / {totalCells} CLEARED)"));

        VBoxContainer tray = LeaderboardChrome.AddTray(_content, AstralPalette.HairlineStrong, padX: 12, padY: 8, separation: 5);
        AddMatrixHeader(tray);
        foreach (LeaderboardMatrixRowModel row in rows)
        {
            AddMatrixRow(tray, row);
        }
    }

    private static void AddMatrixHeader(VBoxContainer tray)
    {
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 8);
        tray.AddChild(row);

        var cmd = new Label { Text = "COMMANDER", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        AstralUiKit.StyleMonoLabel(cmd, 9, AstralPalette.TextDim, bold: true);
        row.AddChild(cmd);

        foreach (int depth in BreachDepthModifiers.AllDepths)
        {
            row.AddChild(LeaderboardChrome.CreateColumnLabel(
                string.Create(CultureInfo.InvariantCulture, $"D{depth}"),
                68.0f,
                HorizontalAlignment.Center,
                AstralPalette.TextDim,
                9));
        }

        row.AddChild(LeaderboardChrome.CreateColumnLabel("TOTAL", 54.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
    }

    private static void AddMatrixRow(VBoxContainer tray, LeaderboardMatrixRowModel model)
    {
        Color accent = AstralPalette.ForFaction(model.FactionTag);
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 8);
        tray.AddChild(row);

        var cmd = new Label { Text = model.CommanderName, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        AstralUiKit.StyleBodyLabel(cmd, 11, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(cmd);

        for (int i = 0; i < model.ClearedDepths.Count; i++)
        {
            bool cleared = model.ClearedDepths[i];
            Label cell = LeaderboardChrome.CreateColumnLabel(
                cleared ? "CLEARED" : "—",
                68.0f,
                HorizontalAlignment.Center,
                cleared ? accent : AstralPalette.TextDim,
                10);
            AstralUiKit.StyleMonoLabel(cell, 10, cleared ? accent : AstralPalette.TextDim, bold: cleared);
            row.AddChild(cell);
        }

        row.AddChild(LeaderboardChrome.CreateColumnLabel(
            string.Create(CultureInfo.InvariantCulture, $"{model.ClearedCount}/{model.ClearedDepths.Count}"),
            54.0f,
            HorizontalAlignment.Right,
            AstralPalette.AccentBrass,
            10));
    }

    private static void AddGradeHistogram(
        HBoxContainer split,
        IReadOnlyList<LeaderboardGradeBarModel> bars,
        int maxLeaderboardRuns)
    {
        VBoxContainer col = LeaderboardChrome.AddTray(split, AstralPalette.Hairline, padX: 12, padY: 10, separation: 6);
        var hdr = new Label { Text = string.Create(CultureInfo.InvariantCulture, $"GRADE DISTRIBUTION (TOP {maxLeaderboardRuns})") };
        AstralUiKit.StyleMonoLabel(hdr, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        col.AddChild(hdr);

        foreach (LeaderboardGradeBarModel bar in bars)
        {
            var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 8);
            col.AddChild(row);

            Color gradeColor = LeaderboardPalette.GradeColor(bar.Grade);
            Label gradeLbl = LeaderboardChrome.CreateColumnLabel(bar.Label, 28.0f, HorizontalAlignment.Left, gradeColor, 11);
            AstralUiKit.StyleMonoLabel(gradeLbl, 11, gradeColor, bold: true);
            row.AddChild(gradeLbl);

            LeaderboardChrome.AddFillBar(row, gradeColor, bar.FillRatio, width: 160.0f, height: 8.0f);
            row.AddChild(LeaderboardChrome.CreateColumnLabel($"{bar.Count} ({bar.ShareText})", 76.0f, HorizontalAlignment.Right, AstralPalette.TextSecondary, 10));
        }
    }

    private static void AddModeSplit(HBoxContainer split, IReadOnlyList<LeaderboardModeSplitModel> modes)
    {
        VBoxContainer col = LeaderboardChrome.AddTray(split, AstralPalette.Hairline, padX: 12, padY: 10, separation: 8);
        var hdr = new Label { Text = "COMBAT PROTOCOL BREAKDOWN" };
        AstralUiKit.StyleMonoLabel(hdr, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        col.AddChild(hdr);

        foreach (LeaderboardModeSplitModel mode in modes)
        {
            VBoxContainer box = LeaderboardChrome.AddTray(col, AstralPalette.Hairline, padX: 10, padY: 6, separation: 3);
            var title = new Label { Text = $"{mode.Name}  ·  {mode.Runs} RUNS" };
            AstralUiKit.StyleMonoLabel(title, 11, AstralPalette.PlayerAccent, bold: true);
            box.AddChild(title);

            var stats = new Label { Text = $"WIN RATE {mode.WinRateText}  ·  BEST SCORE {mode.BestScoreText}  ·  DEEPEST {mode.BestDepthText}" };
            AstralUiKit.StyleMonoLabel(stats, 10, AstralPalette.TextSecondary);
            box.AddChild(stats);
        }
    }

    private void AddSectionHeading(string text)
    {
        var label = new Label { Text = text };
        AstralUiKit.StyleMonoLabel(label, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        _content.AddChild(label);
    }
}
