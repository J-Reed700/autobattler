using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>
/// Built scene for <see cref="LeaderboardOverlay"/>: centered 1160x690 Monolith Tactical modal holding career KPIs,
/// segmented navigation tabs, and all four analytics/ranking pages.
/// </summary>
internal sealed class LiveLeaderboard
{
    private readonly LeaderboardState _state;
    private readonly LeaderboardSignals _signals;
    private readonly LeaderboardHeaderBar _header;
    private readonly SegmentedTabs<LeaderboardTab> _tabs = new();
    private readonly LeaderboardRankingsPage _rankings;
    private readonly LeaderboardCommandersPage _commanders;
    private readonly LeaderboardRecordsPage _records;
    private readonly LeaderboardHistoryPage _history;

    public LiveLeaderboard(ArtLibrary art, Control overlay, LeaderboardState state, LeaderboardSignals signals)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(overlay);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);

        _state = state;
        _signals = signals;
        AstralUiKit.ConfigureModalOverlay(overlay);

        VBoxContainer rootColumn = BuildFrame(overlay);
        _header = new LeaderboardHeaderBar(rootColumn, signals.Navigation.Close);
        BuildTabStrip(rootColumn);
        rootColumn.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.45f));

        var pageHost = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        rootColumn.AddChild(pageHost);

        _rankings = new LeaderboardRankingsPage(art, pageHost, signals);
        _commanders = new LeaderboardCommandersPage(art, pageHost, signals);
        _records = new LeaderboardRecordsPage(pageHost, signals);
        _history = new LeaderboardHistoryPage(pageHost, signals);

        _tabs.AddPage(LeaderboardTab.Rankings, _rankings.Page);
        _tabs.AddPage(LeaderboardTab.Commanders, _commanders.Page);
        _tabs.AddPage(LeaderboardTab.Records, _records.Page);
        _tabs.AddPage(LeaderboardTab.History, _history.Page);
    }

    public void Show()
    {
        if (!_state.HasData)
        {
            return;
        }

        _header.Show(LeaderboardAnalyticsMapper.Header(_state.Meta));
        _tabs.Select(_state.Tab);
        ClearInactivePages(_state.Tab);

        switch (_state.Tab)
        {
            case LeaderboardTab.Rankings:
                _rankings.Show(_state, _signals);
                break;
            case LeaderboardTab.Commanders:
                _commanders.Show(_state);
                break;
            case LeaderboardTab.Records:
                _records.Show(_state);
                break;
            case LeaderboardTab.History:
                _history.Show(_state);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_state.Tab), _state.Tab, "Unsupported leaderboard tab.");
        }
    }

    private void ClearInactivePages(LeaderboardTab active)
    {
        if (active != LeaderboardTab.Rankings)
        {
            _rankings.Clear();
        }

        if (active != LeaderboardTab.Commanders)
        {
            _commanders.Clear();
        }

        if (active != LeaderboardTab.Records)
        {
            _records.Clear();
        }

        if (active != LeaderboardTab.History)
        {
            _history.Clear();
        }
    }

    private void BuildTabStrip(VBoxContainer rootColumn)
    {
        var strip = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        strip.AddThemeConstantOverride("separation", 8);
        rootColumn.AddChild(strip);

        AddTabButton(strip, LeaderboardTab.Rankings, "RANKINGS");
        AddTabButton(strip, LeaderboardTab.Commanders, "COMMANDERS");
        AddTabButton(strip, LeaderboardTab.Records, "RECORDS & MATRIX");
        AddTabButton(strip, LeaderboardTab.History, "HISTORY & GUIDE");
    }

    private void AddTabButton(HBoxContainer strip, LeaderboardTab tab, string label)
    {
        Button btn = AstralUiKit.CreateSecondaryButton(label, minHeight: 34.0f, fontSize: 11);
        btn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _tabs.RegisterButton(tab, btn);
        btn.Pressed += () => _signals.Navigation.SelectTab(tab);
        strip.AddChild(btn);
    }

    private static VBoxContainer BuildFrame(Control overlay)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 32);
        margin.AddThemeConstantOverride("margin_right", 32);
        margin.AddThemeConstantOverride("margin_top", 24);
        margin.AddThemeConstantOverride("margin_bottom", 24);
        overlay.AddChild(margin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        margin.AddChild(center);

        return AddCardColumn(BuildCardShell(center));
    }

    private static VBoxContainer BuildCardShell(CenterContainer center)
    {
        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(1160.0f, 690.0f),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 22));
        center.AddChild(card);

        var shell = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        shell.AddThemeConstantOverride("separation", 0);
        card.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));
        return shell;
    }

    private static VBoxContainer AddCardColumn(VBoxContainer shell)
    {
        var inner = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        inner.AddThemeConstantOverride("margin_left", 22);
        inner.AddThemeConstantOverride("margin_right", 22);
        inner.AddThemeConstantOverride("margin_top", 16);
        inner.AddThemeConstantOverride("margin_bottom", 16);
        shell.AddChild(inner);

        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        column.AddThemeConstantOverride("separation", 10);
        inner.AddChild(column);
        return column;
    }
}
