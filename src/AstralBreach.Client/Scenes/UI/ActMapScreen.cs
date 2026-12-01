using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Act Star-Chart navigation screen with matte tactical Top Run HUD, Relic Strip,
/// atmospheric painted Act backdrop shader, illuminated Celestial Astrolabe star-lanes,
/// bespoke beveled node medallions, Commander Pin, and Enemy Squad Sector Dossier.
/// </summary>
public sealed partial class ActMapScreen : Control
{
    internal readonly record struct ActThemeInfo(
        string Title,
        string Subtitle,
        string BackdropKey,
        Color Accent);

    internal static ActThemeInfo GetActTheme(int actNumber) => new(
        StarChartTheme.GetActTitle(actNumber),
        StarChartTheme.GetActSubtitle(actNumber),
        StarChartTheme.GetActBackdropKey(actNumber),
        StarChartTheme.GetActAccent(actNumber));

    private IContentCatalog? _catalog;
    private RunSnapshot? _snapshot;
    private string? _dismissedSummary;
    private Color _currentHeaderAccent = Colors.Transparent;
    private bool _uiBuilt;

    private SwitchableBackdrop? _backdrop;
    private PanelContainer? _hudBar;
    private ColorRect? _hudAccentStrip;
    private Label? _actEyebrowLabel;
    private Label? _actTitleLabel;
    private TextureRect? _commanderPortrait;
    private Label? _commanderInitialLabel;
    private Label? _commanderNameLabel;
    private Label? _hpLabel;
    private Label? _salvageLabel;
    private Label? _floorLabel;
    private ColorRect? _depthDivider;
    private Control? _depthCell;
    private Label? _depthLabel;
    private Button? _modePillButton;
    private HBoxContainer? _relicStrip;
    private Button? _deckButton;

    private Control? _mapArea;
    private StarChartFolioSurface? _folioSurface;
    private StarChartLanesCanvas? _lanesCanvas;
    private Control? _nodeLayer;
    private StarChartSketchCanvas? _sketchCanvas;
    private StarChartCommanderPin? _commanderPin;
    private StarChartLegendBar? _legendBar;
    private StarChartDossierPanel? _dossierPanel;
    private PanelContainer? _toastBanner;
    private Label? _toastLabel;

    private IReadOnlyList<StarChartNodeView> _nodeViews = [];
    private IReadOnlyList<StarChartEdgeView> _edgeViews = [];
    private Dictionary<MapNodeId, Vector2> _nodePositions = [];
    private readonly List<StarChartNodeWidget> _nodeWidgets = [];
    private HashSet<MapNodeId> _previewNodes = [];
    private MapNodeType? _filterType;
    private bool _filterHazard;
    private int _lastActNumber;

    public event Action<MapNodeId>? NodeSelected;
    public event Action? ViewDeckRequested;
    public event Action? ToggleModeRequested;
    public event Action? SaveAndReturnToTitleRequested;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        if (_snapshot is not null && _catalog is not null)
        {
            ApplySnapshot(_snapshot, _catalog);
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        _catalog = catalog;

        BuildUiIfNeeded();
        ApplySnapshot(snapshot, catalog);
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;

        _backdrop = new SwitchableBackdrop("bg_act_map", scrimAlpha: 0.62f);
        AddChild(_backdrop.Host);
        _backdrop.Show("bg_act_map");

        var rootCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        rootCol.SetAnchorsPreset(LayoutPreset.FullRect);
        rootCol.AddThemeConstantOverride("separation", 0);
        AddChild(rootCol);

        BuildTopHudBar(rootCol);
        BuildMapStage(rootCol);
    }

    private void BuildMapStage(VBoxContainer rootCol)
    {
        _mapArea = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Pass };
        _mapArea.Resized += RelayoutNodesAndLanes;
        rootCol.AddChild(_mapArea);

        _folioSurface = new StarChartFolioSurface();
        _mapArea.AddChild(_folioSurface);

        _lanesCanvas = new StarChartLanesCanvas();
        _lanesCanvas.SetAnchorsPreset(LayoutPreset.FullRect);
        _mapArea.AddChild(_lanesCanvas);

        _nodeLayer = new Control { MouseFilter = MouseFilterEnum.Pass };
        _nodeLayer.SetAnchorsPreset(LayoutPreset.FullRect);
        _mapArea.AddChild(_nodeLayer);

        _commanderPin = new StarChartCommanderPin();
        _nodeLayer.AddChild(_commanderPin);

        _sketchCanvas = new StarChartSketchCanvas();
        _mapArea.AddChild(_sketchCanvas);

        AttachLegendAndDossier(_mapArea);
        BuildToastBanner(_mapArea);
    }

    private void AttachLegendAndDossier(Control mapArea)
    {
        var legendHost = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore, GrowHorizontal = GrowDirection.End, GrowVertical = GrowDirection.Begin };
        legendHost.SetAnchorsPreset(LayoutPreset.BottomLeft);
        legendHost.AddThemeConstantOverride("margin_left", 28);
        legendHost.AddThemeConstantOverride("margin_bottom", 22);
        _legendBar = new StarChartLegendBar();
        WireLegendAndSketch(_legendBar);
        legendHost.AddChild(_legendBar);
        mapArea.AddChild(legendHost);

        var dossierHost = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore, GrowHorizontal = GrowDirection.Begin, GrowVertical = GrowDirection.Begin };
        dossierHost.SetAnchorsPreset(LayoutPreset.BottomRight);
        dossierHost.AddThemeConstantOverride("margin_right", 30);
        dossierHost.AddThemeConstantOverride("margin_bottom", 22);
        _dossierPanel = new StarChartDossierPanel();
        dossierHost.AddChild(_dossierPanel);
        mapArea.AddChild(dossierHost);
    }

    private void WireLegendAndSketch(StarChartLegendBar legendBar)
    {
        legendBar.FilterChanged += (type, hazard) =>
        {
            _filterType = type;
            _filterHazard = hazard;
            _lanesCanvas?.SetFilterState(type, hazard);
            RefreshNodeVisualFocus();
        };
        legendBar.SketchModeToggled += enabled => _sketchCanvas?.SetSketchMode(enabled);
        legendBar.InkColorSelected += idx => _sketchCanvas?.SetInkColorIndex(idx);
        legendBar.UndoSketchRequested += () => _sketchCanvas?.UndoStroke();
        legendBar.ClearSketchRequested += () => _sketchCanvas?.ClearStrokes();
        if (_sketchCanvas is not null)
        {
            _sketchCanvas.StrokeCountChanged += count => legendBar.UpdateStrokeCount(count);
        }
    }

    private void BuildTopHudBar(VBoxContainer rootCol)
    {
        _hudBar = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0f, 62f),
            MouseFilter = MouseFilterEnum.Stop
        };
        _hudBar.AddThemeStyleboxOverride("panel", CreateCommandBarStyle());
        rootCol.AddChild(_hudBar);

        var hudStack = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        hudStack.AddThemeConstantOverride("separation", 0);
        _hudBar.AddChild(hudStack);

        _hudAccentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.PlayerAccent, 2f);
        hudStack.AddChild(_hudAccentStrip);
        ApplyHeaderAccent(AstralPalette.PlayerAccent);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        hudStack.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);

        var actHeaderCol = new VBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        actHeaderCol.AddThemeConstantOverride("separation", 1);
        row.AddChild(actHeaderCol);

        _actEyebrowLabel = new Label { Text = "OUTER CITADEL BREACH", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleEyebrowLabel(_actEyebrowLabel, AstralPalette.TextSecondary, 9);
        actHeaderCol.AddChild(_actEyebrowLabel);

        _actTitleLabel = new Label { Text = "ACT 1 / 3 — THE ASTRAL PERIMETER", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(_actTitleLabel, 14, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        actHeaderCol.AddChild(_actTitleLabel);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(34f, 34f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, AstralPalette.HairlineStrong, cornerRadius: 2, borderWidth: 1, shadowSize: 0));
        row.AddChild(portraitFrame);

        _commanderPortrait = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false
        };
        portraitFrame.AddChild(_commanderPortrait);

        _commanderInitialLabel = new Label
        {
            Text = "V",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_commanderInitialLabel, 14, AstralPalette.AccentBrass, bold: true);
        portraitFrame.AddChild(_commanderInitialLabel);

        _commanderNameLabel = new Label
        {
            Text = "Commander",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Pass
        };
        AstralUiKit.StyleBodyLabel(_commanderNameLabel, 14, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(_commanderNameLabel);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        VBoxContainer hpCell = AstralUiKit.CreateTelemetryCell("HULL HP", "75/75", out _hpLabel, AstralPalette.HpGreen, valueFontSize: 14);
        hpCell.MouseFilter = MouseFilterEnum.Stop;
        hpCell.TooltipText = "Commander Hull Integrity (HP)";
        row.AddChild(hpCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        VBoxContainer salvageCell = AstralUiKit.CreateTelemetryCell("SALVAGE", "80 ◈", out _salvageLabel, AstralPalette.AccentBrass, valueFontSize: 14);
        salvageCell.MouseFilter = MouseFilterEnum.Stop;
        salvageCell.TooltipText = "Salvage Currency";
        row.AddChild(salvageCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        VBoxContainer floorCell = AstralUiKit.CreateTelemetryCell("SECTOR", "FLOOR 0 / 12", out _floorLabel, AstralPalette.TextPrimary, valueFontSize: 14);
        floorCell.MouseFilter = MouseFilterEnum.Stop;
        floorCell.TooltipText = "Current Act & Sector Floor Progress";
        row.AddChild(floorCell);

        _depthDivider = AstralUiKit.CreateVerticalRule(26f);
        _depthDivider.Visible = false;
        row.AddChild(_depthDivider);

        VBoxContainer depthCell = AstralUiKit.CreateTelemetryCell("BREACH", "DEPTH 0", out _depthLabel, AstralPalette.AccentBrass, valueFontSize: 14);
        depthCell.MouseFilter = MouseFilterEnum.Stop;
        depthCell.TooltipText = "Breach Depth Modifiers";
        depthCell.Visible = false;
        _depthCell = depthCell;
        row.AddChild(depthCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        var relicScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = MouseFilterEnum.Pass
        };
        row.AddChild(relicScroll);

        _relicStrip = new HBoxContainer { SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Pass };
        _relicStrip.AddThemeConstantOverride("separation", 6);
        relicScroll.AddChild(_relicStrip);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        var utilityGroup = new HBoxContainer { SizeFlagsVertical = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Pass };
        utilityGroup.AddThemeConstantOverride("separation", 6);
        row.AddChild(utilityGroup);

        _modePillButton = AstralUiKit.CreateGhostButton("MODE: CLASH", minHeight: 32f, fontSize: 11);
        _modePillButton.TooltipText = "Click to switch between Tactical Clash and Real-Time Blitz.";
        _modePillButton.Pressed += () => ToggleModeRequested?.Invoke();
        utilityGroup.AddChild(_modePillButton);

        _deckButton = AstralUiKit.CreateGhostButton("DECK (12)", minHeight: 32f, fontSize: 11);
        _deckButton.Pressed += () => ViewDeckRequested?.Invoke();
        utilityGroup.AddChild(_deckButton);

        Button menuBtn = AstralUiKit.CreateGhostButton("MENU", minHeight: 32f, fontSize: 11);
        menuBtn.TooltipText = "Save & Return to Title";
        menuBtn.Pressed += () => SaveAndReturnToTitleRequested?.Invoke();
        utilityGroup.AddChild(menuBtn);
    }

    private void BuildToastBanner(Control mapArea)
    {
        var topCenter = new MarginContainer { Visible = true, MouseFilter = MouseFilterEnum.Ignore };
        topCenter.SetAnchorsPreset(LayoutPreset.TopWide);
        topCenter.AddThemeConstantOverride("margin_left", 160);
        topCenter.AddThemeConstantOverride("margin_right", 160);
        topCenter.AddThemeConstantOverride("margin_top", 56);
        mapArea.AddChild(topCenter);

        _toastBanner = new PanelContainer
        {
            Visible = false,
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Stop
        };
        _toastBanner.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.HairlineStrong, cornerRadius: 3, borderWidth: 1, shadowSize: 12));
        topCenter.AddChild(_toastBanner);

        var toastStack = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        toastStack.AddThemeConstantOverride("separation", 0);
        _toastBanner.AddChild(toastStack);
        toastStack.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 7);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        toastStack.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);

        var starIcon = new Label { Text = "◈", VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(starIcon, 12, AstralPalette.AccentBrass, bold: true);
        row.AddChild(starIcon);

        _toastLabel = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(220f, 0f)
        };
        AstralUiKit.StyleBodyLabel(_toastLabel, 13, AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(_toastLabel);

        Button dismissBtn = AstralUiKit.CreateGhostButton("✕", 26f, 11);
        dismissBtn.CustomMinimumSize = new Vector2(28f, 26f);
        dismissBtn.Pressed += OnDismissToast;
        row.AddChild(dismissBtn);
    }

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_lastActNumber != 0 && _lastActNumber != snapshot.Progress.ActNumber)
        {
            _sketchCanvas?.ClearStrokes();
        }

        _lastActNumber = snapshot.Progress.ActNumber;
        Color actAccent = StarChartTheme.GetActAccent(snapshot.Progress.ActNumber);
        _backdrop?.Show(StarChartTheme.GetActBackdropKey(snapshot.Progress.ActNumber));
        ApplyHeaderAccent(actAccent);

        if (_actEyebrowLabel is not null)
        {
            _actEyebrowLabel.Text = StarChartTheme.GetActSubtitle(snapshot.Progress.ActNumber).ToUpperInvariant();
            _actEyebrowLabel.AddThemeColorOverride("font_color", actAccent.Lerp(AstralPalette.TextSecondary, 0.35f));
        }

        if (_actTitleLabel is not null)
        {
            _actTitleLabel.Text = $"ACT {snapshot.Progress.ActNumber} / {snapshot.Progress.TotalActs} — {StarChartTheme.GetActTitle(snapshot.Progress.ActNumber)}";
        }

        ApplyCommanderHeader(snapshot);
        ApplyTelemetryReadouts(snapshot);
        PopulateRelicStrip(snapshot);
        RefreshToast(snapshot.Progress.LastEventSummary);
        RebuildStarChart(snapshot, catalog);
        _dossierPanel?.ShowNode(null);
    }

    private void ApplyCommanderHeader(RunSnapshot snapshot)
    {
        if (_commanderPortrait is not null && _commanderInitialLabel is not null)
        {
            Texture2D? portrait = ArtRegistry.GetUnitPortrait(snapshot.Commander.Definition.UnitDefId);
            _commanderPortrait.Texture = portrait;
            _commanderPortrait.Visible = portrait is not null;
            _commanderInitialLabel.Visible = portrait is null;
            _commanderInitialLabel.Text = NameInitialText.For(snapshot.Commander.Definition.Name);
        }

        if (_commanderNameLabel is not null)
        {
            _commanderNameLabel.Text = snapshot.Commander.Definition.Name;
            _commanderNameLabel.TooltipText = string.IsNullOrWhiteSpace(snapshot.Commander.Definition.Title)
                ? snapshot.Commander.Definition.Name
                : $"{snapshot.Commander.Definition.Name} — {snapshot.Commander.Definition.Title}";
        }
    }

    private void ApplyTelemetryReadouts(RunSnapshot snapshot)
    {
        if (_hpLabel is not null)
        {
            _hpLabel.Text = $"{snapshot.Commander.CurrentHp}/{snapshot.Commander.MaxHp}";
            _hpLabel.AddThemeColorOverride("font_color", HullColor.For(snapshot.Commander.CurrentHp, snapshot.Commander.MaxHp));
        }

        if (_salvageLabel is not null)
        {
            _salvageLabel.Text = $"{snapshot.Inventory.Salvage} ◈";
        }

        if (_floorLabel is not null)
        {
            int curFloor = snapshot.Map.Route.CurrentNodeId.HasValue && snapshot.Map.TryGetNode(snapshot.Map.Route.CurrentNodeId.Value) is { } cn ? cn.Placement.Floor + 1 : 0;
            _floorLabel.Text = $"FLOOR {curFloor} / {snapshot.Map.TotalFloors}";
        }

        ApplyDepthTelemetry(snapshot);
        ApplyModeAndDeckButtons(snapshot);
    }

    private void ApplyDepthTelemetry(RunSnapshot snapshot)
    {
        if (_depthCell is null || _depthDivider is null || _depthLabel is null)
        {
            return;
        }

        bool showDepth = snapshot.Settings.BreachDepth > 0;
        _depthCell.Visible = showDepth;
        _depthDivider.Visible = showDepth;
        if (!showDepth)
        {
            return;
        }

        BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(snapshot.Settings.BreachDepth);
        _depthLabel.Text = $"DEPTH {snapshot.Settings.BreachDepth}";
        _depthLabel.AddThemeColorOverride("font_color", snapshot.Settings.BreachDepth >= 3 ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass);
        _depthCell.TooltipText = $"{mods.Title}: {string.Join(" ", mods.ActiveRuleSummaries)}";
    }

    private void ApplyModeAndDeckButtons(RunSnapshot snapshot)
    {
        if (_modePillButton is not null)
        {
            _modePillButton.Text = snapshot.Settings.Mode == BattleModeKind.TacticalClash ? "MODE: CLASH" : "MODE: BLITZ";
        }

        if (_deckButton is not null)
        {
            int stashCount = snapshot.Inventory.ItemStash.Count;
            _deckButton.Text = stashCount > 0 ? $"DECK ({snapshot.Inventory.Deck.Count} · {stashCount} GEAR)" : $"DECK ({snapshot.Inventory.Deck.Count})";
            _deckButton.AddThemeColorOverride("font_color", stashCount > 0 ? AstralPalette.AccentBrass : AstralPalette.TextSecondary);
            _deckButton.TooltipText = stashCount > 0
                ? $"Open Command Deck & Cybernetic Armory ({stashCount} unequipped gear item(s) in stash!)"
                : "Open Command Deck & Cybernetic Armory";
        }
    }

    private void RebuildStarChart(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_nodeLayer is null || _lanesCanvas is null || _commanderPin is null)
        {
            return;
        }

        HashSet<MapNodeId> visited = [.. snapshot.Map.Route.VisitedNodeIds];
        HashSet<MapNodeId> reachable = [.. snapshot.Map.Route.ReachableNodeIds];
        HashSet<MapNodeId> liveSubgraph = ComputeLiveSubgraph(snapshot.Map, snapshot.Map.Route.CurrentNodeId, reachable);

        _nodeViews = BuildNodeViews(snapshot, catalog, visited, reachable, liveSubgraph);
        _edgeViews = BuildEdgeViews(snapshot, visited, reachable, liveSubgraph);

        RebuildNodeWidgets();
        RelayoutNodesAndLanes();
    }

    private static HashSet<MapNodeId> ComputeLiveSubgraph(ActMapSnapshot map, MapNodeId? currentId, HashSet<MapNodeId> reachable)
    {
        var live = new HashSet<MapNodeId>();
        var queue = new Queue<MapNodeId>();
        if (currentId.HasValue)
        {
            live.Add(currentId.Value);
        }

        foreach (MapNodeId id in reachable)
        {
            if (live.Add(id))
            {
                queue.Enqueue(id);
            }
        }

        while (queue.Count > 0)
        {
            MapNodeSnapshot? node = map.TryGetNode(queue.Dequeue());
            if (node is null)
            {
                continue;
            }

            foreach (MapNodeId next in node.NextNodeIds)
            {
                if (live.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return live;
    }

    private static List<StarChartNodeView> BuildNodeViews(
        RunSnapshot snapshot, IContentCatalog catalog, HashSet<MapNodeId> visited, HashSet<MapNodeId> reachable, HashSet<MapNodeId> liveSubgraph)
    {
        var list = new List<StarChartNodeView>(snapshot.Map.Nodes.Count);
        foreach (MapNodeSnapshot node in snapshot.Map.Nodes)
        {
            bool isCurrent = snapshot.Map.Route.CurrentNodeId == node.Id;
            bool isReachable = reachable.Contains(node.Id);
            bool isVisited = visited.Contains(node.Id);
            (string headline, string detail) = ResolveNodePreview(node, catalog, snapshot);
            (string? bossName, UnitDefId? bossUnitId, List<UnitDefId> squad) = ResolveSquadMeta(node, catalog);
            (string statusText, Color statusColor) = ResolveStatusLabel(isReachable, isCurrent, isVisited);

            list.Add(new StarChartNodeView
            {
                Id = node.Id, Floor = node.Placement.Floor, Lane = node.Placement.Lane, NodeType = node.NodeType, Modifier = node.Threat.Modifier,
                JitterX = node.Placement.JitterX, JitterY = node.Placement.JitterY, IsVisited = isVisited, IsCurrent = isCurrent,
                IsReachable = isReachable, IsInLiveSubgraph = liveSubgraph.Contains(node.Id), NextNodeIds = node.NextNodeIds,
                Headline = headline, Detail = detail, StatusText = statusText, StatusColor = statusColor,
                BossDisplayName = bossName, BossUnitDefId = bossUnitId, SquadUnitDefIds = squad
            });
        }

        return list;
    }

    private static (string? BossName, UnitDefId? BossUnitId, List<UnitDefId> Squad) ResolveSquadMeta(MapNodeSnapshot node, IContentCatalog catalog)
    {
        if (!node.EncounterId.HasValue || !catalog.Encounters.TryGetValue(node.EncounterId.Value, out EncounterDefinition? enc))
        {
            return (null, null, []);
        }

        UnitDefId? bossId = null;
        string? bossName = null;
        var seen = new HashSet<UnitDefId>();
        var squad = new List<UnitDefId>();

        foreach (EnemySpawnSpec spawn in enc.Spawns)
        {
            if (seen.Add(spawn.UnitDefId))
            {
                squad.Add(spawn.UnitDefId);
            }

            if (!bossId.HasValue && catalog.Units.TryGetValue(spawn.UnitDefId, out UnitDefinition? def) && def.Profile.UnitClass == UnitClass.Boss)
            {
                bossId = spawn.UnitDefId;
                bossName = def.Name;
            }
        }

        if (node.NodeType == MapNodeType.Boss && !bossId.HasValue && squad.Count > 0)
        {
            bossId = squad[0];
            bossName = catalog.Units.TryGetValue(bossId.Value, out UnitDefinition? lead) ? lead.Name : enc.Name;
        }

        return (bossName, bossId, squad);
    }

    private static (string Text, Color Color) ResolveStatusLabel(bool isReachable, bool isCurrent, bool isVisited) =>
        isReachable ? ("ENTER SECTOR →", AstralPalette.AccentBrass)
        : isCurrent ? ("CURRENT POSITION", AstralPalette.TextPrimary)
        : isVisited ? ("CLEARED ✓", AstralPalette.HpGreen)
        : ("LOCKED", AstralPalette.TextDim);

    private static List<StarChartEdgeView> BuildEdgeViews(
        RunSnapshot snapshot,
        HashSet<MapNodeId> visited,
        HashSet<MapNodeId> reachable,
        HashSet<MapNodeId> liveSubgraph)
    {
        var edges = new List<StarChartEdgeView>();
        foreach (MapNodeSnapshot node in snapshot.Map.Nodes)
        {
            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                edges.Add(new StarChartEdgeView
                {
                    FromId = node.Id,
                    ToId = nextId,
                    IsTraversed = visited.Contains(node.Id) && visited.Contains(nextId),
                    IsImmediateReachable = snapshot.Map.Route.CurrentNodeId == node.Id && reachable.Contains(nextId),
                    IsInLiveSubgraph = liveSubgraph.Contains(node.Id) && liveSubgraph.Contains(nextId)
                });
            }
        }

        return edges;
    }

    private void RebuildNodeWidgets()
    {
        if (_nodeLayer is null) { return; }
        for (int i = 0; i < _nodeWidgets.Count; i++) { _nodeLayer.RemoveChild(_nodeWidgets[i]); _nodeWidgets[i].QueueFree(); }
        _nodeWidgets.Clear();

        for (int i = 0; i < _nodeViews.Count; i++)
        {
            var widget = new StarChartNodeWidget(_nodeViews[i]);
            widget.Clicked += OnNodeWidgetClicked;
            widget.HoveredChanged += OnNodeWidgetHovered;
            _nodeLayer.AddChild(widget);
            _nodeWidgets.Add(widget);
        }
    }

    private void RelayoutNodesAndLanes()
    {
        if (_snapshot is null || _mapArea is null || _lanesCanvas is null || _commanderPin is null || _catalog is null)
        {
            return;
        }

        Vector2 size = _mapArea.Size;
        if (size.X <= 20f || size.Y <= 20f)
        {
            return;
        }

        _nodePositions = StarChartLayoutSolver.ComputePositions(_nodeViews, _snapshot.Map.TotalFloors, _snapshot.Map.LanesPerFloor, size);
        for (int i = 0; i < _nodeWidgets.Count; i++)
        {
            if (_nodePositions.TryGetValue(_nodeWidgets[i].NodeId, out Vector2 center))
            {
                _nodeWidgets[i].SetCenterPosition(center);
            }
        }

        int currentFloor = _snapshot.Map.Route.CurrentNodeId.HasValue && _snapshot.Map.TryGetNode(_snapshot.Map.Route.CurrentNodeId.Value) is { } cn ? cn.Placement.Floor : -1;
        HashSet<int> reachableFloors = [];
        foreach (MapNodeId rId in _snapshot.Map.Route.ReachableNodeIds)
        {
            if (_snapshot.Map.TryGetNode(rId) is { } rNode)
            {
                reachableFloors.Add(rNode.Placement.Floor);
            }
        }

        _folioSurface?.SetChartState(_snapshot.Progress.ActNumber, _snapshot.Map.TotalFloors, currentFloor, reachableFloors, unchecked((int)(_snapshot.Settings.Seed & 0x7FFFFFFFUL)));
        _sketchCanvas?.SetBounds(StarChartLayoutSolver.GetFolioRect(size));
        _lanesCanvas.SetGraph(_snapshot.Progress.ActNumber, _snapshot.Map.TotalFloors, currentFloor, _nodeViews, _edgeViews, _nodePositions, reachableFloors);
        UpdateCommanderPinPosition(size);
    }

    private void UpdateCommanderPinPosition(Vector2 mapSize)
    {
        if (_snapshot is null || _commanderPin is null)
        {
            return;
        }

        Vector2 anchor = _snapshot.Map.Route.CurrentNodeId.HasValue && _nodePositions.TryGetValue(_snapshot.Map.Route.CurrentNodeId.Value, out Vector2 curPos)
            ? curPos - new Vector2(0f, 34f)
            : StarChartLayoutSolver.GetEmbarkationAnchor(mapSize) - new Vector2(0f, 16f);

        _commanderPin.UpdatePin(_snapshot.Commander.Definition.UnitDefId, anchor);
    }

    private void OnNodeWidgetClicked(MapNodeId nodeId)
    {
        NodeSelected?.Invoke(nodeId);
    }

    private void OnNodeWidgetHovered(StarChartNodeView? node)
    {
        _dossierPanel?.ShowNode(node);
        if (_lanesCanvas is null || _snapshot is null)
        {
            return;
        }

        if (node is null)
        {
            _previewNodes = [];
            _lanesCanvas.SetHoverPreview(null, [], []);
            RefreshNodeVisualFocus();
            return;
        }

        (HashSet<MapNodeId> pNodes, HashSet<(MapNodeId, MapNodeId)> pEdges) = BuildHoverTrajectory(node);
        _previewNodes = pNodes;
        _lanesCanvas.SetHoverPreview(node.Id, pNodes, pEdges);
        RefreshNodeVisualFocus();
    }

    private void RefreshNodeVisualFocus()
    {
        bool hasHover = _previewNodes.Count > 0;
        bool hasFilter = _filterType.HasValue || _filterHazard;
        for (int i = 0; i < _nodeWidgets.Count; i++)
        {
            StarChartNodeWidget w = _nodeWidgets[i];
            StarChartNodeView v = w.NodeView;
            bool matchFilter = (_filterType.HasValue && v.NodeType == _filterType.Value) || (_filterHazard && v.Modifier != SectorModifier.None);
            bool dimmed = (hasHover && !_previewNodes.Contains(v.Id)) || (!hasHover && hasFilter && !matchFilter);
            w.SetVisualFocus(dimmed, spotlighted: hasFilter && matchFilter);
        }
    }

    private (HashSet<MapNodeId> Nodes, HashSet<(MapNodeId, MapNodeId)> Edges) BuildHoverTrajectory(StarChartNodeView hovered)
    {
        var pNodes = new HashSet<MapNodeId> { hovered.Id };
        var pEdges = new HashSet<(MapNodeId, MapNodeId)>();
        var queue = new Queue<MapNodeId>();
        queue.Enqueue(hovered.Id);

        if (_snapshot?.Map.Route.CurrentNodeId is { } curId && hovered.IsReachable)
        {
            pEdges.Add((curId, hovered.Id));
        }

        while (queue.Count > 0 && _snapshot is not null)
        {
            MapNodeSnapshot? cur = _snapshot.Map.TryGetNode(queue.Dequeue());
            if (cur is null)
            {
                continue;
            }

            foreach (MapNodeId next in cur.NextNodeIds)
            {
                pEdges.Add((cur.Id, next));
                if (pNodes.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return (pNodes, pEdges);
    }

    private void PopulateRelicStrip(RunSnapshot snapshot)
    {
        if (_relicStrip is null)
        {
            return;
        }

        NodeChildren.Clear(_relicStrip);

        foreach (RelicDefinition relic in snapshot.Inventory.Relics)
        {
            Color rarityColor = relic.Rarity switch
            {
                RelicRarity.Boss => AstralPalette.EnemyAccent,
                RelicRarity.Rare => AstralPalette.AccentBrass,
                RelicRarity.Common => AstralPalette.PlayerAccent,
                _ => AstralPalette.HairlineStrong
            };

            var chip = new PanelContainer
            {
                MouseFilter = MouseFilterEnum.Stop,
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                TooltipText = $"{relic.Name} [{relic.Rarity}]\n{relic.Description}"
            };
            chip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

            var chipRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            chipRow.AddThemeConstantOverride("separation", 0);
            chip.AddChild(chipRow);

            chipRow.AddChild(AstralUiKit.CreateAccentStrip(rarityColor, 2f, vertical: true));

            var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
            margin.AddThemeConstantOverride("margin_left", 7);
            margin.AddThemeConstantOverride("margin_right", 8);
            margin.AddThemeConstantOverride("margin_top", 3);
            margin.AddThemeConstantOverride("margin_bottom", 3);
            chipRow.AddChild(margin);

            var lbl = new Label { Text = relic.Name, MouseFilter = MouseFilterEnum.Ignore };
            AstralUiKit.StyleMonoLabel(lbl, 10, AstralPalette.TextSecondary, bold: true);
            margin.AddChild(lbl);

            _relicStrip.AddChild(chip);
        }
    }

    private void RefreshToast(string? summary)
    {
        if (_toastBanner is null || _toastLabel is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(summary) || string.Equals(summary, _dismissedSummary, StringComparison.Ordinal))
        {
            _toastBanner.Visible = false;
            return;
        }

        _toastLabel.Text = summary;
        _toastBanner.Visible = true;
    }

    private void OnDismissToast()
    {
        _dismissedSummary = _snapshot?.Progress.LastEventSummary;
        if (_toastBanner is not null)
        {
            _toastBanner.Visible = false;
        }
    }

    private static (string Headline, string Detail) ResolveNodePreview(MapNodeSnapshot node, IContentCatalog catalog, RunSnapshot run)
    {
        bool isCombatNode = node.NodeType is MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss;

        if (node.EncounterId.HasValue && catalog.Encounters.TryGetValue(node.EncounterId.Value, out EncounterDefinition? enc))
        {
            int waveCount = enc.Spawns.Count > 0 ? Math.Max(1, enc.Spawns.Max(static s => s.SpawnPulse)) : 0;
            string waveTag = waveCount > 0 ? $" • {waveCount} {(waveCount == 1 ? "Wave" : "Waves")}" : string.Empty;
            string hostileLabel = $"{enc.Spawns.Count} {(enc.Spawns.Count == 1 ? "Hostile" : "Hostiles")}";
            string threatSummary = BuildCombatThreatSummary(node);
            string modSuffix = BuildModifierDossierSuffix(node.Threat.Modifier);
            return ($"{enc.Name}{waveTag}", $"{hostileLabel} • {threatSummary}{modSuffix}");
        }

        if (node.EventId.HasValue && catalog.AnomalyEvents.TryGetValue(node.EventId.Value, out AnomalyEventDefinition? evt))
        {
            string detail = string.IsNullOrWhiteSpace(evt.Description) ? "Unresolved Astral Anomaly signal." : evt.Description;
            return (evt.Title, detail);
        }

        if (isCombatNode)
        {
            string fallbackHeadline = node.NodeType switch
            {
                MapNodeType.Boss => "Sanctum Breach Boss",
                MapNodeType.Elite => "Elite Sector Engagement",
                _ => "Hostile Skirmish Sector"
            };
            return (fallbackHeadline, $"{BuildCombatThreatSummary(node)}{BuildModifierDossierSuffix(node.Threat.Modifier)}");
        }

        return DescribeNonCombatNode(node.NodeType, run);
    }

    private static (string Headline, string Detail) DescribeNonCombatNode(MapNodeType nodeType, RunSnapshot run) => nodeType switch
    {
        MapNodeType.ForgeCamp => ("Astral Forge Camp", ForgeCampText.MapPreview(run.Commander.ForgeRest, run.Inventory.Deck)),
        MapNodeType.VoidMarket => ("Void Market Outpost", "Spend Salvage on Cards, Relics, or Card Purging."),
        MapNodeType.AnomalyShrine => ("Astral Anomaly Shrine", "Uncover a random Astral Anomaly with high-risk rewards."),
        MapNodeType.TreasureVault => ("Reliquary Vault", $"Guaranteed Mid-Act Spoils — Choose 1: Cybernetic Gear, an Ancient Relic, or a {SalvageCacheText.MapPreviewName(run.Inventory.Deck)}."),
        MapNodeType.ArmoryRelay => ("Armory Relay Outpost", "Tactical Logistics — Draft 1 of 2 Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card from your Deck."),
        _ => ("Unknown Sector Signal", "Uncharted astral signature.")
    };

    private static string BuildCombatThreatSummary(MapNodeSnapshot node)
    {
        int hpPct = (int)Math.Round((node.Threat.EnemyHpMultiplier - 1.0) * 100.0);
        int atkPct = (int)Math.Round((node.Threat.EnemyDamageMultiplier - 1.0) * 100.0);
        return $"Threat {(hpPct >= 0 ? "+" : string.Empty)}{hpPct}% HP / {(atkPct >= 0 ? "+" : string.Empty)}{atkPct}% ATK";
    }

    private static string BuildModifierDossierSuffix(SectorModifier modifier)
    {
        if (modifier == SectorModifier.None)
        {
            return ".";
        }

        SectorModifierInfo modInfo = SectorModifierInfo.For(modifier);
        return $" — {modInfo.Title}: {modInfo.CombatRule} Reward: {modInfo.RewardBonus}";
    }

    private static StyleBoxFlat CreateCommandBarStyle() => new()
    {
        BgColor = AstralPalette.SurfaceBase, BorderColor = AstralPalette.Hairline, BorderWidthBottom = 1,
        ShadowColor = new Color(0f, 0f, 0f, 0.50f), ShadowSize = 8, ShadowOffset = new Vector2(0f, 2f),
        AntiAliasing = true, AntiAliasingSize = 1.0f
    };

    private void ApplyHeaderAccent(Color accent)
    {
        if (_hudAccentStrip is null || _currentHeaderAccent == accent) { return; }
        _currentHeaderAccent = accent;
        _hudAccentStrip.Color = accent;
    }

    // Smoke-test seams (Diagnostics/SmokeTestDriver): keep working when refactoring.
    internal void SmokeSelectNode(MapNodeId nodeId) => OnNodeWidgetClicked(nodeId);
    internal void SmokeToggleMode() => ToggleModeRequested?.Invoke();
    internal void SmokeOpenDeck() => ViewDeckRequested?.Invoke();
    internal void SmokeSaveAndReturnToTitle() => SaveAndReturnToTitleRequested?.Invoke();
}
