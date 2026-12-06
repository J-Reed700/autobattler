using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Multi-axis filter bar (Commander, Mode, Outcome, Breach Depth, Sort, Reset) for Ranked Runs.</summary>
internal sealed class LeaderboardFilterBar
{
    private readonly HBoxContainer _commanderRow;
    private readonly HBoxContainer _criteriaRow;
    private readonly HBoxContainer _sortRow;
    private readonly Action<LeaderboardFilter> _change;
    private readonly Action _reset;

    public LeaderboardFilterBar(VBoxContainer parent, Action<LeaderboardFilter> change, Action reset)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(change);
        ArgumentNullException.ThrowIfNull(reset);
        _change = change;
        _reset = reset;

        VBoxContainer box = LeaderboardChrome.AddTray(parent, AstralPalette.Hairline, padX: 12, padY: 8, separation: 6);
        _commanderRow = NewFilterRow(box);
        _criteriaRow = NewFilterRow(box);
        _sortRow = NewFilterRow(box);
    }

    public void Show(IContentCatalog catalog, LeaderboardFilter filter, int shownCount, int totalCount)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(filter);

        RebuildCommanderRow(catalog, filter);
        RebuildCriteriaRow(filter);
        RebuildSortRow(filter, shownCount, totalCount);
    }

    public void Clear()
    {
        NodeChildren.Clear(_commanderRow);
        NodeChildren.Clear(_criteriaRow);
        NodeChildren.Clear(_sortRow);
    }

    private void RebuildCommanderRow(IContentCatalog catalog, LeaderboardFilter filter)
    {
        NodeChildren.Clear(_commanderRow);
        _commanderRow.AddChild(GroupLabel("COMMANDER"));
        _commanderRow.AddChild(LeaderboardChrome.CreatePillButton(
            "ALL",
            !filter.Commander.HasValue,
            () => _change(filter with { Commander = null })));

        foreach (CommanderDefinition commander in CommanderRoster.Order(catalog))
        {
            string shortName = commander.Name.Split(',')[0].Trim().ToUpperInvariant();
            Color accent = AstralPalette.ForFaction(commander.FactionTag);
            _commanderRow.AddChild(LeaderboardChrome.CreatePillButton(
                shortName,
                filter.Commander == commander.Id,
                () => _change(filter with { Commander = commander.Id }),
                accent));
        }
    }

    private void RebuildCriteriaRow(LeaderboardFilter filter)
    {
        NodeChildren.Clear(_criteriaRow);
        AddModeButtons(_criteriaRow, filter);
        _criteriaRow.AddChild(AstralUiKit.CreateVerticalRule(18.0f));
        AddOutcomeButtons(_criteriaRow, filter);
        _criteriaRow.AddChild(AstralUiKit.CreateVerticalRule(18.0f));
        AddDepthButtons(_criteriaRow, filter);
    }

    private void RebuildSortRow(LeaderboardFilter filter, int shownCount, int totalCount)
    {
        NodeChildren.Clear(_sortRow);
        _sortRow.AddChild(GroupLabel("SORT BY"));

        AddSortButton(_sortRow, "SCORE", LeaderboardSortKind.Score, filter);
        AddSortButton(_sortRow, "DEPTH", LeaderboardSortKind.Depth, filter);
        AddSortButton(_sortRow, "ELITES", LeaderboardSortKind.Elites, filter);
        AddSortButton(_sortRow, "HULL %", LeaderboardSortKind.HullPercent, filter);
        AddSortButton(_sortRow, "RECENT", LeaderboardSortKind.Recent, filter);

        var countLbl = new Label
        {
            Text = string.Create(CultureInfo.InvariantCulture, $"SHOWING {shownCount} OF {totalCount}"),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(countLbl, 10, AstralPalette.TextMuted, bold: true);
        _sortRow.AddChild(countLbl);

        if (filter.HasActiveFilters)
        {
            Button resetBtn = AstralUiKit.CreateGhostButton("RESET FILTERS", minHeight: 26.0f, fontSize: 10);
            resetBtn.Pressed += _reset;
            _sortRow.AddChild(resetBtn);
        }
    }

    private void AddModeButtons(HBoxContainer row, LeaderboardFilter filter)
    {
        row.AddChild(LeaderboardChrome.CreatePillButton("ALL MODES", !filter.Mode.HasValue, () => _change(filter with { Mode = null })));
        row.AddChild(LeaderboardChrome.CreatePillButton(
            BattleModeText.Badge(BattleModeKind.TacticalClash),
            filter.Mode == BattleModeKind.TacticalClash,
            () => _change(filter with { Mode = BattleModeKind.TacticalClash })));
        row.AddChild(LeaderboardChrome.CreatePillButton(
            BattleModeText.Badge(BattleModeKind.RealtimeBlitz),
            filter.Mode == BattleModeKind.RealtimeBlitz,
            () => _change(filter with { Mode = BattleModeKind.RealtimeBlitz })));
    }

    private void AddOutcomeButtons(HBoxContainer row, LeaderboardFilter filter)
    {
        row.AddChild(LeaderboardChrome.CreatePillButton("ALL RESULTS", filter.Outcome == LeaderboardOutcomeFilter.All, () => _change(filter with { Outcome = LeaderboardOutcomeFilter.All })));
        row.AddChild(LeaderboardChrome.CreatePillButton("VICTORIES", filter.Outcome == LeaderboardOutcomeFilter.Victories, () => _change(filter with { Outcome = LeaderboardOutcomeFilter.Victories }), AstralPalette.HpGreen));
        row.AddChild(LeaderboardChrome.CreatePillButton("DEFEATS", filter.Outcome == LeaderboardOutcomeFilter.Defeats, () => _change(filter with { Outcome = LeaderboardOutcomeFilter.Defeats }), AstralPalette.EnemyAccent));
    }

    private void AddDepthButtons(HBoxContainer row, LeaderboardFilter filter)
    {
        row.AddChild(LeaderboardChrome.CreatePillButton("ANY DEPTH", !filter.BreachDepth.HasValue, () => _change(filter with { BreachDepth = null })));
        for (int depth = BreachDepthModifiers.MinBreachDepth; depth <= BreachDepthModifiers.MaxBreachDepth; depth++)
        {
            int target = depth;
            row.AddChild(LeaderboardChrome.CreatePillButton(
                string.Create(CultureInfo.InvariantCulture, $"D{target}"),
                filter.BreachDepth == target,
                () => _change(filter with { BreachDepth = target })));
        }
    }

    private void AddSortButton(HBoxContainer row, string label, LeaderboardSortKind sort, LeaderboardFilter filter) =>
        row.AddChild(LeaderboardChrome.CreatePillButton(label, filter.Sort == sort, () => _change(filter with { Sort = sort }), AstralPalette.PlayerAccent));

    private static HBoxContainer NewFilterRow(VBoxContainer parent)
    {
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 6);
        parent.AddChild(row);
        return row;
    }

    private static Label GroupLabel(string text)
    {
        var label = new Label
        {
            Text = text,
            CustomMinimumSize = new Vector2(76.0f, 0.0f),
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(label, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        return label;
    }
}
