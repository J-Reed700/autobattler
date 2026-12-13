using System.Collections.Immutable;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Reusable tabbed causal recount board shared by the live <see cref="BattleRecountDrawer"/> and the post-battle
/// Breach Spoils debrief modal. Updates rows in place to preserve live tooltips during clashes.
/// </summary>
internal sealed class RecountBoardView
{
    private readonly VBoxContainer _root;
    private readonly VBoxContainer _rows;
    private readonly Label _emptyLabel;
    private readonly List<RecountBarRow> _rowViews = [];
    private readonly PulseSparklineView _sparkline;
    private readonly Label _totals;
    private readonly Dictionary<RecountMetric, Button> _metricButtons = [];
    private readonly Dictionary<Faction, Button> _factionButtons = [];

    private BattleTelemetrySnapshot? _snapshot;
    private RecountMetric _metric = RecountMetric.Damage;
    private Faction _faction = Faction.Player;

    public RecountBoardView(Control parent)
    {
        _root = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        _root.AddThemeConstantOverride("separation", 8);
        parent.AddChild(_root);

        AddControlsRow(_root);
        _totals = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(_totals, 9, AstralPalette.TextDim, bold: false);
        _root.AddChild(_totals);

        _rows = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        _rows.AddThemeConstantOverride("separation", 6);
        _root.AddChild(_rows);

        _emptyLabel = new Label { Text = RecountText.EmptyActivity, Visible = false };
        AstralUiKit.StyleMonoLabel(_emptyLabel, 10, AstralPalette.TextDim, bold: false);
        _rows.AddChild(_emptyLabel);

        _sparkline = new PulseSparklineView();
        _root.AddChild(_sparkline);
        RefreshTabStyles();
    }

    public void Show(BattleTelemetrySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _snapshot = snapshot;
        Render();
    }

    private void AddControlsRow(VBoxContainer parent)
    {
        var bar = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        bar.AddThemeConstantOverride("separation", 4);
        parent.AddChild(bar);

        AddMetricButton(bar, RecountMetric.Damage);
        AddMetricButton(bar, RecountMetric.Causal);
        AddMetricButton(bar, RecountMetric.Tanked);
        AddMetricButton(bar, RecountMetric.Healing);
        bar.AddChild(new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore });
        AddFactionButton(bar, Faction.Player);
        AddFactionButton(bar, Faction.Enemy);
    }

    private void AddMetricButton(HBoxContainer bar, RecountMetric metric)
    {
        Button btn = AstralUiKit.CreateGhostButton(RecountText.MetricTabLabel(metric), minHeight: 24.0f, fontSize: 9);
        btn.Pressed += () => SelectMetric(metric);
        bar.AddChild(btn);
        _metricButtons[metric] = btn;
    }

    private void AddFactionButton(HBoxContainer bar, Faction faction)
    {
        Button btn = AstralUiKit.CreateGhostButton(RecountText.FactionTabLabel(faction), minHeight: 24.0f, fontSize: 9);
        btn.Pressed += () => SelectFaction(faction);
        bar.AddChild(btn);
        _factionButtons[faction] = btn;
    }

    private void SelectMetric(RecountMetric metric)
    {
        _metric = metric;
        RefreshTabStyles();
        Render();
    }

    private void SelectFaction(Faction faction)
    {
        _faction = faction;
        RefreshTabStyles();
        Render();
    }

    private void RefreshTabStyles()
    {
        foreach ((RecountMetric metric, Button btn) in _metricButtons)
        {
            AstralUiKit.ApplySegmentedState(btn, metric == _metric, MetricPrimaryColor(metric));
        }

        foreach ((Faction faction, Button btn) in _factionButtons)
        {
            Color accent = faction == Faction.Player ? AstralPalette.PlayerAccent : AstralPalette.EnemyAccent;
            AstralUiKit.ApplySegmentedState(btn, faction == _faction, accent);
        }
    }

    private void Render()
    {
        if (_snapshot is null)
        {
            return;
        }

        _totals.Text = RecountMapper.MapDebrief(_snapshot).TotalsCaption;
        ImmutableArray<RecountRowModel> rows = RecountMapper.MapRows(_snapshot, _faction, _metric);
        _emptyLabel.Visible = rows.IsEmpty;

        (Color primary, Color secondary) = ColorsFor(_metric);
        while (_rowViews.Count < rows.Length)
        {
            _rowViews.Add(new RecountBarRow(_rows));
        }

        for (int i = 0; i < _rowViews.Count; i++)
        {
            bool active = i < rows.Length;
            _rowViews[i].Root.Visible = active;
            if (active)
            {
                _rowViews[i].Update(rows[i], primary, secondary);
            }
        }

        _sparkline.ShowPoints(RecountMapper.MapSparkline(_snapshot));
    }

    private static Color MetricPrimaryColor(RecountMetric metric) => ColorsFor(metric).Primary;

    private static (Color Primary, Color Secondary) ColorsFor(RecountMetric metric) => metric switch
    {
        RecountMetric.Damage => (AstralPalette.PlayerAccent, AstralPalette.KineticCrimson),
        RecountMetric.Causal => (AstralPalette.ShieldCyan, AstralPalette.TierApexGold),
        RecountMetric.Tanked => (AstralPalette.AccentBrass, AstralPalette.ShieldCyan),
        RecountMetric.Healing => (AstralPalette.HpGreen, AstralPalette.TextDim),
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unhandled recount metric.")
    };
}
