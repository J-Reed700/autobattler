using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Master tactical battle screen mounting the 2.5D tilted 3D hex arena, fanned card hand,
/// matte obsidian telemetry bar, Trait Synergy drawer, Unit Inspector, Combat Log, and Breach Spoils modal.
/// </summary>
public sealed partial class BattleScreen : Control
{
    private const double FixedTickInterval = 1.0 / BattleAggregate.TicksPerSecond; // 0.05s (20Hz)
    private const float MomentCalloutDuration = 1.15f;

    private IContentCatalog _catalog = null!;
    private RunSession? _runSession;
    private BattleSession? _session;
    private MetaProfile _metaProfile = MetaProfile.Empty;
    private SfxManager? _sfx;
    private bool _uiBuilt;

    // Interactive state
    private CardSnapshot? _selectedCard;
    private CardSnapshot? _hoveredCard;
    private bool _commanderStepMode;
    private UnitId? _pickedUpUnitId;
    private double _tickAccumulator;
    private float _hitstopRemaining;
    private float _speedMultiplier = 1.0f;
    private bool _battleCompletionHandled;
    private int _pulseEnemyKills;
    private int _lastKillStreakCalloutTier;
    private float _momentCalloutElapsed = -1.0f;

    // Child views
    private HexBoard3DView _boardView = null!;
    private CardHandView _handView = null!;
    private UnitInspectorPanel _inspectorPanel = null!;
    private CombatLogPanel _combatLogPanel = null!;
    private CommanderBarkOverlay _barkOverlay = null!;
    private VBoxContainer _traitListBox = null!;

    // HUD labels & controls
    private ColorRect _topFactionAccentStrip = null!;
    private StyleBoxFlat _topBarStyle = null!;
    private StyleBoxFlat _commanderPortraitStyle = null!;
    private TextureRect _commanderAvatar = null!;
    private Control _momentCalloutHost = null!;
    private PanelContainer _momentCalloutPanel = null!;
    private ColorRect _momentCalloutTopStrip = null!;
    private ColorRect _momentCalloutBottomStrip = null!;
    private Label _momentCalloutLabel = null!;
    private Label _actLabel = null!;
    private VBoxContainer _depthCell = null!;
    private ColorRect _depthRule = null!;
    private Label _depthLabel = null!;
    private PanelContainer _encounterTierBadge = null!;
    private Label _encounterTierLabel = null!;
    private PanelContainer _sectorModBadge = null!;
    private Label _sectorModLabel = null!;
    private Label _encounterLabel = null!;
    private Label _commanderHpLabel = null!;
    private Label _salvageLabel = null!;
    private Label _phaseLabel = null!;
    private ColorRect _tacticalResourceRule = null!;
    private HBoxContainer _tacticalResourceRow = null!;
    private PanelContainer _starsPill = null!;
    private Label _starsLabel = null!;
    private PanelContainer _polarityPill = null!;
    private Label _polarityLabel = null!;
    private Label _waveLabel = null!;
    private Label _waveSuffixLabel = null!;
    private HBoxContainer _relicStrip = null!;
    private Label _energyLabel = null!;
    private Label _energyMetaLabel = null!;
    private Label _pilesReadoutLabel = null!;
    private Label _toastLabel = null!;
    private Button _clashButton = null!;
    private Button _stepButton = null!;
    private Button _speedButton = null!;
    private Button _modeButton = null!;
    private Button _deckButton = null!;
    private Button _muteButton = null!;
    private PanelContainer _modalOverlay = null!;
    private ColorRect _modalTopStrip = null!;
    private VBoxContainer _modalContent = null!;

    public event Action? ViewDeckRequested;
    public event Action? ReturnToMapRequested;
    public event Action? RunEndedRequested;
    public event Action? SaveAndMenuRequested;
    public event Action<CosmeticDefId>? CosmeticUnlockedInBattle;
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public string? LastKillingBlowSummary => _combatLogPanel?.KillingBlowSummary;
    public IReadOnlyList<string> LastCommanderDamageEvents => _combatLogPanel?.RecentCommanderEvents ?? [];

    public override void _Ready()
    {
        EnsureUiBuilt();
    }

    public void BindRunBattle(RunSession runSession, IContentCatalog catalog, SfxManager? sfx, MetaProfile? metaProfile = null)
    {
        EnsureUiBuilt();
        _runSession = runSession;
        _catalog = catalog;
        _sfx = sfx;
        _metaProfile = metaProfile ?? MetaProfile.Empty;
        _session = runSession.ActiveBattle;
        _inspectorPanel.BindCatalog(catalog);
        _boardView.SetPlayerCommanderCosmetics(
            AstralUiKit.ResolveEquippedCosmeticList(_metaProfile, runSession.Run.Commander.Id, catalog));

        _modalOverlay.Visible = false;
        _battleCompletionHandled = false;
        _selectedCard = null;
        _hoveredCard = null;
        _commanderStepMode = false;
        _pickedUpUnitId = null;
        _tickAccumulator = 0.0;
        _hitstopRemaining = 0.0f;
        _pulseEnemyKills = 0;
        _lastKillStreakCalloutTier = 0;
        _momentCalloutElapsed = -1.0f;
        _momentCalloutHost.Visible = false;

        ApplyCommanderTheme(runSession.Run.Commander.FactionTag);
        SyncMuteButtonVisuals();
        _barkOverlay.ResetForBattle();

        _boardView.SetActTheme(runSession.Run.ActNumber);
        UpdateActReadout(runSession.Run.ActNumber, RunAggregate.TotalActs);
        UpdateDepthBadge(runSession.Run.BreachDepth);

        if (_session is not null)
        {
            _ = _session.DrainVisualEvents();
            BattleSnapshot initialSnap = _session.GetSnapshot();
            _combatLogPanel.ResetForBattle(catalog, initialSnap);

            UnitSnapshot? bossUnit = initialSnap.Units.FirstOrDefault(
                u => u.Faction == Faction.Enemy && u.UnitClass == UnitClass.Boss);
            bool isBossFight = _session.Battle.Encounter.IsBossEncounter || bossUnit is not null;

            if (isBossFight)
            {
                _sfx?.PlayWaveHorn();
            }

            ShowToast($"Entered {_session.Battle.Encounter.Name}.");
            RefreshAll(resetActors: true);

            CommanderDefinition commander = runSession.Run.Commander;
            if (isBossFight)
            {
                ShowMomentCallout("BOSS CONTACT", AstralPalette.EnemyAccent);
                _boardView.TriggerBossArrivalImpact();
                _barkOverlay.TryTriggerCommanderBark(
                    commander.UnitDefId,
                    commander.FactionTag,
                    CommanderBarkOverlay.BarkTrigger.BossStart,
                    force: true);

                if (bossUnit is not null)
                {
                    _barkOverlay.ShowBossEntranceTaunt(bossUnit.DefId, bossUnit.Name, delaySeconds: 0.45f);
                }
            }
            else
            {
                _barkOverlay.TryTriggerCommanderBark(
                    commander.UnitDefId,
                    commander.FactionTag,
                    CommanderBarkOverlay.BarkTrigger.BattleStart,
                    force: true);
            }
        }
        else if (_runSession.Run.Phase == RunPhase.BattleReward)
        {
            ShowRunRewardModal();
        }
    }

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        UpdateMomentCallout((float)delta);

        if (_session is null || _runSession is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        if (snap.Outcome != BattleOutcome.InProgress)
        {
            if (!_battleCompletionHandled)
            {
                _battleCompletionHandled = true;
                HandleBattleEnded(snap);
            }

            return;
        }

        if (_hitstopRemaining > 0.0f)
        {
            _hitstopRemaining = MathF.Max(0.0f, _hitstopRemaining - (float)delta);
            return;
        }

        if (snap.Phase == BattlePhase.ClashPulse)
        {
            // Mode 2 Bullet-Time: hovering or selecting a card slows real-time combat to 0.2x!
            float bulletTimeFactor = snap.Mode == BattleModeKind.RealtimeBlitz &&
                                     (_selectedCard is not null || _hoveredCard is not null)
                ? 0.2f
                : 1.0f;

            _tickAccumulator += delta * _speedMultiplier * bulletTimeFactor;
            int ticksToRun = (int)(_tickAccumulator / FixedTickInterval);
            if (ticksToRun > 0)
            {
                ticksToRun = Math.Min(ticksToRun, 6);
                _tickAccumulator -= ticksToRun * FixedTickInterval;
                _session.Execute(new AdvanceTicksCommand(ticksToRun));
                RefreshAll(resetActors: false);
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || _modalOverlay.Visible)
        {
            return;
        }

        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
        {
            ClearSelection();
        }
        else if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Escape)
            {
                ClearSelection();
            }
            else if (key.Keycode == Key.Space)
            {
                OnClashPressed();
            }
            else if (key.Keycode == Key.M)
            {
                OnToggleCommanderStep();
            }
        }
    }

    private void EnsureUiBuilt()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        SetAnchorsPreset(LayoutPreset.FullRect);

        var rootVBox = new VBoxContainer();
        rootVBox.SetAnchorsPreset(LayoutPreset.FullRect);
        rootVBox.AddThemeConstantOverride("separation", 0);
        AddChild(rootVBox);

        // 1. TOP TACTICAL TELEMETRY BAR (Faction accent hairline + continuous matte obsidian bar)
        _topFactionAccentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        rootVBox.AddChild(_topFactionAccentStrip);

        var topBar = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0, 56)
        };
        _topBarStyle = new StyleBoxFlat
        {
            BgColor = new Color(
                AstralPalette.SurfaceBase.R,
                AstralPalette.SurfaceBase.G,
                AstralPalette.SurfaceBase.B,
                0.96f),
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ContentMarginLeft = 14.0f,
            ContentMarginRight = 14.0f,
            ContentMarginTop = 6.0f,
            ContentMarginBottom = 6.0f
        };
        topBar.AddThemeStyleboxOverride("panel", _topBarStyle);
        rootVBox.AddChild(topBar);

        var topRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        topRow.AddThemeConstantOverride("separation", 12);
        topBar.AddChild(topRow);

        // Crisp 36x36 framed Commander avatar square
        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(36, 36),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _commanderPortraitStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        _commanderPortraitStyle.ContentMarginLeft = 1.0f;
        _commanderPortraitStyle.ContentMarginRight = 1.0f;
        _commanderPortraitStyle.ContentMarginTop = 1.0f;
        _commanderPortraitStyle.ContentMarginBottom = 1.0f;
        portraitFrame.AddThemeStyleboxOverride("panel", _commanderPortraitStyle);
        topRow.AddChild(portraitFrame);

        _commanderAvatar = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        portraitFrame.AddChild(_commanderAvatar);

        // Encounter Title + subtle BOSS/ELITE micro-tag
        var encounterBox = new HBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        encounterBox.AddThemeConstantOverride("separation", 7);
        topRow.AddChild(encounterBox);

        _encounterTierBadge = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            Visible = false
        };
        _encounterTierBadge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(AstralPalette.EnemyAccent, 0.18f, 2));
        encounterBox.AddChild(_encounterTierBadge);

        var tierMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        tierMargin.AddThemeConstantOverride("margin_left", 6);
        tierMargin.AddThemeConstantOverride("margin_right", 6);
        tierMargin.AddThemeConstantOverride("margin_top", 1);
        tierMargin.AddThemeConstantOverride("margin_bottom", 1);
        _encounterTierBadge.AddChild(tierMargin);

        _encounterTierLabel = new Label
        {
            Text = "BOSS",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_encounterTierLabel, 9, AstralPalette.EnemyAccent, bold: true, letterSpacing: 1);
        tierMargin.AddChild(_encounterTierLabel);

        _encounterLabel = new Label
        {
            Text = "Encounter",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_encounterLabel, 14, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        encounterBox.AddChild(_encounterLabel);

        _sectorModBadge = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Stop,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            Visible = false
        };
        _sectorModBadge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(AstralPalette.AccentBrass, 0.14f, 2));
        encounterBox.AddChild(_sectorModBadge);

        var modMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        modMargin.AddThemeConstantOverride("margin_left", 6);
        modMargin.AddThemeConstantOverride("margin_right", 6);
        modMargin.AddThemeConstantOverride("margin_top", 2);
        modMargin.AddThemeConstantOverride("margin_bottom", 2);
        _sectorModBadge.AddChild(modMargin);

        _sectorModLabel = new Label
        {
            Text = "",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_sectorModLabel, 9, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        modMargin.AddChild(_sectorModLabel);

        topRow.AddChild(AstralUiKit.CreateVerticalRule(26f));
        topRow.AddChild(AstralUiKit.CreateTelemetryCell("ACT", "1/3", out _actLabel, AstralPalette.TextPrimary, 13));

        _depthCell = AstralUiKit.CreateTelemetryCell("DEPTH", "0", out _depthLabel, AstralPalette.AccentBrass, 13);
        _depthCell.MouseFilter = MouseFilterEnum.Stop;
        _depthCell.Visible = false;
        _depthRule = AstralUiKit.CreateVerticalRule(26f);
        _depthRule.Visible = false;
        topRow.AddChild(_depthRule);
        topRow.AddChild(_depthCell);

        topRow.AddChild(AstralUiKit.CreateVerticalRule(26f));
        topRow.AddChild(AstralUiKit.CreateTelemetryCell("HP", "80/80", out _commanderHpLabel, AstralPalette.HpGreen, 13));

        topRow.AddChild(AstralUiKit.CreateVerticalRule(26f));
        topRow.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", "80", out _salvageLabel, AstralPalette.AccentBrass, 13));

        topRow.AddChild(AstralUiKit.CreateVerticalRule(26f));

        // WAVE telemetry cell (eyebrow + mono count + next wave suffix)
        var waveCol = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        waveCol.AddThemeConstantOverride("separation", 1);
        topRow.AddChild(waveCol);

        var waveEyebrow = new Label { Text = "WAVE", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(waveEyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        waveCol.AddChild(waveEyebrow);

        var waveRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        waveRow.AddThemeConstantOverride("separation", 0);
        waveCol.AddChild(waveRow);

        _waveLabel = new Label { Text = "1/1", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(_waveLabel, 13, AstralPalette.TextPrimary, bold: true);
        waveRow.AddChild(_waveLabel);

        _waveSuffixLabel = new Label { Text = " · FINAL", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(_waveSuffixLabel, 11, AstralPalette.TextDim, bold: false);
        waveRow.AddChild(_waveSuffixLabel);

        topRow.AddChild(AstralUiKit.CreateVerticalRule(26f));
        topRow.AddChild(AstralUiKit.CreateTelemetryCell("PHASE", "COMMAND · P1", out _phaseLabel, AstralPalette.PlayerAccent, 13));

        // Conditional Tactical Resource Pills (Stars for Forge / Polarity & Conduit for Eclipse)
        _tacticalResourceRule = AstralUiKit.CreateVerticalRule(26f);
        _tacticalResourceRule.Visible = false;
        topRow.AddChild(_tacticalResourceRule);

        _tacticalResourceRow = new HBoxContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            Visible = false
        };
        _tacticalResourceRow.AddThemeConstantOverride("separation", 6);
        topRow.AddChild(_tacticalResourceRow);

        _starsPill = CreateClickableResourcePill(
            "★ 0 STARS",
            AstralPalette.ForgeMoltenGold,
            "stars",
            out _starsLabel);
        _starsPill.Visible = false;
        _tacticalResourceRow.AddChild(_starsPill);

        _polarityPill = CreateClickableResourcePill(
            "☀ SOLAR · CONDUIT +0",
            AstralPalette.SolarAmber,
            "polarity",
            out _polarityLabel);
        _polarityPill.Visible = false;
        _tacticalResourceRow.AddChild(_polarityPill);

        // Relic Strip (horizontally scrollable spacer)
        var relicScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = MouseFilterEnum.Pass
        };
        topRow.AddChild(relicScroll);

        _relicStrip = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Pass
        };
        _relicStrip.AddThemeConstantOverride("separation", 6);
        relicScroll.AddChild(_relicStrip);

        // Uniform Ghost Utility Buttons
        var utilityRow = new HBoxContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        utilityRow.AddThemeConstantOverride("separation", 6);
        topRow.AddChild(utilityRow);

        _speedButton = AstralUiKit.CreateGhostButton("1x", minHeight: 32f, fontSize: 11);
        _speedButton.Pressed += OnToggleSpeed;
        utilityRow.AddChild(_speedButton);

        _modeButton = AstralUiKit.CreateGhostButton("MODE: TACTICAL", minHeight: 32f, fontSize: 11);
        _modeButton.Pressed += OnToggleMode;
        utilityRow.AddChild(_modeButton);

        _deckButton = AstralUiKit.CreateGhostButton("DECK", minHeight: 32f, fontSize: 11);
        _deckButton.Pressed += () =>
        {
            _sfx?.PlayUiClick();
            ViewDeckRequested?.Invoke();
        };
        utilityRow.AddChild(_deckButton);

        _muteButton = AstralUiKit.CreateGhostButton("SFX ON", minHeight: 32f, fontSize: 11);
        _muteButton.TooltipText = "Toggle combat and UI sound effects";
        _muteButton.Pressed += OnToggleMute;
        utilityRow.AddChild(_muteButton);

        Button menuBtn = AstralUiKit.CreateGhostButton("MENU", minHeight: 32f, fontSize: 11);
        menuBtn.Pressed += () =>
        {
            _sfx?.PlayUiClick();
            SaveAndMenuRequested?.Invoke();
        };
        utilityRow.AddChild(menuBtn);

        // 2. MIDDLE ARENA (Left Trait Synergy Drawer + 2.5D Tilted 3D Hex Board + Docked Unit Inspector / Log)
        var midRow = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        midRow.AddThemeConstantOverride("separation", 0);
        rootVBox.AddChild(midRow);

        var traitPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(184, 0),
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        var traitBg = new Color(
            AstralPalette.SurfaceBase.R,
            AstralPalette.SurfaceBase.G,
            AstralPalette.SurfaceBase.B,
            0.92f);
        traitPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                traitBg,
                AstralPalette.Hairline,
                cornerRadius: 0,
                borderWidth: 1,
                shadowSize: 8));
        midRow.AddChild(traitPanel);

        var traitMargin = new MarginContainer();
        traitMargin.AddThemeConstantOverride("margin_left", 10);
        traitMargin.AddThemeConstantOverride("margin_right", 10);
        traitMargin.AddThemeConstantOverride("margin_top", 10);
        traitMargin.AddThemeConstantOverride("margin_bottom", 10);
        traitPanel.AddChild(traitMargin);

        var traitDockVBox = new VBoxContainer();
        traitDockVBox.AddThemeConstantOverride("separation", 8);
        traitMargin.AddChild(traitDockVBox);

        var traitHeader = new Label { Text = "SYNERGIES" };
        AstralUiKit.StyleEyebrowLabel(traitHeader, AstralPalette.TextDim, fontSize: 10);
        traitDockVBox.AddChild(traitHeader);

        traitDockVBox.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = MouseFilterEnum.Ignore
        });

        var traitScroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        traitDockVBox.AddChild(traitScroll);

        _traitListBox = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _traitListBox.AddThemeConstantOverride("separation", 5);
        traitScroll.AddChild(_traitListBox);

        _boardView = new HexBoard3DView
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        _boardView.HexClicked += OnHexClicked;
        _boardView.HexHovered += OnHexHovered;
        _boardView.UnitPickupChanged += OnUnitPickupChanged;
        _boardView.UnitRepositionRequested += OnUnitRepositionRequested;
        _boardView.HitstopRequested += TriggerHitstop;
        midRow.AddChild(_boardView);

        var rightDock = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(308, 0),
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rightDock.AddThemeConstantOverride("separation", 4);
        midRow.AddChild(rightDock);

        _inspectorPanel = new UnitInspectorPanel
        {
            CustomMinimumSize = new Vector2(304, 0),
            SizeFlagsVertical = SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.35f
        };
        rightDock.AddChild(_inspectorPanel);

        _combatLogPanel = new CombatLogPanel
        {
            CustomMinimumSize = new Vector2(304, 170),
            SizeFlagsVertical = SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1.0f
        };
        rightDock.AddChild(_combatLogPanel);

        // 3. BOTTOM COMMAND DOCK (Matte obsidian dock with crisp 1px top hairline)
        var bottomPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0, 232)
        };
        var bottomStyle = new StyleBoxFlat
        {
            BgColor = new Color(
                AstralPalette.SurfaceBase.R,
                AstralPalette.SurfaceBase.G,
                AstralPalette.SurfaceBase.B,
                0.96f),
            BorderColor = AstralPalette.Hairline,
            BorderWidthTop = 1
        };
        bottomPanel.AddThemeStyleboxOverride("panel", bottomStyle);
        rootVBox.AddChild(bottomPanel);

        var bottomHBox = new HBoxContainer();
        bottomHBox.AddThemeConstantOverride("separation", 12);
        bottomPanel.AddChild(bottomHBox);

        // Left Command Telemetry: Energy Counter + Compact Mono Pile Readout + Crisp Toast Pill
        var leftMargin = new MarginContainer();
        leftMargin.AddThemeConstantOverride("margin_left", 16);
        leftMargin.AddThemeConstantOverride("margin_top", 14);
        leftMargin.AddThemeConstantOverride("margin_bottom", 14);
        bottomHBox.AddChild(leftMargin);

        var leftCol = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(244, 0)
        };
        leftCol.AddThemeConstantOverride("separation", 10);
        leftMargin.AddChild(leftCol);

        var energyHeaderCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        energyHeaderCol.AddThemeConstantOverride("separation", 2);
        leftCol.AddChild(energyHeaderCol);

        var energyEyebrow = new Label { Text = "ENERGY", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(energyEyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        energyHeaderCol.AddChild(energyEyebrow);

        var energyRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        energyRow.AddThemeConstantOverride("separation", 10);
        energyHeaderCol.AddChild(energyRow);

        _energyLabel = new Label
        {
            Text = "3/6",
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_energyLabel, 20, AstralPalette.AccentBrass, bold: true);
        energyRow.AddChild(_energyLabel);

        _energyMetaLabel = new Label
        {
            Text = string.Empty,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false
        };
        AstralUiKit.StyleMonoLabel(_energyMetaLabel, 10, AstralPalette.TextSecondary, bold: true);
        energyRow.AddChild(_energyMetaLabel);

        leftCol.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = MouseFilterEnum.Ignore
        });

        _pilesReadoutLabel = new Label
        {
            Text = "DRAW 0  ·  DISC 0  ·  FIELD 0  ·  EXILE 0",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_pilesReadoutLabel, 11, AstralPalette.TextSecondary, bold: false);
        leftCol.AddChild(_pilesReadoutLabel);

        // Understated dark matte toast pill
        var toastPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkEnd
        };
        toastPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceInset,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 4));
        leftCol.AddChild(toastPanel);

        var toastMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        toastMargin.AddThemeConstantOverride("margin_left", 10);
        toastMargin.AddThemeConstantOverride("margin_right", 10);
        toastMargin.AddThemeConstantOverride("margin_top", 6);
        toastMargin.AddThemeConstantOverride("margin_bottom", 6);
        toastPanel.AddChild(toastMargin);

        _toastLabel = new Label
        {
            Text = "Select a card & click a hex.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_toastLabel, 11, AstralPalette.TextSecondary);
        toastMargin.AddChild(_toastLabel);

        // Center: Fanned Card Hand
        _handView = new CardHandView
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        _handView.CardClicked += OnCardClicked;
        _handView.CardHovered += OnCardHovered;
        bottomHBox.AddChild(_handView);

        // Right controls: Secondary STEP COMMANDER + Primary Brushed Brass START CLASH
        var rightMargin = new MarginContainer();
        rightMargin.AddThemeConstantOverride("margin_right", 18);
        rightMargin.AddThemeConstantOverride("margin_top", 16);
        rightMargin.AddThemeConstantOverride("margin_bottom", 14);
        bottomHBox.AddChild(rightMargin);

        var rightCol = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(204, 0)
        };
        rightCol.AddThemeConstantOverride("separation", 10);
        rightMargin.AddChild(rightCol);

        _stepButton = AstralUiKit.CreateSecondaryButton("STEP COMMANDER (M)", minHeight: 40f, fontSize: 12);
        _stepButton.CustomMinimumSize = new Vector2(204, 40);
        _stepButton.Pressed += OnToggleCommanderStep;
        rightCol.AddChild(_stepButton);

        _clashButton = AstralUiKit.CreatePrimaryButton("START CLASH", minHeight: 54f, fontSize: 15);
        _clashButton.CustomMinimumSize = new Vector2(204, 54);
        _clashButton.TooltipText = "Engage Clash Pulse [Space]";
        _clashButton.Pressed += OnClashPressed;
        rightCol.AddChild(_clashButton);

        var hintLbl = new Label
        {
            Text = "SPACE: CLASH  ·  RMB/ESC: CANCEL",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(hintLbl, 9, AstralPalette.TextDim, bold: false);
        rightCol.AddChild(hintLbl);

        // 4. NON-BLOCKING TACTICAL BARK & BIG-MOMENT CALLOUT OVERLAYS
        _barkOverlay = new CommanderBarkOverlay();
        AddChild(_barkOverlay);

        BuildMomentCalloutOverlay();

        // 5. BATTLE REWARD & DOSSIER MODAL OVERLAY
        _modalOverlay = new PanelContainer
        {
            Visible = false,
            ZIndex = 100
        };
        _modalOverlay.SetAnchorsPreset(LayoutPreset.Center);
        _modalOverlay.CustomMinimumSize = new Vector2(790, 440);
        _modalOverlay.GrowHorizontal = GrowDirection.Both;
        _modalOverlay.GrowVertical = GrowDirection.Both;

        StyleBoxFlat modalStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceBase,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 22);
        modalStyle.ContentMarginLeft = 1.0f;
        modalStyle.ContentMarginRight = 1.0f;
        modalStyle.ContentMarginTop = 1.0f;
        modalStyle.ContentMarginBottom = 1.0f;
        _modalOverlay.AddThemeStyleboxOverride("panel", modalStyle);
        AddChild(_modalOverlay);

        var modalOuterVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        modalOuterVBox.AddThemeConstantOverride("separation", 0);
        _modalOverlay.AddChild(modalOuterVBox);

        _modalTopStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        modalOuterVBox.AddChild(_modalTopStrip);

        var modalMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        modalMargin.AddThemeConstantOverride("margin_left", 24);
        modalMargin.AddThemeConstantOverride("margin_right", 24);
        modalMargin.AddThemeConstantOverride("margin_top", 20);
        modalMargin.AddThemeConstantOverride("margin_bottom", 20);
        modalOuterVBox.AddChild(modalMargin);

        _modalContent = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        _modalContent.AddThemeConstantOverride("separation", 14);
        modalMargin.AddChild(_modalContent);
    }

    private void RefreshAll(bool resetActors)
    {
        if (_session is null || _runSession is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        RunSnapshot runSnap = _runSession.GetSnapshot();
        IReadOnlyList<IDomainEvent> visualEvents = _session.DrainVisualEvents();

        _boardView.BindSession(_session, snap, resetActors);
        if (visualEvents.Count > 0)
        {
            _boardView.ProcessVisualEvents(visualEvents);
            _combatLogPanel.RecordEvents(snap, visualEvents);
            ProcessCombatJuiceAndSfx(snap, visualEvents);
        }

        if (_selectedCard is not null && !snap.Hand.Any(c => c.InstanceId == _selectedCard.InstanceId))
        {
            _selectedCard = null;
        }

        if (!snap.CommanderStepAvailable)
        {
            _commanderStepMode = false;
        }

        if (_pickedUpUnitId.HasValue &&
            !snap.Units.Any(u => u.Id == _pickedUpUnitId.Value && u.CanReposition))
        {
            _pickedUpUnitId = null;
        }

        _handView.SetHand(snap.Hand, snap.Energy, _selectedCard?.InstanceId, snap.Stars);
        SyncHandAffordability(snap);
        _boardView.SetInteractionState(_selectedCard, _commanderStepMode, _handView.GetSelectedCardScreenOrigin(), _pickedUpUnitId);

        _commanderAvatar.Texture = ArtRegistry.GetUnitPortrait(_runSession.Run.Commander.UnitDefId);
        UpdateActReadout(runSnap.ActNumber, runSnap.TotalActs);
        UpdateDepthBadge(runSnap.BreachDepth);

        EncounterTier tier = _session.Battle.Encounter.Tier;
        if (tier == EncounterTier.Boss)
        {
            _encounterTierBadge.Visible = true;
            _encounterTierBadge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(AstralPalette.EnemyAccent, 0.18f, 2));
            _encounterTierLabel.Text = "BOSS";
            _encounterTierLabel.AddThemeColorOverride("font_color", AstralPalette.EnemyAccent);
        }
        else if (tier == EncounterTier.Elite)
        {
            _encounterTierBadge.Visible = true;
            _encounterTierBadge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(AstralPalette.AccentBrass, 0.16f, 2));
            _encounterTierLabel.Text = "ELITE";
            _encounterTierLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
        }
        else
        {
            _encounterTierBadge.Visible = false;
        }

        _encounterLabel.Text = _session.Battle.Encounter.Name;

        bool hasSectorMod = snap.SectorModifier != SectorModifier.None;
        bool hasThreatScale = snap.EnemyHpBonusPercent > 0 || snap.EnemyDamageBonusPercent > 0;
        if (hasSectorMod || hasThreatScale)
        {
            SectorModifierInfo modInfo = SectorModifierInfo.For(snap.SectorModifier);
            bool isApex = snap.SectorModifier == SectorModifier.Overclocked;
            Color modColor = isApex
                ? AstralPalette.EnemyAccent
                : hasSectorMod
                    ? AstralPalette.AccentBrass
                    : AstralPalette.TextSecondary;

            string threatPart = hasThreatScale ? $"+{snap.EnemyHpBonusPercent}% HP" : string.Empty;
            string badgeText = hasSectorMod
                ? (string.IsNullOrEmpty(threatPart) ? modInfo.ShortTag : $"{modInfo.ShortTag} · {threatPart}")
                : $"THREAT {threatPart}";

            _sectorModBadge.Visible = true;
            _sectorModBadge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(modColor, isApex ? 0.22f : 0.13f, 2));
            _sectorModLabel.Text = badgeText;
            _sectorModLabel.AddThemeColorOverride("font_color", modColor);
            _sectorModBadge.TooltipText = hasSectorMod
                ? $"{modInfo.Title}\n{modInfo.CombatRule}\nBonus: {modInfo.RewardBonus}\nHostile Scaling: +{snap.EnemyHpBonusPercent}% HP, +{snap.EnemyDamageBonusPercent}% ATK"
                : $"Sector Hostile Scaling: +{snap.EnemyHpBonusPercent}% HP, +{snap.EnemyDamageBonusPercent}% ATK";
        }
        else
        {
            _sectorModBadge.Visible = false;
        }

        bool hpHealthy = snap.CommanderHp > snap.CommanderMaxHp * 0.4;
        Color hpColor = hpHealthy ? AstralPalette.HpGreen : AstralPalette.EnemyAccent;
        _commanderHpLabel.Text = $"{snap.CommanderHp}/{snap.CommanderMaxHp}";
        _commanderHpLabel.AddThemeColorOverride("font_color", hpColor);

        _salvageLabel.Text = runSnap.Salvage.ToString();
        int stashCount = runSnap.ItemStash?.Count ?? 0;
        _deckButton.Text = stashCount > 0
            ? $"DECK ({stashCount} GEAR)"
            : $"DECK ({runSnap.Deck.Count})";

        RebuildRelicStrip(runSnap.Relics);
        RebuildTraitTracker(snap.ActiveTraits);

        string phaseText = snap.Mode == BattleModeKind.RealtimeBlitz
            ? $"BLITZ · W{snap.PulseNumber}"
            : snap.Phase == BattlePhase.Command
                ? $"COMMAND · P{snap.PulseNumber + 1}"
                : $"CLASH {snap.PulseNumber} · {snap.PulseTicksRemaining / 20.0f:F1}s";
        Color phaseColor = snap.Mode == BattleModeKind.RealtimeBlitz
            ? AstralPalette.FluxViolet
            : snap.Phase == BattlePhase.Command
                ? AstralPalette.PlayerAccent
                : AstralPalette.AccentBrass;
        _phaseLabel.Text = phaseText;
        _phaseLabel.AddThemeColorOverride("font_color", phaseColor);

        UpdateTacticalResourcePills(snap);
        UpdateWaveReadout(snap);

        _modeButton.Text = snap.Mode == BattleModeKind.TacticalClash ? "MODE: TACTICAL" : "MODE: BLITZ";

        string energyVal = snap.Mode == BattleModeKind.RealtimeBlitz
            ? $"{snap.Energy:F1}"
            : $"{(int)Math.Floor(snap.Energy + 1e-9)}";
        _energyLabel.Text = $"{energyVal}/{snap.MaxEnergy}";
        _energyLabel.AddThemeColorOverride("font_color", snap.Energy > 0.001 ? AstralPalette.AccentBrass : AstralPalette.TextDim);

        List<string> metaParts = [];
        if (snap.BankedEnergy > 0)
        {
            metaParts.Add($"+{snap.BankedEnergy} BANKED");
        }
        if (snap.PreserveUnspentEnergy)
        {
            metaParts.Add("CARRY");
        }
        _energyMetaLabel.Visible = metaParts.Count > 0;
        _energyMetaLabel.Text = string.Join(" · ", metaParts);

        _pilesReadoutLabel.Text = $"DRAW {snap.DrawPileCount}  ·  DISC {snap.DiscardPileCount}  ·  FIELD {snap.DeployedPileCount}  ·  EXILE {snap.FracturedPileCount}";

        bool isCommand = snap.Phase == BattlePhase.Command && snap.Outcome == BattleOutcome.InProgress;
        _clashButton.Disabled = !isCommand;
        _clashButton.Text = snap.Mode == BattleModeKind.RealtimeBlitz ? "BLITZ LIVE" : "START CLASH";

        _stepButton.Disabled = !snap.CommanderStepAvailable;
        _stepButton.Text = _commanderStepMode ? "PICK ADJACENT HEX" : "STEP COMMANDER (M)";
        AstralUiKit.ApplySegmentedState(_stepButton, _commanderStepMode, AstralPalette.AccentBrass);
    }

    private void UpdateWaveReadout(BattleSnapshot snap)
    {
        _waveLabel.Text = $"{snap.CurrentWave}/{snap.TotalWaves}";
        if (snap.NextWavePulse.HasValue)
        {
            _waveSuffixLabel.Text = $" · P{snap.NextWavePulse} (+{snap.NextWaveCount})";
            _waveSuffixLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
        }
        else
        {
            _waveSuffixLabel.Text = " · FINAL";
            _waveSuffixLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
        }
    }

    private void RebuildTraitTracker(IReadOnlyList<TraitSynergySnapshot>? traits)
    {
        foreach (Node child in _traitListBox.GetChildren())
        {
            _traitListBox.RemoveChild(child);
            child.QueueFree();
        }

        if (traits is null || traits.Count == 0)
        {
            var hint = new Label
            {
                Text = "Deploy allies to activate 2/4 trait synergies.",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleBodyLabel(hint, 11, AstralPalette.TextDim);
            _traitListBox.AddChild(hint);
            return;
        }

        for (int i = 0; i < traits.Count; i++)
        {
            TraitSynergySnapshot trait = traits[i];
            bool isActive = trait.ActiveTier >= 1;
            bool isTier2 = trait.ActiveTier >= 2;

            Color bgColor = isActive ? AstralPalette.SurfaceElevated : new Color(AstralPalette.SurfaceInset.R, AstralPalette.SurfaceInset.G, AstralPalette.SurfaceInset.B, 0.72f);
            Color borderColor = isTier2 ? AstralPalette.AccentBrass : isActive ? AstralPalette.HairlineStrong : AstralPalette.Hairline;
            Color nameColor = isActive ? AstralPalette.TextPrimary : AstralPalette.TextDim;
            Color countColor = isActive ? AstralPalette.AccentBrass : AstralPalette.TextDim;

            StyleBoxFlat rowStyle = AstralUiKit.MakeTacticalPanel(
                bgColor,
                borderColor,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: 0);
            if (isActive)
            {
                Color traitAccent = AstralPalette.ForTrait(trait.Trait);
                rowStyle.BorderWidthLeft = 2;
                rowStyle.BorderColor = traitAccent;
                countColor = traitAccent;
            }

            StyleBoxFlat hoverStyle = (StyleBoxFlat)rowStyle.Duplicate();
            hoverStyle.BgColor = AstralPalette.SurfaceHover;
            hoverStyle.BorderColor = isActive ? AstralPalette.AccentBrassBright : AstralPalette.HairlineStrong;

            string glossaryId = $"trait_{trait.Trait.ToString().ToLowerInvariant()}";
            string tooltip = string.IsNullOrWhiteSpace(trait.ActiveBonusSummary)
                ? "Click to open Trait & Keyword Codex"
                : $"{trait.ActiveBonusSummary}\n\nClick to open Trait & Keyword Codex";

            var rowPanel = new PanelContainer
            {
                MouseFilter = MouseFilterEnum.Stop,
                MouseDefaultCursorShape = CursorShape.PointingHand,
                TooltipText = tooltip
            };
            rowPanel.AddThemeStyleboxOverride("panel", rowStyle);
            rowPanel.MouseEntered += () => rowPanel.AddThemeStyleboxOverride("panel", hoverStyle);
            rowPanel.MouseExited += () => rowPanel.AddThemeStyleboxOverride("panel", rowStyle);
            rowPanel.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
                {
                    _sfx?.PlayUiClick();
                    GlossaryHub.Open(glossaryId);
                    rowPanel.AcceptEvent();
                }
            };
            _traitListBox.AddChild(rowPanel);

            var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
            margin.AddThemeConstantOverride("margin_left", 8);
            margin.AddThemeConstantOverride("margin_right", 8);
            margin.AddThemeConstantOverride("margin_top", 5);
            margin.AddThemeConstantOverride("margin_bottom", 5);
            rowPanel.AddChild(margin);

            var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 6);
            margin.AddChild(row);

            var nameLbl = new Label
            {
                Text = trait.Trait.ToString().ToUpperInvariant(),
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(nameLbl, 10, nameColor, bold: isActive, letterSpacing: 1);
            row.AddChild(nameLbl);

            var countLbl = new Label
            {
                Text = $"({trait.UniqueUnitCount}/{trait.NextThreshold})",
                HorizontalAlignment = HorizontalAlignment.Right,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(countLbl, 11, countColor, bold: isActive);
            row.AddChild(countLbl);
        }
    }

    private PanelContainer CreateClickableResourcePill(
        string initialText,
        Color accent,
        string glossaryId,
        out Label valueLabel)
    {
        var pill = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Stop,
            MouseDefaultCursorShape = CursorShape.PointingHand,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        pill.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, 0.20f, 2));
        pill.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
            {
                _sfx?.PlayUiClick();
                GlossaryHub.Open(glossaryId);
                pill.AcceptEvent();
            }
        };

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        pill.AddChild(margin);

        valueLabel = new Label
        {
            Text = initialText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(valueLabel, 11, accent, bold: true, letterSpacing: 1);
        margin.AddChild(valueLabel);

        return pill;
    }

    private void UpdateTacticalResourcePills(BattleSnapshot snap)
    {
        bool hasForgeTrait = HasPlayerTrait(snap, UnitTrait.Forge);
        bool handUsesStars = false;
        for (int i = 0; i < snap.Hand.Count; i++)
        {
            CardSnapshot card = snap.Hand[i];
            if (card.StarCost > 0 || card.StarsGranted > 0)
            {
                handUsesStars = true;
                break;
            }
        }

        bool showStars = snap.Stars > 0 || handUsesStars || hasForgeTrait;
        _starsPill.Visible = showStars;
        if (showStars)
        {
            _starsLabel.Text = $"★ {snap.Stars} STARS";
            _starsLabel.AddThemeColorOverride("font_color", AstralPalette.ForgeMoltenGold);
            _starsPill.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(AstralPalette.ForgeMoltenGold, 0.20f, 2));
            _starsPill.TooltipText =
                $"Persistent Stars: {snap.Stars}\nCarry across Clash Pulses to pay Star costs and fuel Starforged Ascensions.\n\nClick to open Codex.";
        }

        bool hasEclipseTrait = HasPlayerTrait(snap, UnitTrait.Eclipse);
        bool showPolarity = snap.Conduit > 0 || hasEclipseTrait;
        _polarityPill.Visible = showPolarity;
        if (showPolarity)
        {
            bool isSolar = snap.Polarity == BattlePolarity.Solar;
            Color polColor = isSolar ? AstralPalette.SolarAmber : AstralPalette.UmbralViolet;
            _polarityPill.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(polColor, 0.20f, 2));
            _polarityLabel.Text = isSolar
                ? $"☀ SOLAR · CONDUIT +{snap.Conduit}"
                : $"☾ UMBRAL · CONDUIT +{snap.Conduit}";
            _polarityLabel.AddThemeColorOverride("font_color", polColor);
            _polarityPill.TooltipText = isSolar
                ? $"Polarity: SOLAR · Conduit +{snap.Conduit}\nRadiant offensive alignment empowering Plasma Burn and Solar abilities.\n\nClick to open Codex."
                : $"Polarity: UMBRAL · Conduit +{snap.Conduit}\nTwilight defensive alignment empowering Shields and Umbral abilities.\n\nClick to open Codex.";
        }

        bool anyVisible = showStars || showPolarity;
        _tacticalResourceRule.Visible = anyVisible;
        _tacticalResourceRow.Visible = anyVisible;
    }

    private static bool HasPlayerTrait(BattleSnapshot snap, UnitTrait trait)
    {
        if (snap.ActiveTraits is not null)
        {
            for (int i = 0; i < snap.ActiveTraits.Count; i++)
            {
                if (snap.ActiveTraits[i].Trait == trait && snap.ActiveTraits[i].UniqueUnitCount > 0)
                {
                    return true;
                }
            }
        }

        for (int i = 0; i < snap.Units.Count; i++)
        {
            UnitSnapshot u = snap.Units[i];
            if (u.Faction == Faction.Player && u.Traits is not null && u.Traits.Contains(trait))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasEnoughEnergy(CardSnapshot card, double currentEnergy) =>
        card.IsXCost
            ? (int)Math.Floor(currentEnergy + 1e-9) + card.UpgradeLevel > 0
            : currentEnergy + 1e-9 >= card.EffectiveCost;

    private static bool IsCardAffordable(CardSnapshot card, double currentEnergy, int currentStars) =>
        HasEnoughEnergy(card, currentEnergy) && currentStars >= card.StarCost;

    private void SyncHandAffordability(BattleSnapshot snap)
    {
        foreach (Node child in _handView.GetChildren())
        {
            if (child is CardWidget widget && widget.Card is not null)
            {
                bool hasEnergy = HasEnoughEnergy(widget.Card, snap.Energy);
                bool hasStars = snap.Stars >= widget.Card.StarCost;
                widget.SetAffordability(hasEnergy, hasStars);
            }
        }
    }

    private void RebuildRelicStrip(IReadOnlyList<RelicDefinition> relics)
    {
        foreach (Node child in _relicStrip.GetChildren())
        {
            child.QueueFree();
        }

        foreach (RelicDefinition relic in relics)
        {
            PanelContainer badge = AstralUiKit.CreateBadge(
                relic.Name,
                AstralPalette.AccentBrass,
                fontSize: 9,
                tooltip: $"{relic.Name}\n{relic.Description}");
            _relicStrip.AddChild(badge);
        }
    }

    private void ProcessCombatJuiceAndSfx(BattleSnapshot snap, IReadOnlyList<IDomainEvent> events)
    {
        bool hasCrit = false;
        bool hasShieldBreak = false;
        bool hasDeath = false;
        bool hasHeroDeploy = false;
        bool hasEnemyWave = false;
        bool hasStatusProc = false;
        bool hasPromote = false;
        bool hasCast = false;
        bool hasShieldGain = false;
        bool hasAttack = false;
        bool hasDamage = false;

        int maxPromotedTier = 0;
        BattlePolarity? shiftedPolarity = null;
        bool hasBigPlayerHit = false;
        bool hasCommanderDamaged = false;
        UnitDefId? arrivedBossDefId = null;
        string? arrivedBossName = null;

        foreach (IDomainEvent ev in events)
        {
            switch (ev)
            {
                case PulseStartedEvent:
                    _pulseEnemyKills = 0;
                    _lastKillStreakCalloutTier = 0;
                    break;

                case AttackExecutedEvent atk:
                    if (atk.IsCritical)
                    {
                        hasCrit = true;
                        if (IsPlayerUnit(snap, atk.AttackerId))
                        {
                            hasBigPlayerHit = true;
                        }
                    }
                    else
                    {
                        hasAttack = true;
                    }
                    break;

                case DamageDealtEvent dmg:
                    if (dmg.ShieldAbsorbed > 0 && IsTargetShieldDepleted(snap, dmg.TargetId))
                    {
                        hasShieldBreak = true;
                    }
                    else
                    {
                        hasDamage = true;
                    }

                    if (dmg.FinalAmount >= 24 && dmg.SourceId.HasValue && IsPlayerUnit(snap, dmg.SourceId.Value))
                    {
                        hasBigPlayerHit = true;
                    }
                    break;

                case UnitDiedEvent died:
                    hasDeath = true;
                    if (died.Faction == Faction.Enemy)
                    {
                        _pulseEnemyKills++;
                    }
                    break;

                case UnitDeployedEvent dep:
                    if (dep.Faction == Faction.Player &&
                        _catalog.Units.TryGetValue(dep.UnitDefId, out UnitDefinition? unitDef) &&
                        unitDef.IsLegendaryHero)
                    {
                        hasHeroDeploy = true;
                        ShowToast($"HERO DEPLOYED: {unitDef.Name}");
                    }
                    else if (dep.Faction == Faction.Enemy && dep.Tick > 0)
                    {
                        hasEnemyWave = true;
                        if (_catalog.Units.TryGetValue(dep.UnitDefId, out UnitDefinition? enemyDef) &&
                            enemyDef.UnitClass == UnitClass.Boss)
                        {
                            arrivedBossDefId = dep.UnitDefId;
                            arrivedBossName = enemyDef.Name;
                        }
                    }
                    break;

                case StatusAppliedEvent st when st.TriggeredFreeze || st.StacksAdded >= 3:
                    hasStatusProc = true;
                    break;

                case UnitPromotedEvent promo:
                    hasPromote = true;
                    if (promo.NewTier > maxPromotedTier)
                    {
                        maxPromotedTier = promo.NewTier;
                    }
                    break;

                case PolarityShiftedEvent pol:
                    shiftedPolarity = pol.NewPolarity;
                    break;

                case CommanderDamagedEvent cmdDmg when cmdDmg.HpDamage > 0:
                    hasCommanderDamaged = true;
                    break;

                case AbilityCastEvent:
                    hasCast = true;
                    break;

                case ShieldGainedEvent:
                    hasShieldGain = true;
                    break;
            }
        }

        // Dramatic center-screen callouts (prioritized so overlapping events stay crisp)
        bool triggeredKillStreak = false;
        string? killStreakHeadline = null;
        Color killStreakAccent = AstralPalette.KineticCrimson;
        if (_pulseEnemyKills >= 4 && _lastKillStreakCalloutTier < 4)
        {
            _lastKillStreakCalloutTier = 4;
            triggeredKillStreak = true;
            killStreakHeadline = "QUAD BREAK!";
            killStreakAccent = AstralPalette.AccentBrassBright;
            _boardView.TriggerCameraPunch(0.55f);
        }
        else if (_pulseEnemyKills >= 3 && _lastKillStreakCalloutTier < 3)
        {
            _lastKillStreakCalloutTier = 3;
            triggeredKillStreak = true;
            killStreakHeadline = "3× KILL STREAK!";
            killStreakAccent = AstralPalette.KineticCrimson;
            _boardView.TriggerCameraPunch(0.40f);
        }

        if (arrivedBossDefId.HasValue)
        {
            ShowMomentCallout("BOSS CONTACT", AstralPalette.EnemyAccent);
            _barkOverlay.ShowBossEntranceTaunt(arrivedBossDefId.Value, arrivedBossName, delaySeconds: 0.25f);
        }
        else if (maxPromotedTier >= 3)
        {
            ShowMomentCallout("★★★ APEX OVERDRIVE", AstralPalette.TierApexGold);
        }
        else if (maxPromotedTier == 2)
        {
            ShowMomentCallout("★★ VETERAN ASCENSION", AstralPalette.ForgeMoltenGold);
        }
        else if (triggeredKillStreak && killStreakHeadline is not null)
        {
            ShowMomentCallout(killStreakHeadline, killStreakAccent);
        }
        else if (shiftedPolarity.HasValue)
        {
            if (shiftedPolarity.Value == BattlePolarity.Solar)
            {
                ShowMomentCallout("☀ SOLAR PHASE", AstralPalette.SolarAmber);
            }
            else
            {
                ShowMomentCallout("☾ UMBRAL PHASE", AstralPalette.UmbralViolet);
            }
        }

        // Commander personality barks (cooldown-gated by CommanderBarkOverlay)
        if (_runSession is not null)
        {
            CommanderDefinition commander = _runSession.Run.Commander;
            if (hasCommanderDamaged)
            {
                _barkOverlay.TryTriggerCommanderBark(
                    commander.UnitDefId,
                    commander.FactionTag,
                    CommanderBarkOverlay.BarkTrigger.CommanderDamaged);
            }
            else if (hasPromote)
            {
                _barkOverlay.TryTriggerCommanderBark(
                    commander.UnitDefId,
                    commander.FactionTag,
                    CommanderBarkOverlay.BarkTrigger.UnitPromoted);
            }
            else if (hasBigPlayerHit)
            {
                _barkOverlay.TryTriggerCommanderBark(
                    commander.UnitDefId,
                    commander.FactionTag,
                    CommanderBarkOverlay.BarkTrigger.BigHit);
            }
        }

        if (_sfx is null)
        {
            return;
        }

        // High-impact priority cues (throttled to 1 per cue category per batch)
        if (hasHeroDeploy)
        {
            _sfx.PlayHeroDeploy();
        }

        if (hasEnemyWave)
        {
            _sfx.PlayWaveHorn();
        }

        if (hasPromote)
        {
            _sfx.PlayPromote();
        }

        if (hasDeath)
        {
            _sfx.PlayUnitDeath();
        }

        if (hasShieldBreak)
        {
            _sfx.PlayShieldBreak();
        }

        if (hasCrit)
        {
            _sfx.PlayCriticalHit();
        }
        else if (hasAttack)
        {
            _sfx.PlayAttack();
        }

        if (hasDamage && !hasCrit && !hasShieldBreak)
        {
            _sfx.PlayDamage();
        }

        if (hasStatusProc)
        {
            _sfx.PlayStatusProc();
        }

        if (hasCast)
        {
            _sfx.PlayAbilityCast();
        }

        if (hasShieldGain && !hasShieldBreak)
        {
            _sfx.PlayShield();
        }
    }

    private static bool IsTargetShieldDepleted(BattleSnapshot snap, UnitId targetId)
    {
        for (int i = 0; i < snap.Units.Count; i++)
        {
            if (snap.Units[i].Id == targetId)
            {
                return snap.Units[i].Shield == 0;
            }
        }

        return true;
    }

    private void OnCardClicked(CardSnapshot card)
    {
        if (_session is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        if (snap.Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        if (snap.Mode == BattleModeKind.TacticalClash && snap.Phase != BattlePhase.Command)
        {
            ShowToast("Wait for the Clash Pulse to pause before playing cards.");
            return;
        }

        if (!IsCardAffordable(card, snap.Energy, snap.Stars))
        {
            if (!HasEnoughEnergy(card, snap.Energy))
            {
                ShowToast(card.IsXCost
                    ? $"Need at least 1 Energy to cast {card.Name}."
                    : $"Need {card.EffectiveCost} Energy for {card.Name}.");
            }
            else
            {
                ShowToast($"Need ★{card.StarCost} Stars for {card.Name} (have ★{snap.Stars}).");
            }

            return;
        }

        // Clicking an already-selected non-targeted card (TargetRule.None) immediately casts it!
        if (_selectedCard?.InstanceId == card.InstanceId && card.TargetRule == CardTargetRule.None)
        {
            PlaySelectedCardOnHex(null);
            return;
        }

        _sfx?.PlayCardSelect();
        _commanderStepMode = false;
        _pickedUpUnitId = null;
        _selectedCard = _selectedCard?.InstanceId == card.InstanceId ? null : card;
        _handView.SetHand(snap.Hand, snap.Energy, _selectedCard?.InstanceId, snap.Stars);
        SyncHandAffordability(snap);
        _boardView.SetInteractionState(_selectedCard, _commanderStepMode, _handView.GetSelectedCardScreenOrigin(), _pickedUpUnitId);

        if (_selectedCard is not null)
        {
            _inspectorPanel.ShowCard(_selectedCard);
            ShowToast(_selectedCard.TargetRule == CardTargetRule.None
                ? $"Click any hex (or click {_selectedCard.Name} again) to cast."
                : $"Select target hex for {_selectedCard.Name}.");
        }
    }

    private void OnCardHovered(CardSnapshot? card)
    {
        _hoveredCard = card;
        if (card is not null)
        {
            _inspectorPanel.ShowCard(card);
        }
    }

    private void OnHexHovered(HexCoord? hex)
    {
        if (!hex.HasValue || _session is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        UnitSnapshot? unit = snap.Units.FirstOrDefault(u => u.Position == hex.Value);
        if (unit is not null)
        {
            _inspectorPanel.ShowUnit(unit, _catalog.GetUnit(unit.DefId));
        }
    }

    private void OnHexClicked(HexCoord hex)
    {
        if (_session is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        if (snap.Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        if (_pickedUpUnitId.HasValue)
        {
            UnitSnapshot? pickedUnit = snap.Units.FirstOrDefault(u => u.Id == _pickedUpUnitId.Value);
            if (pickedUnit is null || pickedUnit.Position == hex)
            {
                ClearSelection();
                ShowToast("Placement unchanged.");
                return;
            }

            OnUnitRepositionRequested(_pickedUpUnitId.Value, hex);
            return;
        }

        if (_commanderStepMode)
        {
            CommandResult moveRes = _session.Execute(new MoveCommanderCommand(hex));
            ShowToast(moveRes.Succeeded ? "Commander repositioned." : (moveRes.Error ?? "Invalid Commander step."));
            if (moveRes.Succeeded)
            {
                _sfx?.PlayDeploy();
                _commanderStepMode = false;
                RefreshAll(resetActors: false);
            }
            return;
        }

        if (_selectedCard is not null)
        {
            PlaySelectedCardOnHex(_selectedCard.TargetRule == CardTargetRule.None ? null : hex);
            return;
        }

        UnitSnapshot? clickedUnit = snap.Units.FirstOrDefault(u => u.Position == hex);
        if (clickedUnit is not null && clickedUnit.CanReposition)
        {
            _sfx?.PlayCardSelect();
            _pickedUpUnitId = clickedUnit.Id;
            _inspectorPanel.ShowUnit(clickedUnit, _catalog.GetUnit(clickedUnit.DefId));
            _boardView.SetInteractionState(_selectedCard, _commanderStepMode, _handView.GetSelectedCardScreenOrigin(), _pickedUpUnitId);
            ShowToast($"Picked up {clickedUnit.Name} — click a highlighted hex to move or swap (Right-click / ESC to cancel).");
            return;
        }

        if (clickedUnit is not null && clickedUnit.UnitClass == UnitClass.Commander && snap.CommanderStepAvailable)
        {
            OnToggleCommanderStep();
        }
    }

    private void OnUnitPickupChanged(UnitId? unitId)
    {
        _pickedUpUnitId = unitId;
        if (unitId.HasValue && _session is not null)
        {
            _sfx?.PlayCardSelect();
            BattleSnapshot snap = _session.GetSnapshot();
            UnitSnapshot? unit = snap.Units.FirstOrDefault(u => u.Id == unitId.Value);
            if (unit is not null)
            {
                _inspectorPanel.ShowUnit(unit, _catalog.GetUnit(unit.DefId));
                ShowToast($"Moving {unit.Name} — drop on any highlighted deploy hex or swap with another placed unit.");
            }
        }
    }

    private void OnUnitRepositionRequested(UnitId unitId, HexCoord destination)
    {
        if (_session is null)
        {
            return;
        }

        CommandResult moveRes = _session.Execute(new RepositionUnitCommand(unitId, destination));
        if (moveRes.Succeeded)
        {
            _sfx?.PlayDeploy();
            _pickedUpUnitId = null;
            ShowToast("Unit repositioned.");
            RefreshAll(resetActors: false);
        }
        else
        {
            _pickedUpUnitId = null;
            ShowToast(moveRes.Error ?? "Cannot move unit to that hex.");
            RefreshAll(resetActors: false);
        }
    }

    private void PlaySelectedCardOnHex(HexCoord? targetHex)
    {
        if (_session is null || _selectedCard is null)
        {
            return;
        }

        string cardName = _selectedCard.Name;
        CardType cardType = _selectedCard.CardType;
        bool isHeroCard = _selectedCard.IsLegendaryHero;
        CommandResult playRes = _session.Execute(new PlayCardCommand(_selectedCard.InstanceId, targetHex));
        if (playRes.Succeeded)
        {
            if (playRes.WasPromotion)
            {
                _sfx?.PlayPromote();
                ShowToast($"{cardName} PROMOTED!");
            }
            else
            {
                if (cardType is CardType.Unit or CardType.Banner)
                {
                    if (!isHeroCard)
                    {
                        _sfx?.PlayDeploy();
                    }
                }
                else
                {
                    _sfx?.PlayAbilityCast();
                }

                ShowToast($"Played {cardName}.");
            }

            _selectedCard = null;
            RefreshAll(resetActors: false);
        }
        else
        {
            ShowToast(playRes.Error ?? "Cannot play card there.");
        }
    }

    private void OnToggleCommanderStep()
    {
        if (_session is null)
        {
            return;
        }

        BattleSnapshot snap = _session.GetSnapshot();
        if (!snap.CommanderStepAvailable)
        {
            return;
        }

        _sfx?.PlayUiClick();
        _selectedCard = null;
        _pickedUpUnitId = null;
        _commanderStepMode = !_commanderStepMode;
        RefreshAll(resetActors: false);
        ShowToast(_commanderStepMode ? "Click an adjacent highlighted hex to step Commander." : "Commander step cancelled.");
    }

    private void OnClashPressed()
    {
        if (_session is null)
        {
            return;
        }

        _selectedCard = null;
        _commanderStepMode = false;
        _pickedUpUnitId = null;
        _tickAccumulator = 0.0;
        _pulseEnemyKills = 0;
        _lastKillStreakCalloutTier = 0;
        CommandResult res = _session.Execute(new StartClashPulseCommand());
        if (res.Succeeded)
        {
            _sfx?.PlayAbilityCast();
            ShowToast("CLASH PULSE ENGAGED.");
            RefreshAll(resetActors: false);
        }
    }

    private void OnToggleSpeed()
    {
        _sfx?.PlayUiClick();
        _speedMultiplier = _speedMultiplier < 1.5f ? 2.0f : 1.0f;
        _speedButton.Text = $"{_speedMultiplier:F0}x";
    }

    private void OnToggleMode()
    {
        if (_runSession is null)
        {
            return;
        }

        _sfx?.PlayUiClick();
        BattleModeKind nextMode = _runSession.Run.Mode == BattleModeKind.TacticalClash
            ? BattleModeKind.RealtimeBlitz
            : BattleModeKind.TacticalClash;
        _runSession.SetMode(nextMode);
        BindRunBattle(_runSession, _catalog, _sfx);
    }

    private void OnToggleMute()
    {
        if (_sfx is null)
        {
            return;
        }

        _sfx.Muted = !_sfx.Muted;
        SyncMuteButtonVisuals();
        if (!_sfx.Muted)
        {
            _sfx.PlayUiClick();
        }
    }

    private void SyncMuteButtonVisuals()
    {
        if (_muteButton is null)
        {
            return;
        }

        bool muted = _sfx?.Muted == true;
        _muteButton.Text = muted ? "SFX OFF" : "SFX ON";
        _muteButton.AddThemeColorOverride(
            "font_color",
            muted ? AstralPalette.EnemyAccent : AstralPalette.TextSecondary);
    }

    private void ClearSelection()
    {
        _selectedCard = null;
        _commanderStepMode = false;
        _pickedUpUnitId = null;
        if (_session is not null)
        {
            RefreshAll(resetActors: false);
        }
    }

    public void RefreshHeroCosmetics(MetaProfile metaProfile)
    {
        _metaProfile = metaProfile ?? MetaProfile.Empty;
        if (_runSession is not null && _catalog is not null)
        {
            _boardView.SetPlayerCommanderCosmetics(
                AstralUiKit.ResolveEquippedCosmeticList(_metaProfile, _runSession.Run.Commander.Id, _catalog));
        }
    }

    private void HandleBattleEnded(BattleSnapshot snap)
    {
        if (_runSession is null)
        {
            return;
        }

        var ownedCosmetics = new HashSet<CosmeticDefId>(_metaProfile.SafeUnlockedCosmeticIds);
        _runSession.CompleteActiveBattle(ownedCosmetics);
        _session = null;

        CosmeticDefId? droppedCosmetic = _runSession.Run.PendingReward?.CosmeticReward
            ?? _runSession.Run.PendingActTransition?.CosmeticReward
            ?? _runSession.Run.VictoryCosmeticReward;
        if (droppedCosmetic.HasValue)
        {
            _metaProfile = _metaProfile.UnlockCosmetic(droppedCosmetic.Value);
            CosmeticUnlockedInBattle?.Invoke(droppedCosmetic.Value);
        }

        RunPhase phase = _runSession.Run.Phase;
        if (snap.Outcome == BattleOutcome.Victory)
        {
            CommanderDefinition commander = _runSession.Run.Commander;
            _barkOverlay.TryTriggerCommanderBark(
                commander.UnitDefId,
                commander.FactionTag,
                CommanderBarkOverlay.BarkTrigger.Victory,
                force: true);

            if (phase == RunPhase.Victory)
            {
                _sfx?.PlayActClear();
            }
            else if (phase != RunPhase.ActTransition)
            {
                // ActTransition fanfare is owned by GameApp.SyncCurrentPhaseScreen to avoid double-triggering.
                _sfx?.PlayVictory();
            }
        }
        else
        {
            _sfx?.PlayDefeat();
        }

        if (phase is RunPhase.Victory or RunPhase.Defeat or RunPhase.ActTransition)
        {
            RunEndedRequested?.Invoke();
            return;
        }

        ShowRunRewardModal();
    }

    private void ShowRunRewardModal()
    {
        if (_runSession is null)
        {
            return;
        }

        RunSnapshot runSnap = _runSession.GetSnapshot();
        BattleRewardState? reward = runSnap.PendingReward;
        if (reward is null)
        {
            ReturnToMapRequested?.Invoke();
            return;
        }

        foreach (Node child in _modalContent.GetChildren())
        {
            _modalContent.RemoveChild(child);
            child.QueueFree();
        }

        _modalTopStrip.Color = AstralPalette.AccentBrass;

        var modalHeader = AstralUiKit.CreateSectionHeader("BREACH SPOILS", "SECTOR SECURED — CLAIM REWARDS", AstralPalette.AccentBrass);
        _modalContent.AddChild(modalHeader);

        var sub = new Label
        {
            Text = $"Salvage +{reward.SalvageReward} (Total {runSnap.Salvage})  ·  Commander HP {runSnap.CurrentHp}/{runSnap.MaxHp}  ·  Fractured Champions repaired.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(sub, 11, AstralPalette.TextSecondary, bold: false);
        _modalContent.AddChild(sub);

        _modalContent.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = MouseFilterEnum.Ignore
        });

        bool isDualSpoilChoice = reward.RelicReward.HasValue && reward.ItemReward.HasValue && !reward.AllowBothMajorSpoils;
        bool isApexDualBonus = reward.RelicReward.HasValue && reward.ItemReward.HasValue && reward.AllowBothMajorSpoils;
        bool majorSpoilChosen = reward.RelicClaimed || reward.ItemClaimed;

        if (isApexDualBonus)
        {
            var spoilHeader = new Label
            {
                Text = "APEX ELITE VICTORY — CLAIM BOTH RELIC AND CYBERNETIC GEAR"
            };
            AstralUiKit.StyleEyebrowLabel(spoilHeader, AstralPalette.EnemyAccent, fontSize: 10);
            _modalContent.AddChild(spoilHeader);
        }
        else if (isDualSpoilChoice)
        {
            var spoilHeader = new Label
            {
                Text = majorSpoilChosen
                    ? "ELITE SPOIL CLAIMED"
                    : "ELITE SPOILS — CHOOSE 1: RELIC OR CYBERNETIC GEAR"
            };
            AstralUiKit.StyleEyebrowLabel(spoilHeader, AstralPalette.AccentBrass, fontSize: 10);
            _modalContent.AddChild(spoilHeader);
        }

        // Optional Elite Relic Reward
        if (reward.RelicReward.HasValue)
        {
            bool relicForfeited = isDualSpoilChoice && reward.ItemClaimed && !reward.RelicClaimed;
            bool relicLocked = reward.RelicClaimed || relicForfeited;
            RelicDefinition relicDef = _catalog.GetRelic(reward.RelicReward.Value);

            string relicBtnText = reward.RelicClaimed
                ? "CLAIMED"
                : relicForfeited
                    ? "FORFEITED"
                    : isDualSpoilChoice
                        ? "CHOOSE RELIC"
                        : "CLAIM RELIC";

            PanelContainer relicCard = BuildSpoilChoiceCard(
                eyebrow: "ELITE RELIC",
                rarityText: relicDef.Rarity.ToString().ToUpperInvariant(),
                rarityColor: AstralPalette.AccentBrass,
                title: relicDef.Name,
                description: relicDef.Description,
                buttonText: relicBtnText,
                claimed: reward.RelicClaimed,
                forfeited: relicForfeited,
                locked: relicLocked,
                onClaim: () =>
                {
                    _sfx?.PlayPromote();
                    _runSession.ClaimRewardRelic();
                    ShowRunRewardModal();
                });
            _modalContent.AddChild(relicCard);
        }

        // Optional Cybernetic Gear Loot Reward
        if (reward.ItemReward.HasValue)
        {
            bool gearForfeited = isDualSpoilChoice && reward.RelicClaimed && !reward.ItemClaimed;
            bool gearLocked = reward.ItemClaimed || gearForfeited;
            ItemDefinition? itemDef = _catalog.Items.TryGetValue(reward.ItemReward.Value, out ItemDefinition? foundItem)
                ? foundItem
                : null;
            string itemName = itemDef?.Name ?? reward.ItemReward.Value.Value;
            ItemRarity itemRarity = itemDef?.Rarity ?? ItemRarity.Common;
            string itemDesc = itemDef?.Description ?? "Cybernetic gear module.";
            Color rarityColor = AstralUiKit.ForItemRarity(itemRarity);

            string gearBtnText = reward.ItemClaimed
                ? "CLAIMED"
                : gearForfeited
                    ? "FORFEITED"
                    : isDualSpoilChoice
                        ? "CHOOSE GEAR"
                        : "CLAIM GEAR";

            PanelContainer gearCard = BuildSpoilChoiceCard(
                eyebrow: "CYBERNETIC GEAR",
                rarityText: itemRarity.ToString().ToUpperInvariant(),
                rarityColor: rarityColor,
                title: itemName,
                description: itemDesc,
                buttonText: gearBtnText,
                claimed: reward.ItemClaimed,
                forfeited: gearForfeited,
                locked: gearLocked,
                onClaim: () =>
                {
                    _sfx?.PlayPromote();
                    _runSession.ClaimRewardItem();
                    ShowRunRewardModal();
                });
            _modalContent.AddChild(gearCard);
        }

        if (reward.CosmeticReward.HasValue &&
            _catalog.Cosmetics.TryGetValue(reward.CosmeticReward.Value, out HeroCosmeticDefinition? cosmeticDef))
        {
            _metaProfile = _metaProfile.UnlockCosmetic(cosmeticDef.Id);
            IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> cmdEquipped = _metaProfile.GetEquippedCosmetics(runSnap.CommanderId);
            bool isEquipped = cmdEquipped.TryGetValue(cosmeticDef.Slot, out CosmeticDefId eqId) && eqId == cosmeticDef.Id;

            PanelContainer cosCard = AstralUiKit.BuildCosmeticDropShowcase(
                cosmetic: cosmeticDef,
                isEquipped: isEquipped,
                headerLabel: "BONUS HERO COSMETIC (0 STATS · ADDED ON TOP)",
                onToggleEquip: () =>
                {
                    _sfx?.PlayPromote();
                    CosmeticDefId? nextVal = isEquipped ? null : cosmeticDef.Id;
                    _metaProfile = _metaProfile.EquipCosmetic(runSnap.CommanderId, cosmeticDef.Slot, nextVal);
                    EquipCosmeticRequested?.Invoke(runSnap.CommanderId, cosmeticDef.Slot, nextVal);
                    if (!reward.CosmeticClaimed)
                    {
                        _runSession.ClaimRewardCosmetic();
                    }

                    ShowRunRewardModal();
                });
            _modalContent.AddChild(cosCard);
        }

        // Card Reward Row (1 of 3)
        var cardTitle = new Label
        {
            Text = reward.CardClaimed ? "REQUISITION COMPLETE — CARD ADDED TO DECK" : "REQUISITION — CHOOSE 1 CARD TO ADD TO DECK"
        };
        AstralUiKit.StyleEyebrowLabel(cardTitle, AstralPalette.TextDim, fontSize: 10);
        _modalContent.AddChild(cardTitle);

        var rewardRow = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Pass
        };
        rewardRow.AddThemeConstantOverride("separation", 14);
        _modalContent.AddChild(rewardRow);

        for (int choiceIdx = 0; choiceIdx < reward.CardChoices.Count; choiceIdx++)
        {
            CardDefId choiceId = reward.CardChoices[choiceIdx];
            int dropUpgradeLevel = reward.CardUpgradeLevels is not null && choiceIdx < reward.CardUpgradeLevels.Count
                ? reward.CardUpgradeLevels[choiceIdx]
                : 0;
            CardDefinition def = _catalog.GetCard(choiceId);
            bool isHero = def.Rarity == CardRarity.Heroic;
            bool isUpgradedDrop = dropUpgradeLevel > 0;
            Color typeColor = AstralPalette.ForCardType(def.CardType);
            int displayCost = def.IsXCost ? 0 : Math.Max(0, def.EnergyCost - (isUpgradedDrop ? 1 : 0));
            string costText = def.IsXCost ? "X" : displayCost.ToString();

            var cardPanel = new PanelContainer
            {
                CustomMinimumSize = new Vector2(236, 224),
                MouseFilter = MouseFilterEnum.Pass
            };
            StyleBoxFlat cardNormalStyle = AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8);
            cardNormalStyle.ContentMarginLeft = 1.0f;
            cardNormalStyle.ContentMarginRight = 1.0f;
            cardNormalStyle.ContentMarginTop = 1.0f;
            cardNormalStyle.ContentMarginBottom = 1.0f;
            StyleBoxFlat cardHoverStyle = (StyleBoxFlat)cardNormalStyle.Duplicate();
            cardHoverStyle.BorderColor = AstralPalette.HairlineStrong;
            cardPanel.AddThemeStyleboxOverride("panel", cardNormalStyle);
            cardPanel.MouseEntered += () =>
            {
                if (!reward.CardClaimed)
                {
                    cardPanel.AddThemeStyleboxOverride("panel", cardHoverStyle);
                }
            };
            cardPanel.MouseExited += () => cardPanel.AddThemeStyleboxOverride("panel", cardNormalStyle);
            rewardRow.AddChild(cardPanel);

            var cardOuter = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
            cardOuter.AddThemeConstantOverride("separation", 0);
            cardPanel.AddChild(cardOuter);

            cardOuter.AddChild(AstralUiKit.CreateAccentStrip(typeColor, thickness: 2.0f));

            var cardMargin = new MarginContainer
            {
                MouseFilter = MouseFilterEnum.Pass,
                SizeFlagsVertical = SizeFlags.ExpandFill
            };
            cardMargin.AddThemeConstantOverride("margin_left", 12);
            cardMargin.AddThemeConstantOverride("margin_right", 12);
            cardMargin.AddThemeConstantOverride("margin_top", 10);
            cardMargin.AddThemeConstantOverride("margin_bottom", 10);
            cardOuter.AddChild(cardMargin);

            var cardCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
            cardCol.AddThemeConstantOverride("separation", 6);
            cardMargin.AddChild(cardCol);

            // Cost square + Type + Rarity
            var badgeRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
            badgeRow.AddThemeConstantOverride("separation", 6);
            cardCol.AddChild(badgeRow);

            var costBox = new PanelContainer
            {
                CustomMinimumSize = new Vector2(22, 22),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                MouseFilter = MouseFilterEnum.Ignore
            };
            StyleBoxFlat costBoxStyle = AstralUiKit.MakeTacticalPanel(AstralPalette.AccentBrass, AstralPalette.AccentBrass, 2, 0, 0);
            costBoxStyle.ContentMarginLeft = 2.0f;
            costBoxStyle.ContentMarginRight = 2.0f;
            costBoxStyle.ContentMarginTop = 0.0f;
            costBoxStyle.ContentMarginBottom = 0.0f;
            costBox.AddThemeStyleboxOverride("panel", costBoxStyle);
            badgeRow.AddChild(costBox);

            var costLbl = new Label
            {
                Text = costText,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(costLbl, 12, AstralPalette.TextOnBrass, bold: true);
            costBox.AddChild(costLbl);

            var metaSpacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            badgeRow.AddChild(metaSpacer);

            var typeLbl = new Label
            {
                Text = $"{def.CardType.ToString().ToUpperInvariant()} · {def.Rarity.ToString().ToUpperInvariant()}",
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(
                typeLbl,
                9,
                isHero ? AstralPalette.AccentBrass : typeColor.Lerp(AstralPalette.TextSecondary, 0.35f),
                bold: true,
                letterSpacing: 1);
            badgeRow.AddChild(typeLbl);

            // Optional unit portrait thumbnail inside 1px inset frame
            if (def.DeployUnitDefId.HasValue)
            {
                Texture2D? portrait = ArtRegistry.GetUnitPortrait(def.DeployUnitDefId.Value);
                if (portrait is not null)
                {
                    var pFrame = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
                    StyleBoxFlat pStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2);
                    pStyle.ContentMarginLeft = 1.0f;
                    pStyle.ContentMarginRight = 1.0f;
                    pStyle.ContentMarginTop = 1.0f;
                    pStyle.ContentMarginBottom = 1.0f;
                    pFrame.AddThemeStyleboxOverride("panel", pStyle);
                    cardCol.AddChild(pFrame);

                    pFrame.AddChild(new TextureRect
                    {
                        Texture = portrait,
                        CustomMinimumSize = new Vector2(0, 54),
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                        MouseFilter = MouseFilterEnum.Ignore
                    });
                }
            }

            // Card Name
            var cardNameLbl = new Label
            {
                Text = isUpgradedDrop ? $"{def.Name} +1" : def.Name,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleDisplayLabel(
                cardNameLbl,
                14,
                isUpgradedDrop ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary,
                bold: isUpgradedDrop,
                letterSpacing: 0);
            cardCol.AddChild(cardNameLbl);

            // Clickable glossary description
            var cardDescRich = new GlossaryRichText
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                SizeFlagsVertical = SizeFlags.ExpandFill
            };
            cardDescRich.SetGlossaryText(def.Description, 11, AstralPalette.TextSecondary);
            cardCol.AddChild(cardDescRich);

            Button pickBtn = reward.CardClaimed
                ? AstralUiKit.CreateSecondaryButton("DRAFTED", minHeight: 34f, fontSize: 11)
                : AstralUiKit.CreatePrimaryButton("ADD TO DECK", minHeight: 34f, fontSize: 12);
            pickBtn.Disabled = reward.CardClaimed;
            CardDefId picked = choiceId;
            pickBtn.Pressed += () =>
            {
                _sfx?.PlayPurchase();
                _runSession.ClaimRewardCard(picked);
                bool majorSpoilsDone = isDualSpoilChoice
                    ? (reward.RelicClaimed || reward.ItemClaimed)
                    : ((!reward.RelicReward.HasValue || reward.RelicClaimed) &&
                       (!reward.ItemReward.HasValue || reward.ItemClaimed));
                if (majorSpoilsDone)
                {
                    _runSession.FinishReward();
                    _modalOverlay.Visible = false;
                    ReturnToMapRequested?.Invoke();
                }
                else
                {
                    ShowRunRewardModal();
                }
            };
            cardCol.AddChild(pickBtn);
        }

        Button proceedBtn = reward.CardClaimed
            ? AstralUiKit.CreatePrimaryButton("CONTINUE TO STAR-CHART", minHeight: 42f, fontSize: 13)
            : AstralUiKit.CreateSecondaryButton("SKIP CARD & RETURN TO STAR-CHART", minHeight: 40f, fontSize: 12);
        proceedBtn.CustomMinimumSize = new Vector2(300, 40);
        proceedBtn.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        proceedBtn.Pressed += OnRewardProceedPressed;
        _modalContent.AddChild(proceedBtn);

        _modalOverlay.Visible = true;
    }

    private void OnRewardProceedPressed()
    {
        RunSession runSession = _runSession
            ?? throw new InvalidOperationException("The reward modal is open without a bound run session.");
        _sfx?.PlayUiClick();
        runSession.FinishReward();
        _modalOverlay.Visible = false;
        ReturnToMapRequested?.Invoke();
    }

    private static PanelContainer BuildSpoilChoiceCard(
        string eyebrow,
        string rarityText,
        Color rarityColor,
        string title,
        string description,
        string buttonText,
        bool claimed,
        bool forfeited,
        bool locked,
        Action onClaim)
    {
        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            Modulate = forfeited ? new Color(0.60f, 0.62f, 0.68f, 0.72f) : Colors.White
        };

        StyleBoxFlat normalStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            claimed ? AstralPalette.AccentBrass : AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: forfeited ? 0 : 8);
        StyleBoxFlat hoverStyle = (StyleBoxFlat)normalStyle.Duplicate();
        hoverStyle.BorderColor = AstralPalette.HairlineStrong;
        hoverStyle.BgColor = AstralPalette.SurfaceHover;

        panel.AddThemeStyleboxOverride("panel", normalStyle);
        if (!locked)
        {
            panel.MouseEntered += () => panel.AddThemeStyleboxOverride("panel", hoverStyle);
            panel.MouseExited += () => panel.AddThemeStyleboxOverride("panel", normalStyle);
        }

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var hbox = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        hbox.AddThemeConstantOverride("separation", 14);
        margin.AddChild(hbox);

        var infoCol = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        infoCol.AddThemeConstantOverride("separation", 4);
        hbox.AddChild(infoCol);

        var topRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        topRow.AddThemeConstantOverride("separation", 8);
        infoCol.AddChild(topRow);

        var tagLbl = new Label { Text = eyebrow, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(tagLbl, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        topRow.AddChild(tagLbl);

        topRow.AddChild(AstralUiKit.CreateBadge(rarityText, rarityColor, 9));

        var nameLbl = new Label { Text = title, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        infoCol.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(description, 11, AstralPalette.TextSecondary);
        infoCol.AddChild(descRich);

        Button claimBtn = !locked
            ? AstralUiKit.CreatePrimaryButton(buttonText, minHeight: 38f, fontSize: 12)
            : AstralUiKit.CreateSecondaryButton(buttonText, minHeight: 38f, fontSize: 11);
        claimBtn.CustomMinimumSize = new Vector2(148, 38);
        claimBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        claimBtn.Disabled = locked;
        claimBtn.Pressed += onClaim;
        hbox.AddChild(claimBtn);

        return panel;
    }

    private void TriggerHitstop(float duration)
    {
        _hitstopRemaining = MathF.Max(_hitstopRemaining, Math.Clamp(duration, 0.02f, 0.11f));
    }

    private void UpdateActReadout(int actNumber, int totalActs)
    {
        _actLabel.Text = $"{actNumber}/{totalActs}";
        Color actColor = actNumber >= 3 ? AstralPalette.AccentBrass : AstralPalette.TextPrimary;
        _actLabel.AddThemeColorOverride("font_color", actColor);
    }

    private void UpdateDepthBadge(int breachDepth)
    {
        bool showDepth = breachDepth > 0;
        _depthCell.Visible = showDepth;
        _depthRule.Visible = showDepth;
        if (!showDepth)
        {
            return;
        }

        BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(breachDepth);
        Color depthColor = breachDepth >= 3 ? AstralPalette.EnemyAccent : AstralPalette.AccentBrass;
        _depthLabel.Text = breachDepth.ToString();
        _depthLabel.AddThemeColorOverride("font_color", depthColor);
        _depthCell.TooltipText = $"{mods.Title}: {string.Join(" ", mods.ActiveRuleSummaries)}";
    }

    private void ShowToast(string message)
    {
        if (_toastLabel is not null)
        {
            _toastLabel.Text = message;
        }
    }

    /// <summary>
    /// Displays a sleek non-blocking center-top dramatic banner with scale punch + fade (1.15s)
    /// for high-impact combat moments (Promotions, Polarity Shifts, Boss Contact, Kill Streaks).
    /// </summary>
    public void ShowMomentCallout(string headline, Color accent)
    {
        if (!_uiBuilt || string.IsNullOrWhiteSpace(headline))
        {
            return;
        }

        Color bgColor = new(
            Mathf.Lerp(AstralPalette.SurfaceBase.R, accent.R, 0.09f),
            Mathf.Lerp(AstralPalette.SurfaceBase.G, accent.G, 0.09f),
            Mathf.Lerp(AstralPalette.SurfaceBase.B, accent.B, 0.09f),
            0.93f);

        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            bgColor,
            accent.Lerp(AstralPalette.HairlineStrong, 0.30f),
            cornerRadius: 2,
            borderWidth: 1,
            shadowSize: 16);
        panelStyle.ContentMarginLeft = 0.0f;
        panelStyle.ContentMarginRight = 0.0f;
        panelStyle.ContentMarginTop = 0.0f;
        panelStyle.ContentMarginBottom = 0.0f;
        _momentCalloutPanel.AddThemeStyleboxOverride("panel", panelStyle);

        _momentCalloutTopStrip.Color = accent;
        _momentCalloutBottomStrip.Color = new Color(accent.R, accent.G, accent.B, 0.65f);
        _momentCalloutLabel.Text = headline.Trim().ToUpperInvariant();
        _momentCalloutLabel.AddThemeColorOverride("font_color", accent.Lerp(Colors.White, 0.30f));

        _momentCalloutElapsed = 0.0f;
        _momentCalloutHost.Visible = true;
        _momentCalloutHost.Modulate = new Color(1.0f, 1.0f, 1.0f, 0.0f);
        _momentCalloutPanel.Scale = new Vector2(0.76f, 0.76f);
    }

    private void BuildMomentCalloutOverlay()
    {
        _momentCalloutHost = new Control
        {
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false,
            ZIndex = 45,
            AnchorLeft = 0.0f,
            AnchorRight = 1.0f,
            AnchorTop = 0.0f,
            AnchorBottom = 0.0f,
            OffsetLeft = 184.0f,
            OffsetRight = -308.0f,
            OffsetTop = 74.0f,
            OffsetBottom = 132.0f
        };
        AddChild(_momentCalloutHost);

        var centerWrap = new CenterContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        centerWrap.SetAnchorsPreset(LayoutPreset.FullRect);
        _momentCalloutHost.AddChild(centerWrap);

        _momentCalloutPanel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(240.0f, 40.0f)
        };
        centerWrap.AddChild(_momentCalloutPanel);

        var outerVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        outerVBox.AddThemeConstantOverride("separation", 0);
        _momentCalloutPanel.AddChild(outerVBox);

        _momentCalloutTopStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        outerVBox.AddChild(_momentCalloutTopStrip);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 24);
        margin.AddThemeConstantOverride("margin_right", 24);
        margin.AddThemeConstantOverride("margin_top", 7);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        outerVBox.AddChild(margin);

        _momentCalloutLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_momentCalloutLabel, 17, AstralPalette.TextPrimary, bold: true, letterSpacing: 3);
        margin.AddChild(_momentCalloutLabel);

        _momentCalloutBottomStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 1.0f);
        outerVBox.AddChild(_momentCalloutBottomStrip);
    }

    private void UpdateMomentCallout(float dt)
    {
        if (_momentCalloutElapsed < 0.0f)
        {
            return;
        }

        _momentCalloutElapsed += dt;
        if (_momentCalloutElapsed >= MomentCalloutDuration)
        {
            _momentCalloutElapsed = -1.0f;
            _momentCalloutHost.Visible = false;
            return;
        }

        _momentCalloutPanel.PivotOffset = _momentCalloutPanel.Size * 0.5f;

        const float punchDuration = 0.18f;
        const float fadeStart = 0.78f;

        float scale;
        float alpha;
        float driftY = 0.0f;

        if (_momentCalloutElapsed < punchDuration)
        {
            float u = Mathf.Clamp(_momentCalloutElapsed / punchDuration, 0.0f, 1.0f);
            alpha = Mathf.Clamp(u * 2.2f, 0.0f, 1.0f);
            scale = u < 0.55f
                ? Mathf.Lerp(0.76f, 1.08f, u / 0.55f)
                : Mathf.Lerp(1.08f, 1.00f, (u - 0.55f) / 0.45f);
        }
        else if (_momentCalloutElapsed > fadeStart)
        {
            float u = Mathf.Clamp((_momentCalloutElapsed - fadeStart) / (MomentCalloutDuration - fadeStart), 0.0f, 1.0f);
            float easeIn = u * u;
            scale = Mathf.Lerp(1.00f, 1.03f, easeIn);
            alpha = 1.0f - easeIn;
            driftY = -10.0f * easeIn;
        }
        else
        {
            scale = 1.0f;
            alpha = 1.0f;
        }

        _momentCalloutPanel.Scale = new Vector2(scale, scale);
        _momentCalloutHost.Modulate = new Color(1.0f, 1.0f, 1.0f, alpha);
        _momentCalloutHost.OffsetTop = 74.0f + driftY;
        _momentCalloutHost.OffsetBottom = 132.0f + driftY;
    }

    private void ApplyCommanderTheme(string? factionTag)
    {
        Color factionColor = AstralPalette.ForFaction(factionTag);
        _topFactionAccentStrip.Color = factionColor;
        _topBarStyle.BgColor = new Color(
            Mathf.Lerp(AstralPalette.SurfaceBase.R, factionColor.R, 0.045f),
            Mathf.Lerp(AstralPalette.SurfaceBase.G, factionColor.G, 0.045f),
            Mathf.Lerp(AstralPalette.SurfaceBase.B, factionColor.B, 0.045f),
            0.96f);
        _topBarStyle.BorderColor = AstralPalette.Hairline.Lerp(factionColor, 0.35f);
        _commanderPortraitStyle.BorderColor = factionColor.Lerp(AstralPalette.HairlineStrong, 0.22f);
    }

    private static bool IsPlayerUnit(BattleSnapshot snap, UnitId unitId)
    {
        for (int i = 0; i < snap.Units.Count; i++)
        {
            if (snap.Units[i].Id == unitId)
            {
                return snap.Units[i].Faction == Faction.Player;
            }
        }

        return false;
    }

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>True while the BREACH SPOILS reward modal is showing.</summary>
    internal bool SmokeRewardModalOpen => _modalOverlay.Visible;

    /// <summary>Clicks <paramref name="card"/> in the hand.</summary>
    internal void SmokeClickCard(CardSnapshot card) => OnCardClicked(card);

    /// <summary>Whether <paramref name="card"/> is the hand card currently selected for targeting.</summary>
    internal bool SmokeIsCardSelected(CardSnapshot card) => _selectedCard?.InstanceId == card.InstanceId;

    /// <summary>Clicks the board hex <paramref name="hex"/>.</summary>
    internal void SmokeClickHex(HexCoord hex) => OnHexClicked(hex);

    /// <summary>Right-click / Esc: drops any card selection, commander step or picked-up unit.</summary>
    internal void SmokeCancelSelection() => ClearSelection();

    /// <summary>Presses START CLASH.</summary>
    internal void SmokeStartClash() => OnClashPressed();

    /// <summary>Presses the reward modal's continue / skip button; throws when the modal is not showing.</summary>
    internal void SmokeFinishReward()
    {
        if (!_modalOverlay.Visible)
        {
            throw new InvalidOperationException("The reward modal is not showing.");
        }

        OnRewardProceedPressed();
    }
}
