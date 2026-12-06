using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Rankings tab: multi-axis filter bar, ranked expedition table, and detailed dossier inspector.</summary>
internal sealed class LeaderboardRankingsPage
{
    private readonly ArtLibrary _art;
    private readonly LeaderboardFilterBar _filterBar;
    private readonly VBoxContainer _rowsHost;
    private readonly LeaderboardDossierView _dossier;

    public LeaderboardRankingsPage(ArtLibrary art, VBoxContainer host, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(signals);
        _art = art;

        Page = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        Page.AddThemeConstantOverride("separation", 10);
        host.AddChild(Page);

        _filterBar = new LeaderboardFilterBar(Page, signals.Query.ChangeFilter, signals.Query.ResetFilters);

        var split = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        split.AddThemeConstantOverride("separation", 12);
        Page.AddChild(split);

        _rowsHost = BuildTableColumn(split);
        _dossier = new LeaderboardDossierView(art, split, signals.Navigation.LoadSeed);
    }

    public VBoxContainer Page { get; }

    public void Show(LeaderboardState state, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);

        IReadOnlyList<LeaderboardEntrySnapshot> entries = state.FilteredEntries();
        _filterBar.Show(state.Catalog, state.Filter, entries.Count, state.Meta.Leaderboard.Count);

        NodeChildren.Clear(_rowsHost);
        if (entries.Count == 0)
        {
            AddEmptyMessage(state.Meta.Leaderboard.Count == 0
                ? "No completed expeditions recorded yet. Finish a campaign to populate the Breach Leaderboard."
                : "No ranked expeditions match the active filters.");
        }
        else
        {
            IReadOnlyList<LeaderboardRowModel> rows = LeaderboardRowMapper.Map(entries, state.Catalog);
            foreach (LeaderboardRowModel row in rows)
            {
                bool selected = state.SelectedRunId == row.RunId;
                bool highlighted = state.HighlightedRunId == row.RunId;
                _rowsHost.AddChild(LeaderboardRunRow.Create(_art, row, selected, highlighted, signals.Query.SelectRun));
            }
        }

        LeaderboardDossierModel? dossier = state.ResolveSelectedRun() is { } match
            ? LeaderboardDossierMapper.Map(match.Run, match.OverallRank, state.Catalog)
            : null;
        _dossier.Show(dossier);
    }

    public void Clear()
    {
        _filterBar.Clear();
        NodeChildren.Clear(_rowsHost);
        _dossier.Clear();
    }

    private void AddEmptyMessage(string message)
    {
        VBoxContainer tray = LeaderboardChrome.AddTray(_rowsHost, AstralPalette.Hairline, padX: 16, padY: 24, separation: 6);
        var label = new Label
        {
            Text = message,
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(label, 12, AstralPalette.TextMuted);
        tray.AddChild(label);
    }

    private static VBoxContainer BuildTableColumn(HBoxContainer split)
    {
        var tableCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(672.0f, 0.0f)
        };
        tableCol.AddThemeConstantOverride("separation", 6);
        split.AddChild(tableCol);

        AddColumnHeader(tableCol);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        tableCol.AddChild(scroll);

        var rowsHost = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        rowsHost.AddThemeConstantOverride("separation", 5);
        scroll.AddChild(rowsHost);
        return rowsHost;
    }

    private static void AddColumnHeader(VBoxContainer tableCol)
    {
        HBoxContainer row = LeaderboardChrome.AddHorizontalTray(tableCol, AstralPalette.Hairline, padX: 10, padY: 4, separation: 8);
        row.AddChild(LeaderboardChrome.CreateColumnLabel("RANK", 32.0f, HorizontalAlignment.Left, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("GRD", 32.0f, HorizontalAlignment.Left, AstralPalette.TextDim, 9));

        var cmdLbl = new Label { Text = "COMMANDER", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        AstralUiKit.StyleMonoLabel(cmdLbl, 9, AstralPalette.TextDim, bold: true);
        row.AddChild(cmdLbl);

        row.AddChild(LeaderboardChrome.CreateColumnLabel("SCORE", 58.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("DEPTH", 58.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("MODE", 46.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("END", 40.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("W / E", 50.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 9));
        row.AddChild(LeaderboardChrome.CreateColumnLabel("DOSSIER", 64.0f, HorizontalAlignment.Center, AstralPalette.TextDim, 9));
    }
}
