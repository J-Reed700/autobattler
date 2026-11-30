using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Act Star-Chart navigation screen with matte obsidian Top Run HUD, Relic Strip,
/// dismissible tactical event toast, orbital Star-Chart DAG canvas, and hover dossier.
/// </summary>
public sealed partial class ActMapScreen : Control
{
    internal readonly record struct ActThemeInfo(
        string Title,
        string Subtitle,
        string BackdropKey,
        Color Accent);

    private IContentCatalog? _catalog;
    private RunSnapshot? _snapshot;
    private string? _dismissedSummary;
    private string? _currentBackdropKey;
    private Color _currentHeaderAccent = Colors.Transparent;
    private bool _uiBuilt;

    private Control? _backdropHost;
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

    private PanelContainer? _toastBanner;
    private Label? _toastLabel;

    private StarChartCanvas? _chartCanvas;

    private PanelContainer? _tooltipPanel;
    private ColorRect? _tooltipAccentStrip;
    private HBoxContainer? _tooltipBadgeSlot;
    private Label? _tooltipTitleLabel;
    private GlossaryRichText? _tooltipDetailText;
    private Label? _tooltipStatusLabel;

    public event Action<MapNodeId>? NodeSelected;
    public event Action? ViewDeckRequested;
    public event Action? ToggleModeRequested;
    public event Action? SaveAndReturnToTitleRequested;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        if (_snapshot is not null && _catalog is not null)
        {
            ApplySnapshot(_snapshot);
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        _catalog = catalog;

        BuildUiIfNeeded();
        ApplySnapshot(snapshot);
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

        _backdropHost = new Control
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        _backdropHost.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_backdropHost);
        UpdateBackdrop("bg_act_map");

        var rootCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        rootCol.SetAnchorsPreset(LayoutPreset.FullRect);
        rootCol.AddThemeConstantOverride("separation", 0);
        AddChild(rootCol);

        BuildTopHudBar(rootCol);

        var mapArea = new Control
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        rootCol.AddChild(mapArea);

        _chartCanvas = new StarChartCanvas
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        _chartCanvas.SetAnchorsPreset(LayoutPreset.FullRect);
        _chartCanvas.NodeClicked += OnCanvasNodeClicked;
        _chartCanvas.NodeHovered += OnCanvasNodeHovered;
        mapArea.AddChild(_chartCanvas);

        BuildMapLegend(mapArea);
        BuildToastBanner(mapArea);
        BuildFloatingTooltip(mapArea);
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

        // Act Title / Subtitle
        var actHeaderCol = new VBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        actHeaderCol.AddThemeConstantOverride("separation", 1);
        row.AddChild(actHeaderCol);

        _actEyebrowLabel = new Label
        {
            Text = "OUTER CITADEL BREACH",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleEyebrowLabel(_actEyebrowLabel, AstralPalette.TextSecondary, 9);
        actHeaderCol.AddChild(_actEyebrowLabel);

        _actTitleLabel = new Label
        {
            Text = "ACT 1 / 3 — THE ASTRAL PERIMETER",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_actTitleLabel, 14, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        actHeaderCol.AddChild(_actTitleLabel);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // Commander Portrait (34x34 crisp square) + Name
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

        // HP Telemetry
        VBoxContainer hpCell = AstralUiKit.CreateTelemetryCell(
            "HULL HP",
            "75/75",
            out _hpLabel,
            AstralPalette.HpGreen,
            valueFontSize: 14);
        hpCell.MouseFilter = MouseFilterEnum.Stop;
        hpCell.TooltipText = "Commander Hull Integrity (HP)";
        row.AddChild(hpCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // Salvage Telemetry
        VBoxContainer salvageCell = AstralUiKit.CreateTelemetryCell(
            "SALVAGE",
            "80 ◈",
            out _salvageLabel,
            AstralPalette.AccentBrass,
            valueFontSize: 14);
        salvageCell.MouseFilter = MouseFilterEnum.Stop;
        salvageCell.TooltipText = "Salvage Currency";
        row.AddChild(salvageCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // Floor Progress Telemetry
        VBoxContainer floorCell = AstralUiKit.CreateTelemetryCell(
            "SECTOR",
            "FLOOR 0 / 12",
            out _floorLabel,
            AstralPalette.TextPrimary,
            valueFontSize: 14);
        floorCell.MouseFilter = MouseFilterEnum.Stop;
        floorCell.TooltipText = "Current Act & Sector Floor Progress";
        row.AddChild(floorCell);

        // Breach Depth Telemetry (visible when > 0)
        _depthDivider = AstralUiKit.CreateVerticalRule(26f);
        _depthDivider.Visible = false;
        row.AddChild(_depthDivider);

        VBoxContainer depthCell = AstralUiKit.CreateTelemetryCell(
            "BREACH",
            "DEPTH 0",
            out _depthLabel,
            AstralPalette.AccentBrass,
            valueFontSize: 14);
        depthCell.MouseFilter = MouseFilterEnum.Stop;
        depthCell.TooltipText = "Breach Depth Modifiers";
        depthCell.Visible = false;
        _depthCell = depthCell;
        row.AddChild(depthCell);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // Relic Icons Strip (scrollable horizontally)
        var relicScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = MouseFilterEnum.Pass
        };
        row.AddChild(relicScroll);

        _relicStrip = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Pass
        };
        _relicStrip.AddThemeConstantOverride("separation", 6);
        relicScroll.AddChild(_relicStrip);

        row.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // Right-aligned Utility Buttons
        var utilityGroup = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Pass
        };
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

    private static void BuildMapLegend(Control mapArea)
    {
        var bottomLeft = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        bottomLeft.SetAnchorsPreset(LayoutPreset.BottomLeft);
        bottomLeft.AddThemeConstantOverride("margin_left", 16);
        bottomLeft.AddThemeConstantOverride("margin_bottom", 14);
        mapArea.AddChild(bottomLeft);

        var legendPanel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        legendPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 10));
        bottomLeft.AddChild(legendPanel);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 7);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        legendPanel.AddChild(margin);

        var legendStack = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        legendStack.AddThemeConstantOverride("separation", 5);
        margin.AddChild(legendStack);

        var grid = new GridContainer
        {
            Columns = 4,
            MouseFilter = MouseFilterEnum.Ignore
        };
        grid.AddThemeConstantOverride("h_separation", 14);
        grid.AddThemeConstantOverride("v_separation", 4);
        legendStack.AddChild(grid);

        AddLegendItem(grid, "◆", "SKIRMISH", GetNodeColor(MapNodeType.Skirmish));
        AddLegendItem(grid, "★", "ELITE", GetNodeColor(MapNodeType.Elite));
        AddLegendItem(grid, "▲", "FORGE", GetNodeColor(MapNodeType.ForgeCamp));
        AddLegendItem(grid, "◈", "MARKET", GetNodeColor(MapNodeType.VoidMarket));
        AddLegendItem(grid, "?", "SHRINE", GetNodeColor(MapNodeType.AnomalyShrine));
        AddLegendItem(grid, "⬡", "VAULT", GetNodeColor(MapNodeType.TreasureVault));
        AddLegendItem(grid, "⟪", "ARMORY", GetNodeColor(MapNodeType.ArmoryRelay));
        AddLegendItem(grid, "♛", "BOSS", GetNodeColor(MapNodeType.Boss));

        var footnote = new Label
        {
            Text = "◇ APEX / HAZARD SECTORS YIELD BONUS SPOILS",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(footnote, 9, AstralPalette.TextDim, bold: false, letterSpacing: 1);
        legendStack.AddChild(footnote);
    }

    private static void AddLegendItem(GridContainer grid, string glyph, string label, Color color)
    {
        var itemRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        itemRow.AddThemeConstantOverride("separation", 5);

        var dotLabel = new Label
        {
            Text = glyph,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(dotLabel, 10, color.Lerp(AstralPalette.TextSecondary, 0.25f), bold: true);
        itemRow.AddChild(dotLabel);

        var textLabel = new Label
        {
            Text = label,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(textLabel, 10, AstralPalette.TextMuted, bold: false, letterSpacing: 1);
        itemRow.AddChild(textLabel);

        grid.AddChild(itemRow);
    }

    private void BuildToastBanner(Control mapArea)
    {
        var topCenter = new MarginContainer
        {
            Visible = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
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
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 12));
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

        var starIcon = new Label
        {
            Text = "◈",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(starIcon, 12, AstralPalette.AccentBrass, bold: true);
        row.AddChild(starIcon);

        _toastLabel = new Label
        {
            Text = "",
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

    private void BuildFloatingTooltip(Control mapArea)
    {
        var bottomMargin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        bottomMargin.SetAnchorsPreset(LayoutPreset.BottomWide);
        bottomMargin.AddThemeConstantOverride("margin_left", 356);
        bottomMargin.AddThemeConstantOverride("margin_right", 36);
        bottomMargin.AddThemeConstantOverride("margin_bottom", 14);
        mapArea.AddChild(bottomMargin);

        _tooltipPanel = new PanelContainer
        {
            Visible = false,
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
            CustomMinimumSize = new Vector2(460f, 0f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        _tooltipPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 14));
        bottomMargin.AddChild(_tooltipPanel);

        var stack = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        stack.AddThemeConstantOverride("separation", 0);
        _tooltipPanel.AddChild(stack);

        _tooltipAccentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f);
        stack.AddChild(_tooltipAccentStrip);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        stack.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 16);
        margin.AddChild(row);

        var textCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        textCol.AddThemeConstantOverride("separation", 4);
        row.AddChild(textCol);

        var headerRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        headerRow.AddThemeConstantOverride("separation", 10);
        textCol.AddChild(headerRow);

        _tooltipBadgeSlot = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        _tooltipBadgeSlot.AddThemeConstantOverride("separation", 6);
        headerRow.AddChild(_tooltipBadgeSlot);

        _tooltipTitleLabel = new Label
        {
            Text = "",
            VerticalAlignment = VerticalAlignment.Center,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_tooltipTitleLabel, 14, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        headerRow.AddChild(_tooltipTitleLabel);

        _tooltipDetailText = new GlossaryRichText
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        textCol.AddChild(_tooltipDetailText);

        _tooltipStatusLabel = new Label
        {
            Text = "",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_tooltipStatusLabel, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        row.AddChild(_tooltipStatusLabel);
    }

    private void ApplySnapshot(RunSnapshot snapshot)
    {
        ActThemeInfo theme = GetActTheme(snapshot.Progress.ActNumber);
        UpdateBackdrop(theme.BackdropKey);
        ApplyHeaderAccent(theme.Accent);

        if (_actEyebrowLabel is not null)
        {
            _actEyebrowLabel.Text = theme.Subtitle.ToUpperInvariant();
            _actEyebrowLabel.AddThemeColorOverride("font_color", theme.Accent.Lerp(AstralPalette.TextSecondary, 0.35f));
        }

        if (_actTitleLabel is not null)
        {
            _actTitleLabel.Text = $"ACT {snapshot.Progress.ActNumber} / {snapshot.Progress.TotalActs} — {theme.Title}";
        }

        if (_commanderPortrait is not null && _commanderInitialLabel is not null)
        {
            Texture2D? portrait = ArtRegistry.GetUnitPortrait(snapshot.Commander.Definition.UnitDefId);

            _commanderPortrait.Texture = portrait;
            _commanderPortrait.Visible = portrait is not null;
            _commanderInitialLabel.Visible = portrait is null;
            _commanderInitialLabel.Text = snapshot.Commander.Definition.Name.Length > 0
                ? snapshot.Commander.Definition.Name[0].ToString()
                : "?";
        }

        if (_commanderNameLabel is not null)
        {
            _commanderNameLabel.Text = snapshot.Commander.Definition.Name;
            _commanderNameLabel.TooltipText = string.IsNullOrWhiteSpace(snapshot.Commander.Definition.Title)
                ? snapshot.Commander.Definition.Name
                : $"{snapshot.Commander.Definition.Name} — {snapshot.Commander.Definition.Title}";
        }

        if (_hpLabel is not null)
        {
            _hpLabel.Text = $"{snapshot.Commander.CurrentHp}/{snapshot.Commander.MaxHp}";
            Color hpColor = snapshot.Commander.CurrentHp <= snapshot.Commander.MaxHp * 0.35f ? AstralPalette.HpRed : AstralPalette.HpGreen;
            _hpLabel.AddThemeColorOverride("font_color", hpColor);
        }

        if (_salvageLabel is not null)
        {
            _salvageLabel.Text = $"{snapshot.Inventory.Salvage} ◈";
        }

        if (_floorLabel is not null)
        {
            int currentFloor = 0;
            if (snapshot.Map.Route.CurrentNodeId.HasValue)
            {
                MapNodeSnapshot? curNode = snapshot.Map.TryGetNode(snapshot.Map.Route.CurrentNodeId.Value);
                if (curNode is not null)
                {
                    currentFloor = curNode.Placement.Floor + 1;
                }
            }

            _floorLabel.Text = $"FLOOR {currentFloor} / {snapshot.Map.TotalFloors}";
        }

        if (_depthCell is not null && _depthDivider is not null && _depthLabel is not null)
        {
            bool showDepth = snapshot.Settings.BreachDepth > 0;
            _depthCell.Visible = showDepth;
            _depthDivider.Visible = showDepth;
            if (showDepth)
            {
                BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(snapshot.Settings.BreachDepth);
                Color depthColor = snapshot.Settings.BreachDepth >= 3 ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass;
                _depthLabel.Text = $"DEPTH {snapshot.Settings.BreachDepth}";
                _depthLabel.AddThemeColorOverride("font_color", depthColor);
                _depthCell.TooltipText = $"{mods.Title}: {string.Join(" ", mods.ActiveRuleSummaries)}";
            }
        }

        if (_modePillButton is not null)
        {
            bool tactical = snapshot.Settings.Mode == BattleModeKind.TacticalClash;
            _modePillButton.Text = tactical ? "MODE: CLASH" : "MODE: BLITZ";
        }

        if (_deckButton is not null)
        {
            int stashCount = snapshot.Inventory.ItemStash.Count;
            _deckButton.Text = stashCount > 0
                ? $"DECK ({snapshot.Inventory.Deck.Count} · {stashCount} GEAR)"
                : $"DECK ({snapshot.Inventory.Deck.Count})";

            if (stashCount > 0)
            {
                _deckButton.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
                _deckButton.TooltipText = $"Open Command Deck & Cybernetic Armory ({stashCount} unequipped gear item(s) in stash!)";
            }
            else
            {
                _deckButton.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
                _deckButton.TooltipText = "Open Command Deck & Cybernetic Armory";
            }
        }

        PopulateRelicStrip(snapshot);
        RefreshToast(snapshot.Progress.LastEventSummary);

        _chartCanvas?.SetData(snapshot);
        if (_tooltipPanel is not null)
        {
            _tooltipPanel.Visible = false;
        }
    }

    private void PopulateRelicStrip(RunSnapshot snapshot)
    {
        if (_relicStrip is null)
        {
            return;
        }

        ClearChildren(_relicStrip);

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

            var lbl = new Label
            {
                Text = relic.Name,
                MouseFilter = MouseFilterEnum.Ignore
            };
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

    private void OnCanvasNodeClicked(MapNodeId nodeId)
    {
        NodeSelected?.Invoke(nodeId);
    }

    private void OnCanvasNodeHovered(MapNodeSnapshot? node)
    {
        if (_tooltipPanel is null
            || _tooltipAccentStrip is null
            || _tooltipBadgeSlot is null
            || _tooltipTitleLabel is null
            || _tooltipDetailText is null
            || _tooltipStatusLabel is null)
        {
            return;
        }

        if (node is null || _snapshot is null || _catalog is null)
        {
            _tooltipPanel.Visible = false;
            return;
        }

        bool isCurrent = _snapshot.Map.Route.CurrentNodeId == node.Id;
        bool isReachable = _snapshot.Map.Route.ReachableNodeIds.Contains(node.Id);
        bool isVisited = _snapshot.Map.Route.VisitedNodeIds.Contains(node.Id);

        Color typeColor = GetNodeColor(node.NodeType);
        _tooltipAccentStrip.Color = isReachable ? AstralPalette.AccentBrass : typeColor;

        string typeName = FormatNodeType(node.NodeType);
        ClearChildren(_tooltipBadgeSlot);
        PanelContainer badge = AstralUiKit.CreateBadge($"FLOOR {node.Placement.Floor + 1:00} • {typeName}", typeColor, 10);
        badge.MouseFilter = MouseFilterEnum.Ignore;
        _tooltipBadgeSlot.AddChild(badge);

        if (node.Threat.Modifier != SectorModifier.None)
        {
            SectorModifierInfo modInfo = SectorModifierInfo.For(node.Threat.Modifier);
            Color modColor = GetModifierAccentColor(node.Threat.Modifier);
            PanelContainer modBadge = AstralUiKit.CreateBadge(modInfo.Title, modColor, 10);
            modBadge.MouseFilter = MouseFilterEnum.Ignore;
            _tooltipBadgeSlot.AddChild(modBadge);
        }

        (string headline, string detail) = ResolveNodePreview(node, _catalog, _snapshot);
        _tooltipTitleLabel.Text = headline;

        _tooltipDetailText.SetGlossaryText(detail, fontSize: 13, baseColor: AstralPalette.TextSecondary);

        if (isReachable)
        {
            _tooltipStatusLabel.Text = "ENTER SECTOR →";
            _tooltipStatusLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
        }
        else if (isCurrent)
        {
            _tooltipStatusLabel.Text = "CURRENT POSITION";
            _tooltipStatusLabel.AddThemeColorOverride("font_color", AstralPalette.TextPrimary);
        }
        else if (isVisited)
        {
            _tooltipStatusLabel.Text = "CLEARED ✓";
            _tooltipStatusLabel.AddThemeColorOverride("font_color", AstralPalette.HpGreen);
        }
        else
        {
            _tooltipStatusLabel.Text = "LOCKED";
            _tooltipStatusLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
        }

        _tooltipPanel.Visible = true;
    }

    private static (string Headline, string Detail) ResolveNodePreview(
        MapNodeSnapshot node, IContentCatalog catalog, RunSnapshot run)
    {
        bool isCombatNode = node.NodeType is MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss;

        if (node.EncounterId.HasValue && catalog.Encounters.TryGetValue(node.EncounterId.Value, out EncounterDefinition? enc))
        {
            int waveCount = enc.Spawns.Count > 0
                ? Math.Max(1, enc.Spawns.Max(static s => s.SpawnPulse))
                : 0;
            string waveTag = waveCount > 0
                ? $" • {waveCount} {(waveCount == 1 ? "Wave" : "Waves")}"
                : string.Empty;
            string headline = $"{enc.Name}{waveTag}";
            string hostileLabel = $"{enc.Spawns.Count} {(enc.Spawns.Count == 1 ? "Hostile" : "Hostiles")}";
            string threatSummary = BuildCombatThreatSummary(node);
            string modSuffix = BuildModifierDossierSuffix(node.Threat.Modifier);
            return (headline, $"{hostileLabel} • {threatSummary}{modSuffix}");
        }

        if (node.EventId.HasValue && catalog.AnomalyEvents.TryGetValue(node.EventId.Value, out AnomalyEventDefinition? evt))
        {
            string detail = string.IsNullOrWhiteSpace(evt.Description)
                ? "Unresolved Astral Anomaly signal."
                : evt.Description;
            return (evt.Title, detail);
        }

        if (isCombatNode)
        {
            string threatSummary = BuildCombatThreatSummary(node);
            string modSuffix = BuildModifierDossierSuffix(node.Threat.Modifier);
            string fallbackHeadline = node.NodeType switch
            {
                MapNodeType.Boss => "Sanctum Breach Boss",
                MapNodeType.Elite => "Elite Sector Engagement",
                _ => "Hostile Skirmish Sector"
            };
            return (fallbackHeadline, $"{threatSummary}{modSuffix}");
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
        string hpSign = hpPct >= 0 ? "+" : string.Empty;
        string atkSign = atkPct >= 0 ? "+" : string.Empty;
        return $"Threat {hpSign}{hpPct}% HP / {atkSign}{atkPct}% ATK";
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

    private static string FormatNodeType(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => "SKIRMISH",
        MapNodeType.Elite => "ELITE",
        MapNodeType.ForgeCamp => "FORGE",
        MapNodeType.VoidMarket => "MARKET",
        MapNodeType.AnomalyShrine => "SHRINE",
        MapNodeType.TreasureVault => "VAULT",
        MapNodeType.ArmoryRelay => "ARMORY",
        MapNodeType.Boss => "BOSS",
        _ => type.ToString().ToUpperInvariant()
    };

    private static Color GetNodeColor(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => AstralPalette.PlayerAccent,
        MapNodeType.Elite => AstralPalette.FluxViolet,
        MapNodeType.ForgeCamp => AstralPalette.AccentBrass,
        MapNodeType.VoidMarket => AstralPalette.ChronoEmerald,
        MapNodeType.AnomalyShrine => AstralPalette.ReefOrchid,
        MapNodeType.TreasureVault => AstralPalette.AccentBrassBright,
        MapNodeType.ArmoryRelay => AstralPalette.ShieldCyan,
        MapNodeType.Boss => AstralPalette.EnemyAccent,
        _ => AstralPalette.TextSecondary
    };

    private static Color GetModifierAccentColor(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => AstralPalette.EnemyAccent,
        SectorModifier.BountySignal or SectorModifier.FluxSurge => AstralPalette.AccentBrass,
        _ => AstralPalette.PlayerAccent
    };

    private static StyleBoxFlat CreateCommandBarStyle()
    {
        return new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceBase,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ShadowColor = new Color(0.0f, 0.0f, 0.0f, 0.50f),
            ShadowSize = 8,
            ShadowOffset = new Vector2(0.0f, 2.0f),
            AntiAliasing = true,
            AntiAliasingSize = 1.0f
        };
    }

    internal static ActThemeInfo GetActTheme(int actNumber) => actNumber switch
    {
        2 => new ActThemeInfo("THE SUNKEN FORGE-SPIRE", "Molten Obsidian Reactor", "bg_act2_forge_spire", AstralPalette.AccentBrass),
        3 => new ActThemeInfo("THE SINGULARITY SANCTUM", "Event Horizon Throne", "bg_act3_singularity", AstralPalette.FluxViolet),
        _ => new ActThemeInfo("THE ASTRAL PERIMETER", "Outer Citadel Breach", "bg_act_map", AstralPalette.PlayerAccent)
    };

    private void UpdateBackdrop(string requestedKey)
    {
        if (_backdropHost is null)
        {
            return;
        }

        string resolvedKey = ArtRegistry.GetBackdrop(requestedKey) is not null
            ? requestedKey
            : "bg_act_map";

        if (string.Equals(_currentBackdropKey, resolvedKey, StringComparison.Ordinal))
        {
            return;
        }

        _currentBackdropKey = resolvedKey;
        ClearChildren(_backdropHost);
        _backdropHost.AddChild(AstralUiKit.CreateBackdropLayer(resolvedKey, AstralPalette.VoidBg, scrimAlpha: 0.78f));
    }

    private void ApplyHeaderAccent(Color accent)
    {
        if (_hudAccentStrip is null || _currentHeaderAccent == accent)
        {
            return;
        }

        _currentHeaderAccent = accent;
        _hudAccentStrip.Color = accent;
    }

    private static void ClearChildren(Node container)
    {
        foreach (Node child in container.GetChildren())
        {
            container.RemoveChild(child);
            child.QueueFree();
        }
    }

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Clicks the star-chart node <paramref name="nodeId"/>.</summary>
    internal void SmokeSelectNode(MapNodeId nodeId) => OnCanvasNodeClicked(nodeId);

    /// <summary>Presses the MODE pill.</summary>
    internal void SmokeToggleMode() => ToggleModeRequested?.Invoke();

    /// <summary>Presses DECK.</summary>
    internal void SmokeOpenDeck() => ViewDeckRequested?.Invoke();

    /// <summary>Presses MENU (save and return to title).</summary>
    internal void SmokeSaveAndReturnToTitle() => SaveAndReturnToTitleRequested?.Invoke();

    /// <summary>
    /// Custom-drawn interactive 12-floor left-to-right tactical orbital navigation table.
    /// </summary>
    private sealed partial class StarChartCanvas : Control
    {
        private readonly record struct StarSpec(
            float Nx,
            float Ny,
            float Radius,
            float BaseAlpha);

        private readonly record struct SectorSpan(
            string Title,
            int StartFloor,
            int EndFloor);

        private static readonly SectorSpan[] Act1Sectors =
        [
            new("PERIMETER", 0, 2),
            new("OUTER BREACH", 3, 5),
            new("VAULT", 6, 6),
            new("CITADEL APPROACH", 7, 9),
            new("FORGE", 10, 10),
            new("SANCTUM", 11, 11)
        ];

        private static readonly SectorSpan[] Act2Sectors =
        [
            new("SLAG INTAKE", 0, 2),
            new("CONDUIT RING", 3, 5),
            new("VAULT", 6, 6),
            new("REACTOR CORE", 7, 9),
            new("FORGE", 10, 10),
            new("CRUCIBLE", 11, 11)
        ];

        private static readonly SectorSpan[] Act3Sectors =
        [
            new("HORIZON EDGE", 0, 2),
            new("RIFT DRIFT", 3, 5),
            new("VAULT", 6, 6),
            new("COLLAPSE FRONT", 7, 9),
            new("FORGE", 10, 10),
            new("SINGULARITY", 11, 11)
        ];

        private static readonly Color InactiveEdgeColor = new(0.22f, 0.26f, 0.34f, 0.45f);
        private static readonly Color DimmedInactiveEdgeColor = new(0.22f, 0.26f, 0.34f, 0.20f);
        private static readonly Color TraversedEdgeColor = new(0.55f, 0.62f, 0.74f, 0.65f);
        private static readonly Color PreviewEdgeColor = new(0.94f, 0.82f, 0.56f, 0.94f);

        private readonly StarSpec[] _stars = BuildDeterministicStars(72);
        private readonly Dictionary<MapNodeId, Vector2> _nodePositions = [];
        private readonly HashSet<MapNodeId> _visited = [];
        private readonly HashSet<MapNodeId> _reachable = [];
        private readonly HashSet<MapNodeId> _previewNodes = [];
        private readonly HashSet<(MapNodeId From, MapNodeId To)> _previewEdges = [];

        private RunSnapshot? _snapshot;
        private MapNodeSnapshot? _hoveredNode;
        private float _pulseTime;

        public event Action<MapNodeId>? NodeClicked;
        public event Action<MapNodeSnapshot?>? NodeHovered;

        public void SetData(RunSnapshot snapshot)
        {
            _snapshot = snapshot;
            _visited.Clear();
            foreach (MapNodeId id in snapshot.Map.Route.VisitedNodeIds)
            {
                _visited.Add(id);
            }

            _reachable.Clear();
            foreach (MapNodeId id in snapshot.Map.Route.ReachableNodeIds)
            {
                _reachable.Add(id);
            }

            _hoveredNode = null;
            RebuildHoverPreview();
            QueueRedraw();
        }

        public override void _Process(double delta)
        {
            if (!IsVisibleInTree() || _snapshot is null)
            {
                return;
            }

            _pulseTime += (float)delta;
            QueueRedraw();
        }

        public override void _GuiInput(InputEvent @event)
        {
            if (_snapshot is null)
            {
                return;
            }

            if (@event is InputEventMouseMotion motion)
            {
                MapNodeSnapshot? hit = HitTestNode(motion.Position);
                if (hit?.Id != _hoveredNode?.Id)
                {
                    _hoveredNode = hit;
                    RebuildHoverPreview();
                    MouseDefaultCursorShape = hit is not null && _reachable.Contains(hit.Id)
                        ? CursorShape.PointingHand
                        : CursorShape.Arrow;
                    NodeHovered?.Invoke(hit);
                    QueueRedraw();
                }
            }
            else if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
            {
                MapNodeSnapshot? hit = HitTestNode(mb.Position);
                if (hit is not null && _reachable.Contains(hit.Id))
                {
                    NodeClicked?.Invoke(hit.Id);
                    AcceptEvent();
                }
            }
        }

        private void RebuildHoverPreview()
        {
            _previewNodes.Clear();
            _previewEdges.Clear();

            if (_hoveredNode is null || _snapshot is null)
            {
                return;
            }

            ActMapSnapshot map = _snapshot.Map;
            var queue = new Queue<MapNodeId>();

            _previewNodes.Add(_hoveredNode.Id);
            queue.Enqueue(_hoveredNode.Id);

            if (_snapshot.Map.Route.CurrentNodeId is { } currentId && _reachable.Contains(_hoveredNode.Id))
            {
                _previewEdges.Add((currentId, _hoveredNode.Id));
            }

            while (queue.Count > 0)
            {
                MapNodeId curId = queue.Dequeue();
                MapNodeSnapshot? curNode = map.TryGetNode(curId);
                if (curNode is null)
                {
                    continue;
                }

                foreach (MapNodeId nextId in curNode.NextNodeIds)
                {
                    _previewEdges.Add((curId, nextId));
                    if (_previewNodes.Add(nextId))
                    {
                        queue.Enqueue(nextId);
                    }
                }
            }
        }

        private static SectorSpan[] GetSectorsForAct(int actNumber) => actNumber switch
        {
            2 => Act2Sectors,
            3 => Act3Sectors,
            _ => Act1Sectors
        };

        public override void _Draw()
        {
            if (_snapshot is null || Size.X <= 10f || Size.Y <= 10f)
            {
                return;
            }

            ActMapSnapshot map = _snapshot.Map;
            ComputePositions(map);
            Font font = ArtRegistry.MonoBoldFont ?? GetThemeDefaultFont();
            Font labelFont = ArtRegistry.MonoFont ?? font;

            DrawNavigationGrid();
            DrawStarfield();
            DrawOrbitalReferenceArcs();
            DrawSectorRuler(map, font);
            DrawEdges(map);
            DrawNodes(map, labelFont);
        }

        private void DrawNavigationGrid()
        {
            Color gridColor = new(0.16f, 0.20f, 0.27f, 0.14f);
            const float step = 96f;

            for (float x = step; x < Size.X; x += step)
            {
                DrawLine(new Vector2(x, 0f), new Vector2(x, Size.Y), gridColor, 1.0f);
            }

            for (float y = step; y < Size.Y; y += step)
            {
                DrawLine(new Vector2(0f, y), new Vector2(Size.X, y), gridColor, 1.0f);
            }
        }

        private void DrawStarfield()
        {
            foreach (StarSpec star in _stars)
            {
                Vector2 p = new(star.Nx * Size.X, star.Ny * Size.Y);
                DrawCircle(
                    p,
                    star.Radius,
                    new Color(0.75f, 0.80f, 0.88f, star.BaseAlpha),
                    true,
                    -1f,
                    true);
            }
        }

        private void DrawOrbitalReferenceArcs()
        {
            Vector2 center = new(Size.X * 0.50f, Size.Y * 0.52f);
            float minDim = Mathf.Min(Size.X, Size.Y);
            float[] radii = [minDim * 0.28f, minDim * 0.46f, minDim * 0.66f];
            Color ringColor = new(0.24f, 0.28f, 0.36f, 0.13f);
            Color tickColor = new(0.32f, 0.37f, 0.46f, 0.18f);

            for (int i = 0; i < radii.Length; i++)
            {
                float r = radii[i];
                DrawArc(center, r, 0f, Mathf.Tau, 72, ringColor, 1.0f, true);

                int ticks = 12 + i * 4;
                for (int t = 0; t < ticks; t++)
                {
                    float angle = t * (Mathf.Tau / ticks);
                    Vector2 dir = new(Mathf.Cos(angle), Mathf.Sin(angle));
                    DrawLine(center + dir * (r - 3f), center + dir * (r + 3f), tickColor, 1.0f, true);
                }
            }
        }

        private void DrawSectorRuler(ActMapSnapshot map, Font font)
        {
            int totalFloors = Math.Max(1, map.TotalFloors);
            float padX = GetPadX();
            float usableW = Math.Max(1f, Size.X - padX * 2f);

            int currentFloor = -1;
            if (_snapshot?.Map.Route.CurrentNodeId is { } curId && map.TryGetNode(curId) is { } curNode)
            {
                currentFloor = curNode.Placement.Floor;
            }

            var reachableFloors = new HashSet<int>();
            foreach (MapNodeId rId in _reachable)
            {
                if (map.TryGetNode(rId) is { } rNode)
                {
                    reachableFloors.Add(rNode.Placement.Floor);
                }
            }

            // Sector brackets across floor spans
            Color bracketColor = new(0.24f, 0.28f, 0.36f, 0.42f);
            SectorSpan[] sectors = GetSectorsForAct(_snapshot?.Progress.ActNumber ?? 1);
            foreach (SectorSpan sector in sectors)
            {
                if (sector.StartFloor >= totalFloors)
                {
                    continue;
                }

                int endFloor = Math.Min(sector.EndFloor, totalFloors - 1);
                float x1 = GetFloorX(sector.StartFloor, totalFloors, padX, usableW) - 22f;
                float x2 = GetFloorX(endFloor, totalFloors, padX, usableW) + 22f;
                const float bracketY = 20f;

                DrawLine(new Vector2(x1, bracketY), new Vector2(x2, bracketY), bracketColor, 1.0f, true);
                DrawLine(new Vector2(x1, bracketY), new Vector2(x1, bracketY + 4f), bracketColor, 1.0f, true);
                DrawLine(new Vector2(x2, bracketY), new Vector2(x2, bracketY + 4f), bracketColor, 1.0f, true);

                float spanW = Math.Max(40f, x2 - x1);
                float textW = Math.Max(spanW, 76f);
                float textX = (x1 + x2) * 0.5f - textW * 0.5f;
                DrawString(
                    font,
                    new Vector2(textX, 14f),
                    sector.Title,
                    HorizontalAlignment.Center,
                    textW,
                    9,
                    AstralPalette.TextDim);
            }

            // Vertical floor guide rails + clean mono column markers (01..12)
            for (int f = 0; f < totalFloors; f++)
            {
                float x = GetFloorX(f, totalFloors, padX, usableW);
                bool isCurrentFloor = f == currentFloor;
                bool isReachableFloor = reachableFloors.Contains(f);
                bool isBossFloor = f == totalFloors - 1;

                Color railColor = isReachableFloor
                    ? new Color(AstralPalette.AccentBrass.R, AstralPalette.AccentBrass.G, AstralPalette.AccentBrass.B, 0.24f)
                    : isCurrentFloor
                        ? new Color(0.55f, 0.62f, 0.74f, 0.22f)
                        : new Color(0.20f, 0.24f, 0.31f, 0.16f);

                DrawLine(new Vector2(x, 46f), new Vector2(x, Size.Y - 78f), railColor, 1.0f, true);

                string markerText = isBossFloor ? $"{f + 1:00} BOSS" : $"{f + 1:00}";
                float markerW = isBossFloor ? 64f : 32f;

                Color markerColor = isReachableFloor
                    ? AstralPalette.AccentBrass
                    : isCurrentFloor
                        ? AstralPalette.TextSecondary
                        : isBossFloor
                            ? AstralPalette.EnemyAccent.Lerp(AstralPalette.TextDim, 0.45f)
                            : AstralPalette.TextDim;

                DrawString(
                    font,
                    new Vector2(x - markerW * 0.5f, 38f),
                    markerText,
                    HorizontalAlignment.Center,
                    markerW,
                    11,
                    markerColor);
            }
        }

        private void DrawEdges(ActMapSnapshot map)
        {
            bool hasHoverPreview = _hoveredNode is not null && _previewNodes.Count > 0;

            foreach (MapNodeSnapshot node in map.Nodes)
            {
                if (!_nodePositions.TryGetValue(node.Id, out Vector2 fromPos))
                {
                    continue;
                }

                foreach (MapNodeId nextId in node.NextNodeIds)
                {
                    if (!_nodePositions.TryGetValue(nextId, out Vector2 toPos))
                    {
                        continue;
                    }

                    bool bothVisited = _visited.Contains(node.Id) && _visited.Contains(nextId);
                    bool isReachableEdge = _snapshot?.Map.Route.CurrentNodeId == node.Id && _reachable.Contains(nextId);
                    bool isPreviewEdge = hasHoverPreview && _previewEdges.Contains((node.Id, nextId));

                    if (isPreviewEdge)
                    {
                        DrawCurvedEdge(fromPos, toPos, PreviewEdgeColor, 2.3f);
                        if (isReachableEdge)
                        {
                            DrawEdgePulses(fromPos, toPos);
                        }
                    }
                    else if (bothVisited)
                    {
                        Color traversedColor = hasHoverPreview
                            ? new Color(TraversedEdgeColor.R, TraversedEdgeColor.G, TraversedEdgeColor.B, 0.35f)
                            : TraversedEdgeColor;
                        DrawCurvedEdge(fromPos, toPos, traversedColor, 2.2f);
                    }
                    else if (isReachableEdge)
                    {
                        Color reachableColor = hasHoverPreview
                            ? new Color(AstralPalette.AccentBrass.R, AstralPalette.AccentBrass.G, AstralPalette.AccentBrass.B, 0.42f)
                            : AstralPalette.AccentBrass;
                        DrawCurvedEdge(fromPos, toPos, reachableColor, hasHoverPreview ? 1.8f : 2.4f);
                        if (!hasHoverPreview)
                        {
                            DrawEdgePulses(fromPos, toPos);
                        }
                    }
                    else
                    {
                        DrawCurvedEdge(fromPos, toPos, hasHoverPreview ? DimmedInactiveEdgeColor : InactiveEdgeColor, 1.4f);
                    }
                }
            }
        }

        private void DrawEdgePulses(Vector2 from, Vector2 to)
        {
            (Vector2 c1, Vector2 c2) = GetBezierControls(from, to);
            float t = (_pulseTime * 0.40f) % 1.0f;
            Vector2 pos = EvaluateCubicBezier(from, c1, c2, to, t);
            float envelope = Mathf.Sin(t * Mathf.Pi);

            Color pipColor = new(
                AstralPalette.AccentBrassBright.R,
                AstralPalette.AccentBrassBright.G,
                AstralPalette.AccentBrassBright.B,
                0.85f * envelope);

            DrawCircle(pos, 2.6f, pipColor, true, -1f, true);
        }

        private void DrawNodes(ActMapSnapshot map, Font font)
        {
            foreach (MapNodeSnapshot node in map.Nodes)
            {
                if (!_nodePositions.TryGetValue(node.Id, out Vector2 pos))
                {
                    continue;
                }

                DrawMapNode(node, pos, font);
            }
        }

        private void ComputePositions(ActMapSnapshot map)
        {
            _nodePositions.Clear();
            int totalFloors = Math.Max(1, map.TotalFloors);
            int maxLanes = Math.Max(2, map.LanesPerFloor);

            float padX = GetPadX();
            const float topPad = 86f;
            const float bottomPad = 104f;
            float usableW = Math.Max(1f, Size.X - padX * 2f);
            float usableH = Math.Max(1f, Size.Y - topPad - bottomPad);
            float floorStep = usableW / Math.Max(1, totalFloors - 1);
            float laneStep = usableH / Math.Max(1, maxLanes - 1);

            float minX = padX - 10f;
            float maxX = Math.Max(minX, Size.X - padX + 10f);
            float minY = topPad - 10f;
            float maxY = Math.Max(minY, Size.Y - bottomPad + 10f);

            foreach (MapNodeSnapshot node in map.Nodes)
            {
                float x = GetFloorX(node.Placement.Floor, totalFloors, padX, usableW);

                float y;
                if (node.NodeType == MapNodeType.Boss || node.Placement.Floor == totalFloors - 1)
                {
                    y = topPad + usableH * 0.5f;
                }
                else
                {
                    float laneT = node.Placement.Lane / (float)(maxLanes - 1);
                    y = topPad + laneT * usableH;

                    x = Math.Clamp(x + node.Placement.JitterX * floorStep * 0.42f, minX, maxX);
                    y = Math.Clamp(y + node.Placement.JitterY * laneStep * 0.45f, minY, maxY);
                }

                _nodePositions[node.Id] = new Vector2(x, y);
            }
        }

        private float GetPadX() => Math.Clamp(Size.X * 0.08f, 68f, 120f);

        private float GetFloorX(int floor, int totalFloors, float padX, float usableW)
        {
            return totalFloors == 1
                ? Size.X * 0.5f
                : padX + (floor / (float)(totalFloors - 1)) * usableW;
        }

        private MapNodeSnapshot? HitTestNode(Vector2 mousePos)
        {
            if (_snapshot is null)
            {
                return null;
            }

            MapNodeSnapshot? best = null;
            float bestDistSq = float.MaxValue;

            foreach (MapNodeSnapshot node in _snapshot.Map.Nodes)
            {
                if (!_nodePositions.TryGetValue(node.Id, out Vector2 pos))
                {
                    continue;
                }

                float radius = node.NodeType == MapNodeType.Boss ? 36f : 24f;
                float distSq = pos.DistanceSquaredTo(mousePos);
                if (distSq <= radius * radius && distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = node;
                }
            }

            return best;
        }

        private void DrawCurvedEdge(Vector2 from, Vector2 to, Color color, float width)
        {
            const int segments = 20;
            (Vector2 c1, Vector2 c2) = GetBezierControls(from, to);

            var points = new Vector2[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                points[i] = EvaluateCubicBezier(from, c1, c2, to, i / (float)segments);
            }

            DrawPolyline(points, color, width, true);
        }

        private static (Vector2 C1, Vector2 C2) GetBezierControls(Vector2 from, Vector2 to)
        {
            float dx = (to.X - from.X) * 0.45f;
            return (new Vector2(from.X + dx, from.Y), new Vector2(to.X - dx, to.Y));
        }

        private static Vector2 EvaluateCubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float u = 1.0f - t;
            return
                (u * u * u) * p0 +
                (3f * u * u * t) * p1 +
                (3f * u * t * t) * p2 +
                (t * t * t) * p3;
        }

        private void DrawMapNode(MapNodeSnapshot node, Vector2 pos, Font font)
        {
            bool isBoss = node.NodeType == MapNodeType.Boss;
            bool isReachable = _reachable.Contains(node.Id);
            bool isVisited = _visited.Contains(node.Id);
            bool isCurrent = _snapshot?.Map.Route.CurrentNodeId == node.Id;
            bool isHovered = _hoveredNode?.Id == node.Id;
            bool isPreviewNode = _hoveredNode is not null && _previewNodes.Contains(node.Id);
            bool isPreviewDimmed = _hoveredNode is not null && !isHovered && !isCurrent && !isVisited && !isPreviewNode;
            float dimFactor = isPreviewDimmed ? 0.34f : 1.0f;

            bool hasModifier = node.Threat.Modifier != SectorModifier.None;
            bool isOverclocked = node.Threat.Modifier == SectorModifier.Overclocked;

            float baseRadius = isBoss ? 28f : 17.5f;
            float radius = isHovered ? baseRadius * 1.08f : baseRadius;

            Color typeColor = GetNodeColor(node.NodeType);
            Color fillColor = isVisited && !isCurrent
                ? AstralPalette.SurfaceBase
                : AstralPalette.SurfaceElevated;
            if (isPreviewDimmed)
            {
                fillColor.A *= 0.62f;
            }

            // Overclocked Apex Elite: pulsing jagged 8-point crimson-brass diamond crown outer halo
            if (isOverclocked)
            {
                float apexPulse = 0.5f + 0.5f * Mathf.Sin(_pulseTime * 3.1f);
                float outerR = radius + 7.5f + apexPulse * 2.4f;
                float innerR = radius + 2.8f + apexPulse * 1.0f;
                Vector2[] crownHalo = BuildStarPolygon(pos, outerR, innerR, 8);
                Color apexColor = AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrassBright, 0.38f);
                apexColor.A = (0.58f + 0.30f * apexPulse) * dimFactor;
                DrawClosedPolyline(crownHalo, apexColor, 1.5f);
            }

            // Calm brushed brass outer ring + subtle pulse for reachable next floor
            if (isReachable)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(_pulseTime * 2.6f);
                float pulseRadius = radius + 4.5f + pulse * 3.5f;
                Color pulseColor = new(
                    AstralPalette.AccentBrass.R,
                    AstralPalette.AccentBrass.G,
                    AstralPalette.AccentBrass.B,
                    (0.22f + 0.34f * (1f - pulse)) * dimFactor);

                if (isBoss)
                {
                    Vector2[] pulseOct = BuildRegularPolygon(pos, pulseRadius, 8, Mathf.Pi / 8f);
                    DrawClosedPolyline(pulseOct, pulseColor, 1.5f);
                }
                else
                {
                    DrawArc(pos, pulseRadius, 0f, Mathf.Tau, 36, pulseColor, 1.5f, true);
                }
            }

            // Crisp current-position marker ring
            if (isCurrent)
            {
                if (isBoss)
                {
                    Vector2[] curOct = BuildRegularPolygon(pos, radius + 5f, 8, Mathf.Pi / 8f);
                    DrawClosedPolyline(curOct, AstralPalette.TextSecondary, 1.6f);
                }
                else
                {
                    DrawArc(pos, radius + 5f, 0f, Mathf.Tau, 36, AstralPalette.TextSecondary, 1.6f, true);
                }
            }

            // Hover highlight outline
            if (isHovered)
            {
                float hoverR = radius + 3.5f;
                Color hoverColor = isReachable ? AstralPalette.AccentBrassBright : AstralPalette.HoverOutline;
                if (isBoss)
                {
                    Vector2[] hoverOct = BuildRegularPolygon(pos, hoverR, 8, Mathf.Pi / 8f);
                    DrawClosedPolyline(hoverOct, hoverColor, 1.5f);
                }
                else
                {
                    DrawArc(pos, hoverR, 0f, Mathf.Tau, 36, hoverColor, 1.5f, true);
                }
            }

            if (isBoss)
            {
                // Dignified octagonal seal with muted crimson-brass rim
                Vector2[] oct = BuildRegularPolygon(pos, radius, 8, Mathf.Pi / 8f);
                DrawPolygon(oct, [fillColor]);

                Color bossOuterRim = isReachable || isPreviewNode
                    ? AstralPalette.AccentBrass
                    : AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrass, 0.35f);
                bossOuterRim.A *= dimFactor;
                DrawClosedPolyline(oct, bossOuterRim, isReachable ? 2.0f : 1.5f);

                Vector2[] innerDiamond =
                [
                    pos + new Vector2(0f, -(radius - 4.5f)),
                    pos + new Vector2(radius - 4.5f, 0f),
                    pos + new Vector2(0f, radius - 4.5f),
                    pos + new Vector2(-(radius - 4.5f), 0f)
                ];
                DrawClosedPolyline(
                    innerDiamond,
                    new Color(AstralPalette.AccentBrass.R, AstralPalette.AccentBrass.G, AstralPalette.AccentBrass.B, 0.55f * dimFactor),
                    1.0f);

                Color bossGlyphColor = isVisited && !isCurrent
                    ? AstralPalette.TextDim
                    : AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrass, 0.35f);
                bossGlyphColor.A *= dimFactor;
                DrawNodeGlyph(node.NodeType, pos, radius * 0.60f, bossGlyphColor, font);
            }
            else
            {
                DrawCircle(pos, radius, fillColor, true, -1f, true);

                Color borderColor;
                float borderWidth;
                if (isReachable)
                {
                    borderColor = AstralPalette.AccentBrass;
                    borderWidth = 2.0f;
                }
                else if (isCurrent)
                {
                    borderColor = AstralPalette.AccentBrass;
                    borderWidth = 1.6f;
                }
                else if (isPreviewNode && !isVisited)
                {
                    borderColor = AstralPalette.AccentBrass.Lerp(AstralPalette.TextPrimary, 0.25f);
                    borderWidth = 1.6f;
                }
                else if (isVisited)
                {
                    borderColor = new Color(0.24f, 0.28f, 0.36f, 0.75f);
                    borderWidth = 1.0f;
                }
                else
                {
                    borderColor = AstralPalette.HairlineStrong;
                    borderWidth = 1.0f;
                }

                borderColor.A *= dimFactor;
                DrawArc(pos, radius, 0f, Mathf.Tau, 36, borderColor, borderWidth, true);

                Color glyphColor = isVisited && !isCurrent
                    ? new Color(0.38f, 0.43f, 0.52f, 0.72f)
                    : isReachable || isPreviewNode
                        ? typeColor.Lerp(AstralPalette.AccentBrassBright, 0.25f)
                        : typeColor.Lerp(AstralPalette.TextSecondary, 0.45f);
                glyphColor.A *= dimFactor;

                DrawNodeGlyph(node.NodeType, pos, radius * 0.62f, glyphColor, font);
            }

            // Quiet visited indicator
            if (isVisited && !isCurrent)
            {
                Vector2 ck = pos + new Vector2(radius * 0.66f, -radius * 0.66f);
                DrawCircle(ck, 6.0f, AstralPalette.SurfaceBase, true, -1f, true);
                DrawArc(ck, 6.0f, 0f, Mathf.Tau, 16, AstralPalette.HairlineStrong, 1.0f, true);
                DrawPolyline([
                    ck + new Vector2(-2.6f, 0.2f),
                    ck + new Vector2(-0.6f, 2.2f),
                    ck + new Vector2(2.8f, -2.2f)
                ], AstralPalette.HpGreen.Lerp(AstralPalette.TextSecondary, 0.25f), 1.4f, true);
            }
            else if (hasModifier)
            {
                // Miniature modifier diamond pip at top-right of the node
                Vector2 pipCenter = pos + new Vector2(radius * 0.76f, -radius * 0.76f);
                const float d = 4.6f;
                Vector2[] diamond =
                [
                    pipCenter + new Vector2(0f, -d),
                    pipCenter + new Vector2(d, 0f),
                    pipCenter + new Vector2(0f, d),
                    pipCenter + new Vector2(-d, 0f)
                ];

                Color pipBg = AstralPalette.SurfaceBase;
                pipBg.A *= dimFactor;
                Color pipAccent = GetModifierAccentColor(node.Threat.Modifier);
                pipAccent.A *= dimFactor;

                DrawPolygon(diamond, [pipBg]);
                DrawClosedPolyline(diamond, pipAccent, 1.2f);
                DrawCircle(pipCenter, 1.4f, pipAccent, true, -1f, true);
            }

            // Crisp tiny "APEX" tag pill above Overclocked Apex Elite nodes
            if (isOverclocked)
            {
                const float tagW = 34f;
                const float tagH = 12f;
                float tagY = pos.Y - radius - 16f;
                var tagRect = new Rect2(pos.X - tagW * 0.5f, tagY, tagW, tagH);

                Color tagBg = AstralPalette.SurfaceBase;
                tagBg.A *= dimFactor;
                Color tagBorder = AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrass, 0.40f);
                tagBorder.A *= dimFactor;
                Color tagText = AstralPalette.AccentBrassBright;
                tagText.A *= dimFactor;

                DrawRect(tagRect, tagBg, true);
                DrawRect(tagRect, tagBorder, false, 1.0f);
                DrawString(
                    font,
                    new Vector2(pos.X - tagW * 0.5f, tagY + 9.5f),
                    "APEX",
                    HorizontalAlignment.Center,
                    tagW,
                    8,
                    tagText);
            }

            // Crisp tactical caption on hovered or reachable nodes
            if (isHovered || isReachable)
            {
                string typeLabel = FormatNodeType(node.NodeType);
                string modShortTag = hasModifier
                    ? SectorModifierInfo.For(node.Threat.Modifier).ShortTag
                    : string.Empty;
                string caption = string.IsNullOrEmpty(modShortTag)
                    ? typeLabel
                    : $"{typeLabel} · {modShortTag}";

                float capW = string.IsNullOrEmpty(modShortTag)
                    ? 64f
                    : Math.Max(78f, caption.Length * 6.0f + 12f);
                float capH = 15f;
                float capY = pos.Y + radius + 7f;
                var capRect = new Rect2(pos.X - capW * 0.5f, capY, capW, capH);

                DrawRect(capRect, AstralPalette.SurfaceBase, true);
                DrawRect(capRect, isReachable ? AstralPalette.AccentBrass : AstralPalette.HairlineStrong, false, 1.0f);
                DrawString(
                    font,
                    new Vector2(pos.X - capW * 0.5f, capY + 11f),
                    caption,
                    HorizontalAlignment.Center,
                    capW,
                    9,
                    isReachable ? AstralPalette.AccentBrass : AstralPalette.TextSecondary);
            }
        }

        private void DrawNodeGlyph(MapNodeType type, Vector2 c, float r, Color accent, Font font)
        {
            switch (type)
            {
                case MapNodeType.Skirmish:
                {
                    float b = r * 0.72f;
                    DrawLine(c + new Vector2(-b, b), c + new Vector2(b, -b), accent, 1.8f, true);
                    DrawLine(c + new Vector2(b, b), c + new Vector2(-b, -b), accent, 1.8f, true);
                    DrawCircle(c, r * 0.16f, AstralPalette.SurfaceElevated, true, -1f, true);
                    break;
                }
                case MapNodeType.Elite:
                {
                    Vector2[] star = BuildStarPolygon(c, r * 0.92f, r * 0.44f, 6);
                    DrawClosedPolyline(star, accent, 1.6f);
                    DrawCircle(c, r * 0.22f, accent, true, -1f, true);
                    break;
                }
                case MapNodeType.ForgeCamp:
                {
                    Vector2[] hex = BuildRegularPolygon(c, r * 0.88f, 6, -Mathf.Pi / 6f);
                    DrawClosedPolyline(hex, accent, 1.5f);
                    Vector2[] triangle =
                    [
                        c + new Vector2(0f, -r * 0.45f),
                        c + new Vector2(r * 0.42f, r * 0.34f),
                        c + new Vector2(-r * 0.42f, r * 0.34f)
                    ];
                    DrawPolygon(triangle, [accent]);
                    break;
                }
                case MapNodeType.VoidMarket:
                {
                    Vector2[] diamond =
                    [
                        c + new Vector2(0f, -r * 0.82f),
                        c + new Vector2(r * 0.64f, 0f),
                        c + new Vector2(0f, r * 0.82f),
                        c + new Vector2(-r * 0.64f, 0f)
                    ];
                    DrawClosedPolyline(diamond, accent, 1.6f);
                    DrawCircle(c, r * 0.20f, accent, true, -1f, true);
                    break;
                }
                case MapNodeType.AnomalyShrine:
                {
                    DrawArc(c, r * 0.84f, 0.2f, Mathf.Tau - 0.3f, 24, accent, 1.4f, true);
                    DrawString(font, c + new Vector2(-12f, 5f), "?", HorizontalAlignment.Center, 24f, 14, accent);
                    break;
                }
                case MapNodeType.TreasureVault:
                {
                    Vector2[] hex = BuildRegularPolygon(c, r * 0.90f, 6, 0f);
                    DrawClosedPolyline(hex, accent, 1.5f);
                    Vector2[] keyDiamond =
                    [
                        c + new Vector2(0f, -r * 0.48f),
                        c + new Vector2(r * 0.42f, 0f),
                        c + new Vector2(0f, r * 0.48f),
                        c + new Vector2(-r * 0.42f, 0f)
                    ];
                    DrawPolygon(keyDiamond, [accent]);
                    DrawCircle(c, r * 0.14f, AstralPalette.SurfaceElevated, true, -1f, true);
                    break;
                }
                case MapNodeType.ArmoryRelay:
                {
                    float w = r * 0.76f;
                    float h = r * 0.62f;
                    DrawPolyline([
                        c + new Vector2(-w * 0.16f, -h),
                        c + new Vector2(-w * 0.86f, 0f),
                        c + new Vector2(-w * 0.16f, h)
                    ], accent, 1.7f, true);
                    DrawPolyline([
                        c + new Vector2(w * 0.16f, -h),
                        c + new Vector2(w * 0.86f, 0f),
                        c + new Vector2(w * 0.16f, h)
                    ], accent, 1.7f, true);
                    DrawLine(c + new Vector2(-w * 0.36f, 0f), c + new Vector2(w * 0.36f, 0f), accent, 1.8f, true);
                    break;
                }
                case MapNodeType.Boss:
                {
                    Vector2[] crown =
                    [
                        c + new Vector2(-r * 0.60f, r * 0.40f),
                        c + new Vector2(-r * 0.68f, -r * 0.32f),
                        c + new Vector2(-r * 0.26f, -r * 0.04f),
                        c + new Vector2(0f, -r * 0.56f),
                        c + new Vector2(r * 0.26f, -r * 0.04f),
                        c + new Vector2(r * 0.68f, -r * 0.32f),
                        c + new Vector2(r * 0.60f, r * 0.40f)
                    ];
                    DrawPolygon(crown, [accent]);
                    Color trimColor = new(
                        AstralPalette.AccentBrass.R,
                        AstralPalette.AccentBrass.G,
                        AstralPalette.AccentBrass.B,
                        AstralPalette.AccentBrass.A * accent.A);
                    DrawClosedPolyline(crown, trimColor, 1.3f);
                    break;
                }
            }
        }

        private static StarSpec[] BuildDeterministicStars(int count)
        {
            var stars = new StarSpec[count];
            uint state = 0x5A17C0DEu;

            for (int i = 0; i < count; i++)
            {
                float nx = NextFloat(ref state);
                float ny = NextFloat(ref state);
                float radius = 0.7f + NextFloat(ref state) * 0.9f;
                float baseAlpha = 0.08f + NextFloat(ref state) * 0.16f;
                stars[i] = new StarSpec(nx, ny, radius, baseAlpha);
            }

            return stars;
        }

        private static float NextFloat(ref uint state)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state & 0x00FFFFFFu) / (float)0x01000000u;
        }

        private static Vector2[] BuildRegularPolygon(Vector2 center, float radius, int sides, float startAngle)
        {
            var pts = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = startAngle + i * (Mathf.Tau / sides);
                pts[i] = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            }

            return pts;
        }

        private static Vector2[] BuildStarPolygon(Vector2 center, float outerR, float innerR, int points)
        {
            var pts = new Vector2[points * 2];
            for (int i = 0; i < pts.Length; i++)
            {
                float a = -Mathf.Pi * 0.5f + i * (Mathf.Pi / points);
                float rad = (i % 2 == 0) ? outerR : innerR;
                pts[i] = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rad;
            }

            return pts;
        }

        private void DrawClosedPolyline(Vector2[] pts, Color color, float width)
        {
            if (pts.Length < 2)
            {
                return;
            }

            var closed = new Vector2[pts.Length + 1];
            Array.Copy(pts, closed, pts.Length);
            closed[^1] = pts[0];
            DrawPolyline(closed, color, width, true);
        }
    }
}
