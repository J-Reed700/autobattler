using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Title &amp; New-Run setup screen with Commander selection, clickable GlossaryRichText descriptions,
/// Battle Mode toggle, Seed entry, Breach Depth selector, Run Codex modal, and Continue Save support.
/// </summary>
public sealed partial class TitleScreen : Control
{
    private static readonly Color CodexBackdropScrim = new(0.015f, 0.018f, 0.028f, 0.86f);

    private readonly Dictionary<CommanderDefId, PanelContainer> _commanderPanels = [];
    private readonly Dictionary<CommanderDefId, Button> _commanderSelectButtons = [];
    private readonly Dictionary<CommanderDefId, Color> _commanderFactionColors = [];

    private IContentCatalog? _catalog;
    /// <summary>The content the screen offers, as <see cref="Configure"/> gave it.</summary>
    private IContentCatalog Catalog => _catalog ?? throw new InvalidOperationException("Configure the title screen with the content catalog before showing it.");
    private bool _hasSavedRun;
    private MetaSnapshot? _meta;
    /// <summary>The player's progress, as <see cref="Configure"/> or <see cref="RefreshMeta"/> last gave it.</summary>
    private MetaSnapshot Meta => _meta ?? throw new InvalidOperationException("Configure the title screen with the player's progress before showing it.");
    private bool _uiBuilt;

    private CommanderDefId _selectedCommanderId = new("vaelis");
    private BattleModeKind _selectedMode = BattleModeKind.TacticalClash;
    private ulong _currentSeed = 20261128UL;
    private int _selectedBreachDepth;

    private GridContainer? _commandersRow;
    private Button? _tacticalBtn;
    private Button? _blitzBtn;
    private Label? _modeDescLabel;
    private LineEdit? _seedEdit;
    private Button? _depthMinusBtn;
    private Button? _depthPlusBtn;
    private PanelContainer? _depthBadgePanel;
    private Label? _depthBadgeLabel;
    private GlossaryRichText? _depthSummaryRich;
    private Button? _embarkBtn;
    private Button? _continueBtn;
    private Button? _codexBtn;
    private Button? _wardrobeBtn;
    private Control? _codexOverlay;
    private Control? _wardrobeOverlay;
    private VBoxContainer? _wardrobeList;
    private Label? _wardrobeSubtitleLabel;
    private Label? _codexTotalRunsValue;
    private Label? _codexVictoriesValue;
    private Label? _codexWinRateValue;
    private Label? _codexBestDepthValue;
    private VBoxContainer? _codexRunsList;

    public event Action<CommanderDefId, BattleModeKind, ulong, int>? StartRunRequested;
    public event Action? ContinueRunRequested;
    /// <summary>Asks to dress a commander in a cosmetic, or (with null) to empty its slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public override void _Ready() => BuildUiIfNeeded();

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape)
        {
            if (_wardrobeOverlay is { Visible: true })
            {
                CloseWardrobeModal();
                GetViewport().SetInputAsHandled();
                return;
            }

            if (_codexOverlay is { Visible: true })
            {
                CloseCodexModal();
                GetViewport().SetInputAsHandled();
            }
        }
    }

    /// <summary>Sets the title screen up with the commanders to offer, whether a run can be continued, and the player's progress.</summary>
    public void Configure(IContentCatalog catalog, bool hasSavedRun, MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(meta);
        _catalog = catalog;
        _hasSavedRun = hasSavedRun;
        _meta = meta;

        BuildUiIfNeeded();
        PopulateCommanders(catalog);
        RefreshModeButtons();
        RefreshBreachDepthUi();
        RefreshContinueButton();
        CloseCodexModal();
        CloseWardrobeModal();
        RefreshMeta(meta);
    }

    /// <summary>Redraws the codex and wardrobe from the player's progress as it now stands.</summary>
    public void RefreshMeta(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        _meta = meta;
        RefreshCodexButton();
        RefreshWardrobeButton();
        RefreshCodexModal();
        RefreshWardrobeModal();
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

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            "bg_title_citadel",
            AstralPalette.VoidBg,
            scrimAlpha: 0.74f);
        AddChild(backdrop);

        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        scroll.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(scroll);

        var outerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerMargin.AddThemeConstantOverride("margin_left", 28);
        outerMargin.AddThemeConstantOverride("margin_right", 28);
        outerMargin.AddThemeConstantOverride("margin_top", 16);
        outerMargin.AddThemeConstantOverride("margin_bottom", 16);
        scroll.AddChild(outerMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center
        };
        rootCol.AddThemeConstantOverride("separation", 12);
        outerMargin.AddChild(rootCol);

        // Monumental Architectural Title Banner
        var titleBox = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
            CustomMinimumSize = new Vector2(560.0f, 0.0f)
        };
        titleBox.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(titleBox);

        var titleLbl = new Label
        {
            Text = "ASTRAL BREACH",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(
            titleLbl,
            fontSize: 40,
            color: AstralPalette.TextPrimary,
            bold: true,
            letterSpacing: 6);
        titleBox.AddChild(titleLbl);

        titleBox.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));

        var subtitleLbl = new Label
        {
            Text = "TACTICAL HEX-GRID DECKBUILDER",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(
            subtitleLbl,
            fontSize: 11,
            color: AstralPalette.TextSecondary,
            bold: false,
            letterSpacing: 4);
        titleBox.AddChild(subtitleLbl);

        // Commander Selection Header & 3x2 Grid
        var sectionLbl = new Label
        {
            Text = "SELECT YOUR COMMANDER",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(sectionLbl, AstralPalette.TextDim, fontSize: 10);
        rootCol.AddChild(sectionLbl);

        _commandersRow = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _commandersRow.AddThemeConstantOverride("h_separation", 12);
        _commandersRow.AddThemeConstantOverride("v_separation", 12);
        rootCol.AddChild(_commandersRow);

        // Run Configuration & Launch Bar
        var configPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        configPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 14));
        rootCol.AddChild(configPanel);

        var configMargin = new MarginContainer();
        configMargin.AddThemeConstantOverride("margin_left", 22);
        configMargin.AddThemeConstantOverride("margin_right", 22);
        configMargin.AddThemeConstantOverride("margin_top", 16);
        configMargin.AddThemeConstantOverride("margin_bottom", 16);
        configPanel.AddChild(configMargin);

        var configCol = new VBoxContainer();
        configCol.AddThemeConstantOverride("separation", 14);
        configMargin.AddChild(configCol);

        // 3-Column Horizontal Strip: COMBAT PROTOCOL | SECTOR SEED | BREACH DEPTH
        var controlsRow = new HBoxContainer();
        controlsRow.AddThemeConstantOverride("separation", 18);
        configCol.AddChild(controlsRow);

        // Column 1: Combat Protocol
        var modeCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        modeCol.AddThemeConstantOverride("separation", 8);
        controlsRow.AddChild(modeCol);

        var modeTitle = new Label { Text = "COMBAT PROTOCOL" };
        AstralUiKit.StyleEyebrowLabel(modeTitle, AstralPalette.TextDim, fontSize: 10);
        modeCol.AddChild(modeTitle);

        var modeBtnRow = new HBoxContainer();
        modeBtnRow.AddThemeConstantOverride("separation", 8);
        modeCol.AddChild(modeBtnRow);

        _tacticalBtn = AstralUiKit.CreateSecondaryButton("Tactical Clash", minHeight: 36, fontSize: 12);
        _tacticalBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _tacticalBtn.Pressed += () => SelectMode(BattleModeKind.TacticalClash);
        modeBtnRow.AddChild(_tacticalBtn);

        _blitzBtn = AstralUiKit.CreateSecondaryButton("Real-Time Blitz", minHeight: 36, fontSize: 12);
        _blitzBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _blitzBtn.Pressed += () => SelectMode(BattleModeKind.RealtimeBlitz);
        modeBtnRow.AddChild(_blitzBtn);

        _modeDescLabel = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_modeDescLabel, fontSize: 12, color: AstralPalette.TextMuted);
        modeCol.AddChild(_modeDescLabel);

        ColorRect ruleLeft = AstralUiKit.CreateVerticalRule(64.0f);
        ruleLeft.SizeFlagsVertical = SizeFlags.ExpandFill;
        controlsRow.AddChild(ruleLeft);

        // Column 2: Sector Seed
        var seedCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        seedCol.AddThemeConstantOverride("separation", 8);
        controlsRow.AddChild(seedCol);

        var seedTitle = new Label { Text = "SECTOR SEED" };
        AstralUiKit.StyleEyebrowLabel(seedTitle, AstralPalette.TextDim, fontSize: 10);
        seedCol.AddChild(seedTitle);

        var seedRow = new HBoxContainer();
        seedRow.AddThemeConstantOverride("separation", 8);
        seedCol.AddChild(seedRow);

        StyleBoxFlat seedNormalStyle = AstralUiKit.MakeInsetTrayStyle();
        seedNormalStyle.ContentMarginLeft = 10.0f;
        seedNormalStyle.ContentMarginRight = 10.0f;
        seedNormalStyle.ContentMarginTop = 4.0f;
        seedNormalStyle.ContentMarginBottom = 4.0f;

        StyleBoxFlat seedFocusStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass);
        seedFocusStyle.ContentMarginLeft = 10.0f;
        seedFocusStyle.ContentMarginRight = 10.0f;
        seedFocusStyle.ContentMarginTop = 4.0f;
        seedFocusStyle.ContentMarginBottom = 4.0f;

        _seedEdit = new LineEdit
        {
            Text = _currentSeed.ToString(),
            PlaceholderText = "Numeric or text seed",
            MaxLength = 24,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0.0f, 36.0f)
        };
        _seedEdit.AddThemeStyleboxOverride("normal", seedNormalStyle);
        _seedEdit.AddThemeStyleboxOverride("focus", seedFocusStyle);
        _seedEdit.AddThemeColorOverride("font_color", AstralPalette.TextPrimary);
        _seedEdit.AddThemeColorOverride("font_placeholder_color", AstralPalette.TextDim);
        _seedEdit.AddThemeColorOverride("caret_color", AstralPalette.AccentBrass);
        _seedEdit.AddThemeFontSizeOverride("font_size", 13);
        if (ArtRegistry.MonoFont is { } seedMonoFont)
        {
            _seedEdit.AddThemeFontOverride("font", seedMonoFont);
        }
        seedRow.AddChild(_seedEdit);

        Button randomizeBtn = AstralUiKit.CreateGhostButton("RANDOMIZE", 36, 11);
        randomizeBtn.CustomMinimumSize = new Vector2(104.0f, 36.0f);
        randomizeBtn.Pressed += OnRandomizeSeed;
        seedRow.AddChild(randomizeBtn);

        var seedHint = new Label
        {
            Text = "Identical seeds generate identical star-charts & encounters.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(seedHint, fontSize: 12, color: AstralPalette.TextMuted);
        seedCol.AddChild(seedHint);

        ColorRect ruleRight = AstralUiKit.CreateVerticalRule(64.0f);
        ruleRight.SizeFlagsVertical = SizeFlags.ExpandFill;
        controlsRow.AddChild(ruleRight);

        // Column 3: Breach Depth Stepper (0-5)
        var depthCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        depthCol.AddThemeConstantOverride("separation", 8);
        controlsRow.AddChild(depthCol);

        var depthTitle = new Label { Text = "BREACH DEPTH" };
        AstralUiKit.StyleEyebrowLabel(depthTitle, AstralPalette.TextDim, fontSize: 10);
        depthCol.AddChild(depthTitle);

        var depthStepperRow = new HBoxContainer();
        depthStepperRow.AddThemeConstantOverride("separation", 6);
        depthCol.AddChild(depthStepperRow);

        _depthMinusBtn = AstralUiKit.CreateGhostButton("-", 36, 14);
        _depthMinusBtn.CustomMinimumSize = new Vector2(36.0f, 36.0f);
        _depthMinusBtn.Pressed += () => AdjustBreachDepth(-1);
        depthStepperRow.AddChild(_depthMinusBtn);

        _depthBadgePanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(180.0f, 36.0f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        depthStepperRow.AddChild(_depthBadgePanel);

        var depthBadgeMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        depthBadgeMargin.AddThemeConstantOverride("margin_left", 10);
        depthBadgeMargin.AddThemeConstantOverride("margin_right", 10);
        depthBadgeMargin.AddThemeConstantOverride("margin_top", 4);
        depthBadgeMargin.AddThemeConstantOverride("margin_bottom", 4);
        _depthBadgePanel.AddChild(depthBadgeMargin);

        _depthBadgeLabel = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        depthBadgeMargin.AddChild(_depthBadgeLabel);

        _depthPlusBtn = AstralUiKit.CreateGhostButton("+", 36, 14);
        _depthPlusBtn.CustomMinimumSize = new Vector2(36.0f, 36.0f);
        _depthPlusBtn.Pressed += () => AdjustBreachDepth(1);
        depthStepperRow.AddChild(_depthPlusBtn);

        _depthSummaryRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        depthCol.AddChild(_depthSummaryRich);

        // Subtle horizontal hairline divider above CTA Row
        var ctaDivider = new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        configCol.AddChild(ctaDivider);

        // Bottom CTA Row (Strict 90/8/2 Hierarchy)
        var actionRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        actionRow.AddThemeConstantOverride("separation", 14);
        configCol.AddChild(actionRow);

        _embarkBtn = AstralUiKit.CreatePrimaryButton("EMBARK INTO THE BREACH", minHeight: 46, fontSize: 15);
        _embarkBtn.CustomMinimumSize = new Vector2(280.0f, 46.0f);
        _embarkBtn.Pressed += OnEmbarkPressed;
        actionRow.AddChild(_embarkBtn);

        _continueBtn = AstralUiKit.CreateSecondaryButton("CONTINUE SAVED RUN", minHeight: 46, fontSize: 14);
        _continueBtn.CustomMinimumSize = new Vector2(232.0f, 46.0f);
        _continueBtn.Pressed += () => ContinueRunRequested?.Invoke();
        actionRow.AddChild(_continueBtn);

        _codexBtn = AstralUiKit.CreateGhostButton("RUN CODEX", minHeight: 46, fontSize: 12);
        _codexBtn.CustomMinimumSize = new Vector2(174.0f, 46.0f);
        _codexBtn.Pressed += OpenCodexModal;
        actionRow.AddChild(_codexBtn);

        _wardrobeBtn = AstralUiKit.CreateGhostButton("WARDROBE", minHeight: 46, fontSize: 12);
        _wardrobeBtn.CustomMinimumSize = new Vector2(174.0f, 46.0f);
        _wardrobeBtn.Pressed += OpenWardrobeModal;
        actionRow.AddChild(_wardrobeBtn);

        BuildCodexOverlay();
        BuildWardrobeOverlay();
    }

    private void PopulateCommanders(IContentCatalog catalog)
    {
        if (_commandersRow is null)
        {
            return;
        }

        ClearChildren(_commandersRow);
        _commanderPanels.Clear();
        _commanderSelectButtons.Clear();
        _commanderFactionColors.Clear();

        List<CommanderDefinition> commanders = catalog.Commanders.Values
            .OrderBy(c => c.Id.Value switch
            {
                "vaelis" => 0,
                "kaelen" => 1,
                "vexia" => 2,
                "solarius" => 3,
                "selene" => 4,
                "varek" => 5,
                _ => 6
            })
            .ThenBy(c => c.Name, StringComparer.Ordinal)
            .ToList();

        if (commanders.Count > 0 && !catalog.Commanders.ContainsKey(_selectedCommanderId))
        {
            _selectedCommanderId = commanders[0].Id;
        }

        foreach (CommanderDefinition cmd in commanders)
        {
            PanelContainer cardPanel = BuildCommanderCard(cmd, catalog);
            _commandersRow.AddChild(cardPanel);
        }

        RefreshCommanderSelectionVisuals();
    }

    private PanelContainer BuildCommanderCard(CommanderDefinition cmd, IContentCatalog catalog)
    {
        Color factionColor = ResolveFactionColor(cmd.FactionTag);
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(290.0f, 252.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };

        var cardRoot = new VBoxContainer();
        cardRoot.AddThemeConstantOverride("separation", 0);
        panel.AddChild(cardRoot);

        // Razor-thin 2px faction accent strip at the very top of the card
        cardRoot.AddChild(AstralUiKit.CreateAccentStrip(factionColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        cardRoot.AddChild(margin);

        var col = new VBoxContainer();
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);

        // Top row: Matte Dark Portrait + Studio Typography Meta
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 10);
        col.AddChild(topRow);

        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(64.0f, 64.0f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        topRow.AddChild(portraitFrame);

        Texture2D? portrait = ArtRegistry.GetUnitPortrait(cmd.UnitDefId);
        if (portrait is not null)
        {
            var texRect = new TextureRect
            {
                Texture = portrait,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore
            };
            portraitFrame.AddChild(texRect);
        }
        else
        {
            var fallbackLbl = new Label
            {
                Text = cmd.Name.Length > 0 ? cmd.Name[0].ToString() : "?",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleDisplayLabel(fallbackLbl, 26, AstralPalette.TextSecondary, bold: true);
            portraitFrame.AddChild(fallbackLbl);
        }

        var headerInfo = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        headerInfo.AddThemeConstantOverride("separation", 2);
        topRow.AddChild(headerInfo);

        int maxHp = catalog.Units.TryGetValue(cmd.UnitDefId, out UnitDefinition? unitDef)
            ? unitDef.BaseStats.MaxHp
            : 75;

        var factionLbl = new Label
        {
            Text = AstralPalette.FormatFactionLabel(cmd.FactionTag),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(
            factionLbl,
            fontSize: 9,
            color: factionColor.Lerp(AstralPalette.TextSecondary, 0.25f),
            bold: true,
            letterSpacing: 2);
        headerInfo.AddChild(factionLbl);

        var nameLbl = new Label
        {
            Text = cmd.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, fontSize: 17, color: AstralPalette.TextPrimary, bold: true);
        headerInfo.AddChild(nameLbl);

        var titleLbl = new Label
        {
            Text = cmd.Title,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        titleLbl.AddThemeFontSizeOverride("font_size", 12);
        titleLbl.AddThemeColorOverride("font_color", AstralPalette.TextSecondary);
        if (ArtRegistry.BodyMediumFont is { } bodyMedFont)
        {
            titleLbl.AddThemeFontOverride("font", bodyMedFont);
        }
        headerInfo.AddChild(titleLbl);

        var statLineRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statLineRow.AddThemeConstantOverride("separation", 0);
        headerInfo.AddChild(statLineRow);

        var baseStatsLbl = new Label
        {
            Text = $"{maxHp} HP  ·  {cmd.StarterDeckCardIds.Count} CARDS",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(baseStatsLbl, fontSize: 10, color: AstralPalette.TextMuted);
        statLineRow.AddChild(baseStatsLbl);

        if (Meta.Records.HighestDepthByCommander.TryGetValue(cmd.Id, out int clearedDepth))
        {
            var clearedLbl = new Label
            {
                Text = $"  ·  CLEARED D{clearedDepth}",
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(clearedLbl, fontSize: 10, color: AstralPalette.AccentBrass, bold: true);
            statLineRow.AddChild(clearedLbl);
        }

        // Commander Description (GlossaryRichText for clickable keywords)
        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(cmd.Description, fontSize: 12, baseColor: AstralPalette.TextPrimary);
        col.AddChild(descRich);

        // Inset Starting Relic Tray (GlossaryRichText for clickable keywords)
        var relicPanel = new PanelContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        relicPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
        col.AddChild(relicPanel);

        var relicMargin = new MarginContainer();
        relicMargin.AddThemeConstantOverride("margin_left", 10);
        relicMargin.AddThemeConstantOverride("margin_right", 10);
        relicMargin.AddThemeConstantOverride("margin_top", 6);
        relicMargin.AddThemeConstantOverride("margin_bottom", 6);
        relicPanel.AddChild(relicMargin);

        var relicCol = new VBoxContainer();
        relicCol.AddThemeConstantOverride("separation", 2);
        relicMargin.AddChild(relicCol);

        string relicName = cmd.StartingRelicId.Value;
        string relicDesc = string.Empty;
        if (catalog.Relics.TryGetValue(cmd.StartingRelicId, out RelicDefinition? relicDef))
        {
            relicName = relicDef.Name;
            relicDesc = relicDef.Description;
        }

        var relicEyebrow = new Label
        {
            Text = "STARTING RELIC",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleEyebrowLabel(relicEyebrow, AstralPalette.TextDim, fontSize: 9);
        relicCol.AddChild(relicEyebrow);

        var relicHdr = new Label
        {
            Text = relicName,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(relicHdr, fontSize: 12, color: AstralPalette.AccentBrass, bold: false);
        relicCol.AddChild(relicHdr);

        var relicBodyRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        relicBodyRich.SetGlossaryText(relicDesc, fontSize: 11, baseColor: AstralPalette.TextSecondary);
        relicCol.AddChild(relicBodyRich);

        // Dedicated bottom select button so GlossaryRichText links remain unobstructed
        CommanderDefId cmdId = cmd.Id;
        Button selectBtn = AstralUiKit.CreateSecondaryButton("SELECT COMMANDER", minHeight: 30, fontSize: 11);
        selectBtn.Pressed += () => SelectCommander(cmdId);
        col.AddChild(selectBtn);

        _commanderPanels[cmd.Id] = panel;
        _commanderSelectButtons[cmd.Id] = selectBtn;
        _commanderFactionColors[cmd.Id] = factionColor;
        return panel;
    }

    private void SelectCommander(CommanderDefId commanderId)
    {
        _selectedCommanderId = commanderId;
        RefreshCommanderSelectionVisuals();
    }

    private void RefreshCommanderSelectionVisuals()
    {
        foreach ((CommanderDefId id, PanelContainer panel) in _commanderPanels)
        {
            bool selected = id == _selectedCommanderId;
            Color factionColor = _commanderFactionColors.GetValueOrDefault(id, AstralPalette.AccentBrass);

            panel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeAccentCardStyle(factionColor, selected));

            if (_commanderSelectButtons.TryGetValue(id, out Button? btn))
            {
                btn.Text = selected ? "SELECTED" : "SELECT COMMANDER";
                AstralUiKit.ApplySegmentedState(btn, selected, AstralPalette.AccentBrass);
            }
        }
    }

    private void SelectMode(BattleModeKind mode)
    {
        _selectedMode = mode;
        RefreshModeButtons();
    }

    private void RefreshModeButtons()
    {
        if (_tacticalBtn is null || _blitzBtn is null || _modeDescLabel is null)
        {
            return;
        }

        bool tactical = _selectedMode == BattleModeKind.TacticalClash;
        AstralUiKit.ApplySegmentedState(_tacticalBtn, tactical, AstralPalette.AccentBrass);
        AstralUiKit.ApplySegmentedState(_blitzBtn, !tactical, AstralPalette.AccentBrass);

        _modeDescLabel.Text = tactical
            ? "Paused Command Phase (5 Energy opening / 4 Energy pulses, 1-hex Commander step) + 5.0s Clash Pulses."
            : "Continuous combat with regenerating Energy, instant deployment, and card-hover Bullet-Time.";
    }

    private void AdjustBreachDepth(int delta)
    {
        _selectedBreachDepth = Math.Clamp(
            _selectedBreachDepth + delta,
            BreachDepthModifiers.MinBreachDepth,
            BreachDepthModifiers.MaxBreachDepth);
        RefreshBreachDepthUi();
    }

    private void RefreshBreachDepthUi()
    {
        _selectedBreachDepth = Math.Clamp(
            _selectedBreachDepth,
            BreachDepthModifiers.MinBreachDepth,
            BreachDepthModifiers.MaxBreachDepth);
        BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(_selectedBreachDepth);

        if (_depthMinusBtn is not null)
        {
            _depthMinusBtn.Disabled = _selectedBreachDepth <= BreachDepthModifiers.MinBreachDepth;
        }

        if (_depthPlusBtn is not null)
        {
            _depthPlusBtn.Disabled = _selectedBreachDepth >= BreachDepthModifiers.MaxBreachDepth;
        }

        Color readoutBorder = _selectedBreachDepth switch
        {
            0 => AstralPalette.Hairline,
            >= BreachDepthModifiers.MaxBreachDepth => AstralPalette.Hairline.Lerp(AstralPalette.EnemyAccent, 0.55f),
            _ => AstralPalette.Hairline.Lerp(AstralPalette.AccentBrass, 0.45f)
        };

        Color readoutTextColor = _selectedBreachDepth switch
        {
            0 => AstralPalette.TextPrimary,
            >= BreachDepthModifiers.MaxBreachDepth => AstralPalette.EnemyAccent,
            _ => AstralPalette.AccentBrass
        };

        if (_depthBadgePanel is not null)
        {
            _depthBadgePanel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeInsetTrayStyle(readoutBorder, cornerRadius: 2));
        }

        if (_depthBadgeLabel is not null)
        {
            _depthBadgeLabel.Text = $"DEPTH {mods.Depth} — {mods.Title.ToUpperInvariant()}";
            AstralUiKit.StyleMonoLabel(_depthBadgeLabel, fontSize: 12, color: readoutTextColor, bold: true, letterSpacing: 1);
        }

        if (_depthSummaryRich is not null)
        {
            string summaryText = $"Breach Depth {mods.Depth}: " + string.Join(" ", mods.ActiveRuleSummaries);
            _depthSummaryRich.SetGlossaryText(summaryText, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        }
    }

    private void RefreshContinueButton()
    {
        if (_continueBtn is null)
        {
            return;
        }

        _continueBtn.Visible = _hasSavedRun;
        _continueBtn.Disabled = !_hasSavedRun;
    }

    private void RefreshCodexButton()
    {
        if (_codexBtn is null)
        {
            return;
        }

        _codexBtn.Text = Meta.Records.TotalRuns > 0
            ? $"RUN CODEX ({Meta.Records.TotalVictories}W / {Meta.Records.TotalRuns})"
            : "RUN CODEX";
    }

    private void BuildCodexOverlay()
    {
        _codexOverlay = new Control
        {
            Name = "RunCodexOverlay",
            Visible = false,
            MouseFilter = MouseFilterEnum.Stop,
            ZIndex = 50
        };
        _codexOverlay.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_codexOverlay);

        var scrim = new ColorRect
        {
            Color = CodexBackdropScrim,
            MouseFilter = MouseFilterEnum.Stop
        };
        scrim.SetAnchorsPreset(LayoutPreset.FullRect);
        scrim.GuiInput += OnCodexBackdropGuiInput;
        _codexOverlay.AddChild(scrim);

        var centerMargin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Pass
        };
        centerMargin.SetAnchorsPreset(LayoutPreset.FullRect);
        centerMargin.AddThemeConstantOverride("margin_left", 40);
        centerMargin.AddThemeConstantOverride("margin_right", 40);
        centerMargin.AddThemeConstantOverride("margin_top", 32);
        centerMargin.AddThemeConstantOverride("margin_bottom", 32);
        _codexOverlay.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        centerMargin.AddChild(center);

        var modalCard = new PanelContainer
        {
            CustomMinimumSize = new Vector2(920.0f, 540.0f),
            MouseFilter = MouseFilterEnum.Stop
        };
        modalCard.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 20));
        center.AddChild(modalCard);

        var modalRoot = new VBoxContainer();
        modalRoot.AddThemeConstantOverride("separation", 0);
        modalCard.AddChild(modalRoot);

        modalRoot.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));

        var modalMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        modalMargin.AddThemeConstantOverride("margin_left", 24);
        modalMargin.AddThemeConstantOverride("margin_right", 24);
        modalMargin.AddThemeConstantOverride("margin_top", 18);
        modalMargin.AddThemeConstantOverride("margin_bottom", 20);
        modalRoot.AddChild(modalMargin);

        var modalCol = new VBoxContainer();
        modalCol.AddThemeConstantOverride("separation", 14);
        modalMargin.AddChild(modalCol);

        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 12);
        modalCol.AddChild(headerRow);

        VBoxContainer headerTitleBox = AstralUiKit.CreateSectionHeader(
            "EXPEDITION ARCHIVE",
            "RUN CODEX",
            AstralPalette.AccentBrass);
        headerTitleBox.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        headerRow.AddChild(headerTitleBox);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE", minHeight: 34, fontSize: 11);
        closeBtn.CustomMinimumSize = new Vector2(92.0f, 34.0f);
        closeBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        closeBtn.Pressed += CloseCodexModal;
        headerRow.AddChild(closeBtn);

        modalCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.45f));

        // Crisp Mono KPI Stat Strip
        var kpiPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        kpiPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
        modalCol.AddChild(kpiPanel);

        var kpiMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        kpiMargin.AddThemeConstantOverride("margin_left", 18);
        kpiMargin.AddThemeConstantOverride("margin_right", 18);
        kpiMargin.AddThemeConstantOverride("margin_top", 10);
        kpiMargin.AddThemeConstantOverride("margin_bottom", 10);
        kpiPanel.AddChild(kpiMargin);

        var statsRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statsRow.AddThemeConstantOverride("separation", 16);
        kpiMargin.AddChild(statsRow);

        VBoxContainer runsCell = AstralUiKit.CreateTelemetryCell(
            "RUNS",
            "0",
            out Label totalRunsLbl,
            AstralPalette.TextPrimary,
            valueFontSize: 18);
        _codexTotalRunsValue = totalRunsLbl;
        runsCell.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        statsRow.AddChild(runsCell);

        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));

        VBoxContainer victoriesCell = AstralUiKit.CreateTelemetryCell(
            "VICTORIES",
            "0",
            out Label victoriesLbl,
            AstralPalette.HpGreen,
            valueFontSize: 18);
        _codexVictoriesValue = victoriesLbl;
        victoriesCell.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        statsRow.AddChild(victoriesCell);

        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));

        VBoxContainer winRateCell = AstralUiKit.CreateTelemetryCell(
            "WIN RATE",
            "0%",
            out Label winRateLbl,
            AstralPalette.TextPrimary,
            valueFontSize: 18);
        _codexWinRateValue = winRateLbl;
        winRateCell.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        statsRow.AddChild(winRateCell);

        statsRow.AddChild(AstralUiKit.CreateVerticalRule(30.0f));

        VBoxContainer bestDepthCell = AstralUiKit.CreateTelemetryCell(
            "BEST DEPTH",
            "NONE",
            out Label bestDepthLbl,
            AstralPalette.AccentBrass,
            valueFontSize: 18);
        _codexBestDepthValue = bestDepthLbl;
        bestDepthCell.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        statsRow.AddChild(bestDepthCell);

        var historyHdr = new Label
        {
            Text = "RECENT EXPEDITIONS (UP TO 20)"
        };
        AstralUiKit.StyleEyebrowLabel(historyHdr, AstralPalette.TextDim, fontSize: 10);
        modalCol.AddChild(historyHdr);

        var runsScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        modalCol.AddChild(runsScroll);

        _codexRunsList = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _codexRunsList.AddThemeConstantOverride("separation", 6);
        runsScroll.AddChild(_codexRunsList);
    }

    private void OpenCodexModal()
    {
        RefreshCodexModal();
        if (_codexOverlay is not null)
        {
            _codexOverlay.Visible = true;
        }
    }

    private void CloseCodexModal()
    {
        if (_codexOverlay is not null)
        {
            _codexOverlay.Visible = false;
        }
    }

    private void OnCodexBackdropGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            CloseCodexModal();
            GetViewport().SetInputAsHandled();
        }
    }

    private void RefreshCodexModal()
    {
        if (_codexTotalRunsValue is null ||
            _codexVictoriesValue is null ||
            _codexWinRateValue is null ||
            _codexBestDepthValue is null ||
            _codexRunsList is null)
        {
            return;
        }

        MetaSnapshot meta = Meta;
        _codexTotalRunsValue.Text = meta.Records.TotalRuns.ToString();
        _codexVictoriesValue.Text = meta.Records.TotalVictories.ToString();
        int winPct = meta.Records.TotalRuns > 0
            ? (int)Math.Round(meta.Records.TotalVictories * 100.0 / meta.Records.TotalRuns)
            : 0;
        _codexWinRateValue.Text = $"{winPct}%";
        _codexBestDepthValue.Text = meta.Records.HighestBreachDepthCleared is int bestDepth
            ? $"DEPTH {bestDepth}"
            : "NONE";

        ClearChildren(_codexRunsList);

        if (meta.RecentRuns.Count == 0)
        {
            var emptyPanel = new PanelContainer
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            emptyPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
            _codexRunsList.AddChild(emptyPanel);

            var emptyMargin = new MarginContainer();
            emptyMargin.AddThemeConstantOverride("margin_left", 16);
            emptyMargin.AddThemeConstantOverride("margin_right", 16);
            emptyMargin.AddThemeConstantOverride("margin_top", 28);
            emptyMargin.AddThemeConstantOverride("margin_bottom", 28);
            emptyPanel.AddChild(emptyMargin);

            var emptyLbl = new Label
            {
                Text = "No completed expeditions recorded yet. Embark into the Breach to populate your Run Codex.",
                HorizontalAlignment = HorizontalAlignment.Center,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleBodyLabel(emptyLbl, fontSize: 14, color: AstralPalette.TextMuted);
            emptyMargin.AddChild(emptyLbl);
            return;
        }

        foreach (RunHistorySnapshot run in meta.RecentRuns)
        {
            _codexRunsList.AddChild(BuildCodexRunRow(run, meta.TotalActs));
        }
    }

    private static PanelContainer BuildCodexRunRow(RunHistorySnapshot entry, int totalActs)
    {
        Color outcomeColor = entry.Outcome.Victory ? AstralPalette.HpGreen : AstralPalette.EnemyAccent;
        var rowPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        rowPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());

        var rowContainer = new HBoxContainer();
        rowContainer.AddThemeConstantOverride("separation", 0);
        rowPanel.AddChild(rowContainer);

        rowContainer.AddChild(AstralUiKit.CreateAccentStrip(outcomeColor, 2.0f, vertical: true));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        rowContainer.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);

        var outcomeLbl = new Label
        {
            Text = entry.Outcome.Victory ? "VICTORY" : "DEFEAT",
            CustomMinimumSize = new Vector2(68.0f, 0.0f),
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(outcomeLbl, fontSize: 11, color: outcomeColor, bold: true, letterSpacing: 1);
        row.AddChild(outcomeLbl);

        var commanderLbl = new Label
        {
            Text = entry.CommanderName,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(commanderLbl, fontSize: 13, color: AstralPalette.TextPrimary, semiBold: true);
        row.AddChild(commanderLbl);

        var depthLbl = new Label
        {
            Text = $"DEPTH {entry.Settings.BreachDepth}",
            CustomMinimumSize = new Vector2(72.0f, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(depthLbl, fontSize: 11, color: AstralPalette.TextSecondary);
        row.AddChild(depthLbl);

        var actLbl = new Label
        {
            Text = $"ACT {entry.Outcome.ActReached}/{totalActs}",
            CustomMinimumSize = new Vector2(64.0f, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(actLbl, fontSize: 11, color: AstralPalette.TextSecondary);
        row.AddChild(actLbl);

        var modeLbl = new Label
        {
            Text = entry.Settings.Mode == BattleModeKind.TacticalClash ? "TACTICAL" : "BLITZ",
            CustomMinimumSize = new Vector2(72.0f, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(modeLbl, fontSize: 11, color: AstralPalette.TextMuted);
        row.AddChild(modeLbl);

        var winsLbl = new Label
        {
            Text = $"{entry.Outcome.BattlesWon}W ({entry.Outcome.ElitesDefeated}E)",
            CustomMinimumSize = new Vector2(80.0f, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(winsLbl, fontSize: 11, color: AstralPalette.TextSecondary);
        row.AddChild(winsLbl);

        var seedLbl = new Label
        {
            Text = $"SEED {entry.Settings.Seed}",
            CustomMinimumSize = new Vector2(130.0f, 0.0f),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(seedLbl, fontSize: 11, color: AstralPalette.TextDim);
        row.AddChild(seedLbl);

        return rowPanel;
    }

    private void OnRandomizeSeed()
    {
        _currentSeed = (ulong)Random.Shared.NextInt64(100000, 999999999);
        if (_seedEdit is not null)
        {
            _seedEdit.Text = _currentSeed.ToString();
        }
    }

    private void OnEmbarkPressed()
    {
        ulong seed = ParseSeed(_seedEdit?.Text);
        StartRunRequested?.Invoke(_selectedCommanderId, _selectedMode, seed, _selectedBreachDepth);
    }

    private ulong ParseSeed(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return _currentSeed;
        }

        string trimmed = text.Trim();
        if (ulong.TryParse(trimmed, out ulong numericSeed) && numericSeed > 0)
        {
            return numericSeed;
        }

        // Deterministic FNV-1a 64-bit hash for text seeds.
        ulong hash = 14695981039346656037UL;
        foreach (char c in trimmed)
        {
            hash ^= c;
            hash *= 1099511628211UL;
        }

        return hash == 0 ? 1UL : hash;
    }

    private static Color ResolveFactionColor(string factionTag) => AstralPalette.ForFaction(factionTag);

    private void RefreshWardrobeButton()
    {
        if (_wardrobeBtn is null)
        {
            return;
        }

        _wardrobeBtn.Text = $"WARDROBE ({Meta.Cosmetics.UnlockedIds.Count}/{Catalog.Cosmetics.Count})";
    }

    private void OpenWardrobeModal()
    {
        RefreshWardrobeModal();
        if (_wardrobeOverlay is not null)
        {
            _wardrobeOverlay.Visible = true;
        }
    }

    private void CloseWardrobeModal()
    {
        if (_wardrobeOverlay is not null)
        {
            _wardrobeOverlay.Visible = false;
        }
    }

    private void BuildWardrobeOverlay()
    {
        _wardrobeOverlay = new Control
        {
            Name = "HeroWardrobeOverlay",
            Visible = false,
            MouseFilter = MouseFilterEnum.Stop,
            ZIndex = 52
        };
        _wardrobeOverlay.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_wardrobeOverlay);

        var scrim = new ColorRect
        {
            Color = CodexBackdropScrim,
            MouseFilter = MouseFilterEnum.Stop
        };
        scrim.SetAnchorsPreset(LayoutPreset.FullRect);
        scrim.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
            {
                CloseWardrobeModal();
                GetViewport().SetInputAsHandled();
            }
        };
        _wardrobeOverlay.AddChild(scrim);

        var centerMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        centerMargin.SetAnchorsPreset(LayoutPreset.FullRect);
        centerMargin.AddThemeConstantOverride("margin_left", 40);
        centerMargin.AddThemeConstantOverride("margin_right", 40);
        centerMargin.AddThemeConstantOverride("margin_top", 32);
        centerMargin.AddThemeConstantOverride("margin_bottom", 32);
        _wardrobeOverlay.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        centerMargin.AddChild(center);

        var modalCard = new PanelContainer
        {
            CustomMinimumSize = new Vector2(920.0f, 560.0f),
            MouseFilter = MouseFilterEnum.Stop
        };
        modalCard.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.EclipseViolet,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 20));
        center.AddChild(modalCard);

        var modalRoot = new VBoxContainer();
        modalRoot.AddThemeConstantOverride("separation", 0);
        modalCard.AddChild(modalRoot);

        modalRoot.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.EclipseViolet, 2.0f));

        var modalMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        modalMargin.AddThemeConstantOverride("margin_left", 24);
        modalMargin.AddThemeConstantOverride("margin_right", 24);
        modalMargin.AddThemeConstantOverride("margin_top", 18);
        modalMargin.AddThemeConstantOverride("margin_bottom", 20);
        modalRoot.AddChild(modalMargin);

        var modalCol = new VBoxContainer();
        modalCol.AddThemeConstantOverride("separation", 12);
        modalMargin.AddChild(modalCol);

        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 12);
        modalCol.AddChild(headerRow);

        VBoxContainer headerTitleBox = AstralUiKit.CreateSectionHeader(
            "STRICTLY COSMETIC TROPHIES (0 STATS)",
            "HERO WARDROBE",
            AstralPalette.EclipseViolet);
        headerTitleBox.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        headerRow.AddChild(headerTitleBox);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE", minHeight: 34, fontSize: 11);
        closeBtn.CustomMinimumSize = new Vector2(92.0f, 34.0f);
        closeBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        closeBtn.Pressed += CloseWardrobeModal;
        headerRow.AddChild(closeBtn);

        _wardrobeSubtitleLabel = new Label
        {
            Text = "Elite & Boss trophy drops unlock permanently across runs."
        };
        AstralUiKit.StyleBodyLabel(_wardrobeSubtitleLabel, 12, AstralPalette.TextSecondary);
        modalCol.AddChild(_wardrobeSubtitleLabel);

        modalCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.EclipseViolet, 0.45f));

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        modalCol.AddChild(scroll);

        _wardrobeList = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _wardrobeList.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(_wardrobeList);
    }

    private void RefreshWardrobeModal()
    {
        if (_wardrobeList is null)
        {
            return;
        }

        ClearChildren(_wardrobeList);
        string cmdName = Catalog.Commanders.TryGetValue(_selectedCommanderId, out CommanderDefinition? cmd)
            ? cmd.Name
            : _selectedCommanderId.Value;
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = Meta.Cosmetics.EquippedFor(_selectedCommanderId);

        if (_wardrobeSubtitleLabel is not null)
        {
            _wardrobeSubtitleLabel.Text =
                $"Customizing {cmdName} — {equipped.Count}/4 slots equipped, {Meta.Cosmetics.UnlockedIds.Count}/{Catalog.Cosmetics.Count} trophies unlocked (Elite & Boss bonus drops).";
        }

        foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
        {
            List<HeroCosmeticDefinition> items = Catalog.Cosmetics.Values
                .Where(c => c.Slot == slot)
                .OrderBy(c => Meta.Cosmetics.IsUnlocked(c.Id) ? 0 : 1)
                .ThenByDescending(c => c.Rarity)
                .ThenBy(c => c.Name, StringComparer.Ordinal)
                .ToList();

            var hdr = new Label { Text = $"{slot.ToString().ToUpperInvariant()} SLOT" };
            AstralUiKit.StyleMonoLabel(hdr, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
            _wardrobeList.AddChild(hdr);

            var grid = new GridContainer { Columns = 2, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            grid.AddThemeConstantOverride("h_separation", 8);
            grid.AddThemeConstantOverride("v_separation", 8);
            _wardrobeList.AddChild(grid);

            equipped.TryGetValue(slot, out CosmeticDefId eqId);

            foreach (HeroCosmeticDefinition cos in items)
            {
                bool unlocked = Meta.Cosmetics.IsUnlocked(cos.Id);
                bool isEq = unlocked && eqId == cos.Id;
                Color primary = AstralUiKit.ParseHexSafe(cos.PrimaryColorHex, AstralUiKit.ForCosmeticRarity(cos.Rarity));

                var card = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                card.Modulate = unlocked ? Colors.White : new Color(0.68f, 0.70f, 0.76f, 0.72f);
                card.AddThemeStyleboxOverride(
                    "panel",
                    AstralUiKit.MakeTacticalPanel(
                        AstralPalette.SurfaceElevated,
                        isEq ? AstralPalette.AccentBrass : unlocked ? primary : AstralPalette.Hairline,
                        cornerRadius: 2,
                        borderWidth: 1,
                        shadowSize: isEq ? 8 : 3));
                grid.AddChild(card);

                var m = new MarginContainer();
                m.AddThemeConstantOverride("margin_left", 10);
                m.AddThemeConstantOverride("margin_right", 10);
                m.AddThemeConstantOverride("margin_top", 8);
                m.AddThemeConstantOverride("margin_bottom", 8);
                card.AddChild(m);

                var r = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                r.AddThemeConstantOverride("separation", 10);
                m.AddChild(r);

                r.AddChild(new ColorRect { Color = primary, CustomMinimumSize = new Vector2(6f, 36f), SizeFlagsVertical = SizeFlags.ExpandFill });

                var col = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                col.AddThemeConstantOverride("separation", 2);
                r.AddChild(col);

                var nl = new Label { Text = $"{cos.Name} · {cos.Rarity.ToString().ToUpperInvariant()}" };
                AstralUiKit.StyleDisplayLabel(nl, 12, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
                col.AddChild(nl);

                var dl = new Label
                {
                    Text = unlocked ? cos.Description : $"LOCKED — {cos.SourceHint}",
                    AutowrapMode = TextServer.AutowrapMode.WordSmart
                };
                AstralUiKit.StyleBodyLabel(dl, 10, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
                col.AddChild(dl);

                if (unlocked)
                {
                    Button b = isEq
                        ? AstralUiKit.CreateSecondaryButton("UNEQUIP", minHeight: 28f, fontSize: 10)
                        : AstralUiKit.CreatePrimaryButton("EQUIP", minHeight: 28f, fontSize: 10);
                    b.CustomMinimumSize = new Vector2(80f, 28f);
                    b.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                    CosmeticDefId cid = cos.Id;
                    CosmeticSlot cslot = cos.Slot;
                    b.Pressed += () => EquipCosmeticRequested?.Invoke(_selectedCommanderId, cslot, isEq ? null : cid);
                    r.AddChild(b);
                }
            }
        }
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

    /// <summary>Types <paramref name="seed"/> into the seed field and presses EMBARK with the current selections.</summary>
    internal void SmokeEmbark(ulong seed)
    {
        LineEdit seedEdit = _seedEdit ?? throw new InvalidOperationException("Title UI has not been built yet.");
        seedEdit.Text = seed.ToString(CultureInfo.InvariantCulture);
        OnEmbarkPressed();
    }

    /// <summary>Presses CONTINUE SAVED RUN; throws when that button is hidden because no save exists.</summary>
    internal void SmokeContinue()
    {
        if (!_hasSavedRun)
        {
            throw new InvalidOperationException("CONTINUE SAVED RUN is unavailable: the title reports no saved run.");
        }

        ContinueRunRequested?.Invoke();
    }
}
