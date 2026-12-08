using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Commanders tab: sortable lifetime standings and win-rate meters for every roster commander.</summary>
internal sealed class LeaderboardCommandersPage
{
    private readonly ArtLibrary _art;
    private readonly HBoxContainer _sortRow;
    private readonly VBoxContainer _list;
    private readonly Action<LeaderboardCommanderSortKind> _sort;
    private readonly Action<CommanderDefId> _filterByCommander;

    public LeaderboardCommandersPage(ArtLibrary art, VBoxContainer host, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(signals);
        _art = art;
        _sort = signals.Query.SortCommanders;
        _filterByCommander = signals.Navigation.FilterByCommander;

        Page = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            Visible = false
        };
        Page.AddThemeConstantOverride("separation", 10);
        host.AddChild(Page);

        _sortRow = LeaderboardChrome.AddHorizontalTray(Page, AstralPalette.Hairline, padX: 12, padY: 6, separation: 8);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        Page.AddChild(scroll);

        _list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _list.AddThemeConstantOverride("separation", 8);
        scroll.AddChild(_list);
    }

    public VBoxContainer Page { get; }

    public void Show(LeaderboardState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        RebuildSortRow(state.CommanderSort);
        NodeChildren.Clear(_list);

        IReadOnlyList<LeaderboardCommanderCardModel> cards =
            LeaderboardAnalyticsMapper.Commanders(state.SortedCommanders(), state.Catalog, state.Meta.Cosmetics);
        foreach (LeaderboardCommanderCardModel card in cards)
        {
            AddCard(card);
        }
    }

    public void Clear()
    {
        NodeChildren.Clear(_sortRow);
        NodeChildren.Clear(_list);
    }

    private void RebuildSortRow(LeaderboardCommanderSortKind activeSort)
    {
        NodeChildren.Clear(_sortRow);
        var label = new Label { Text = "ORDER ROSTER BY", VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleMonoLabel(label, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        _sortRow.AddChild(label);

        AddSortPill("BEST SCORE", LeaderboardCommanderSortKind.BestScore, activeSort);
        AddSortPill("WIN RATE", LeaderboardCommanderSortKind.WinRate, activeSort);
        AddSortPill("BEST DEPTH", LeaderboardCommanderSortKind.BestDepth, activeSort);
        AddSortPill("TOTAL RUNS", LeaderboardCommanderSortKind.Runs, activeSort);
    }

    private void AddSortPill(string text, LeaderboardCommanderSortKind sort, LeaderboardCommanderSortKind activeSort) =>
        _sortRow.AddChild(LeaderboardChrome.CreatePillButton(text, sort == activeSort, () => _sort(sort)));

    private void AddCard(LeaderboardCommanderCardModel card)
    {
        Color factionColor = AstralPalette.ForFaction(card.FactionTag);
        HBoxContainer row = LeaderboardChrome.AddHorizontalTray(_list, factionColor, padX: 12, padY: 8, separation: 12);
        LeaderboardChrome.AddPortrait(_art, row, card.UnitId, 48.0f, card.Cosmetics.Look);

        AddIdentityColumn(row, card, factionColor);
        AddMetricsColumns(row, card, factionColor);
    }

    private static void AddIdentityColumn(HBoxContainer row, LeaderboardCommanderCardModel card, Color factionColor)
    {
        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        col.AddThemeConstantOverride("separation", 4);
        row.AddChild(col);

        var nameRow = new HBoxContainer();
        nameRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(nameRow);

        var nameLbl = new Label { Text = card.Name };
        AstralUiKit.StyleBodyLabel(nameLbl, 14, AstralPalette.TextPrimary, semiBold: true);
        nameRow.AddChild(nameLbl);

        nameRow.AddChild(AstralUiKit.CreateBadge(
            card.Cosmetics.TrophyPip,
            card.Cosmetics.Look.HasAny ? AstralPalette.EclipseViolet : AstralPalette.TextDim,
            fontSize: 9));

        var summaryLbl = new Label { Text = card.Metrics.CombatSummary };
        AstralUiKit.StyleMonoLabel(summaryLbl, 10, AstralPalette.TextSecondary);
        col.AddChild(summaryLbl);

        var meterRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        meterRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(meterRow);
        LeaderboardChrome.AddFillBar(meterRow, factionColor, card.Metrics.WinFillRatio, width: 220.0f, height: 6.0f);

        Label rateLbl = LeaderboardChrome.CreateColumnLabel($"WIN RATE {card.Metrics.WinRateText}", 130.0f, HorizontalAlignment.Left, AstralPalette.TextMuted, 10);
        meterRow.AddChild(rateLbl);
    }

    private void AddMetricsColumns(HBoxContainer row, LeaderboardCommanderCardModel card, Color factionColor)
    {
        LeaderboardCommanderMetricsModel m = card.Metrics;
        var depthBadge = AstralUiKit.CreateBadge(m.BestDepthText, card.BestGrade.HasValue ? AstralPalette.AccentBrass : AstralPalette.TextDim, 10);
        row.AddChild(depthBadge);

        var scoreCol = new VBoxContainer { CustomMinimumSize = new Vector2(110.0f, 0.0f), SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        scoreCol.AddThemeConstantOverride("separation", 2);
        row.AddChild(scoreCol);

        var bestLabel = new Label { Text = "BEST SCORE", HorizontalAlignment = HorizontalAlignment.Right };
        AstralUiKit.StyleMonoLabel(bestLabel, 9, AstralPalette.TextDim, bold: true);
        scoreCol.AddChild(bestLabel);

        string gradeText = card.BestGrade is { } g ? $" [{RunScoreText.GradeBadge(g)}]" : string.Empty;
        var bestVal = new Label { Text = $"{m.BestScoreText}{gradeText}", HorizontalAlignment = HorizontalAlignment.Right };
        AstralUiKit.StyleMonoLabel(bestVal, 13, card.BestGrade is { } grade ? LeaderboardPalette.GradeColor(grade) : AstralPalette.TextDim, bold: true);
        scoreCol.AddChild(bestVal);

        Button viewBtn = LeaderboardChrome.CreatePillButton("VIEW RUNS", active: false, () => _filterByCommander(card.CommanderId), factionColor);
        viewBtn.CustomMinimumSize = new Vector2(96.0f, 32.0f);
        viewBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        row.AddChild(viewBtn);
    }
}
