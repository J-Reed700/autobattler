using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Monumental studio-grade Run End debrief screen displaying Victory commendation
/// or Defeat post-mortem telemetry, tabular IBM Plex Mono stats, Final Boss Cosmetic Trophy drops,
/// recovered Relics, and expedition navigation actions.
/// </summary>
public sealed partial class RunEndScreen : Control
{
    private RunSnapshot? _snapshot;
    private IContentCatalog? _catalog;
    private MetaProfile _metaProfile = MetaProfile.Empty;
    private string? _fatalSummary;
    private IReadOnlyList<string>? _fatalLog;
    private string? _currentBackdropKey;
    private bool _uiBuilt;

    private Control? _backdropHost;
    private ColorRect? _topAccentBar;
    private Label? _outcomeEyebrowLabel;
    private Label? _outcomeTitleLabel;
    private Label? _outcomeSubtitleLabel;
    private Control? _headerDividerHost;
    private TextureRect? _commanderPortrait;
    private Label? _commanderInitialLabel;
    private Label? _commanderNameLabel;
    private Label? _commanderMetaLabel;
    private GridContainer? _statsGrid;
    private PanelContainer? _debriefPanel;
    private ColorRect? _debriefAccentStrip;
    private Label? _debriefHeaderLabel;
    private GlossaryRichText? _debriefSummaryRich;
    private GlossaryRichText? _debriefEventsRich;
    private VBoxContainer? _victoryCosmeticHost;
    private Label? _relicsCountLabel;
    private HBoxContainer? _relicsRow;

    public event Action? PlayAgainRequested;
    public event Action? ReturnToTitleRequested;
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        RefreshBackdrop();
        if (_snapshot is not null && _catalog is not null)
        {
            ApplySummary(_snapshot, _catalog);
        }
    }

    /// <summary>
    /// Populates the debrief screen with final run telemetry, optional fatal combat log, and optional meta profile.
    /// </summary>
    public void ShowSummary(
        RunSnapshot snapshot,
        IContentCatalog catalog,
        string? fatalSummary = null,
        IReadOnlyList<string>? fatalLog = null,
        MetaProfile? metaProfile = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        _catalog = catalog;
        _fatalSummary = fatalSummary;
        _fatalLog = fatalLog;
        _metaProfile = metaProfile ?? MetaProfile.Empty;

        BuildUiIfNeeded();
        RefreshBackdrop();
        ApplySummary(snapshot, catalog);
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

        _backdropHost = new Control { MouseFilter = MouseFilterEnum.Ignore };
        _backdropHost.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_backdropHost);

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
        outerMargin.AddThemeConstantOverride("margin_left", 56);
        outerMargin.AddThemeConstantOverride("margin_right", 56);
        outerMargin.AddThemeConstantOverride("margin_top", 28);
        outerMargin.AddThemeConstantOverride("margin_bottom", 28);
        scroll.AddChild(outerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerMargin.AddChild(center);

        var summaryPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(880f, 0f)
        };
        summaryPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 22));
        center.AddChild(summaryPanel);

        var panelShell = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        panelShell.AddThemeConstantOverride("separation", 0);
        summaryPanel.AddChild(panelShell);

        _topAccentBar = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f);
        panelShell.AddChild(_topAccentBar);

        var innerMargin = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        innerMargin.AddThemeConstantOverride("margin_left", 36);
        innerMargin.AddThemeConstantOverride("margin_right", 36);
        innerMargin.AddThemeConstantOverride("margin_top", 28);
        innerMargin.AddThemeConstantOverride("margin_bottom", 28);
        panelShell.AddChild(innerMargin);

        var rootCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        rootCol.AddThemeConstantOverride("separation", 20);
        innerMargin.AddChild(rootCol);

        // Outcome Header
        var titleBox = new VBoxContainer();
        titleBox.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(titleBox);

        _outcomeEyebrowLabel = new Label
        {
            Text = "EXPEDITION ARCHIVE",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_outcomeEyebrowLabel, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        titleBox.AddChild(_outcomeEyebrowLabel);

        _outcomeTitleLabel = new Label
        {
            Text = "BREACH CONQUERED",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(_outcomeTitleLabel, 36, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        titleBox.AddChild(_outcomeTitleLabel);

        _outcomeSubtitleLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_outcomeSubtitleLabel, 14, AstralPalette.TextSecondary);
        titleBox.AddChild(_outcomeSubtitleLabel);

        _headerDividerHost = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        _headerDividerHost.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));
        rootCol.AddChild(_headerDividerHost);

        // Commander Identity Tray
        var commanderTray = new PanelContainer();
        commanderTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        rootCol.AddChild(commanderTray);

        var cmdMargin = new MarginContainer();
        cmdMargin.AddThemeConstantOverride("margin_left", 16);
        cmdMargin.AddThemeConstantOverride("margin_right", 16);
        cmdMargin.AddThemeConstantOverride("margin_top", 12);
        cmdMargin.AddThemeConstantOverride("margin_bottom", 12);
        commanderTray.AddChild(cmdMargin);

        var cmdRow = new HBoxContainer();
        cmdRow.AddThemeConstantOverride("separation", 16);
        cmdMargin.AddChild(cmdRow);

        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(72f, 72f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        cmdRow.AddChild(portraitFrame);

        var portraitPad = new MarginContainer();
        portraitPad.AddThemeConstantOverride("margin_left", 4);
        portraitPad.AddThemeConstantOverride("margin_right", 4);
        portraitPad.AddThemeConstantOverride("margin_top", 4);
        portraitPad.AddThemeConstantOverride("margin_bottom", 4);
        portraitFrame.AddChild(portraitPad);

        _commanderPortrait = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Visible = false
        };
        portraitPad.AddChild(_commanderPortrait);

        _commanderInitialLabel = new Label
        {
            Text = "V",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(_commanderInitialLabel, 26, AstralPalette.AccentBrass, bold: true);
        portraitPad.AddChild(_commanderInitialLabel);

        var cmdInfoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center
        };
        cmdInfoCol.AddThemeConstantOverride("separation", 4);
        cmdRow.AddChild(cmdInfoCol);

        _commanderNameLabel = new Label
        {
            Text = "Commander",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(_commanderNameLabel, 18, AstralPalette.TextPrimary, bold: true);
        cmdInfoCol.AddChild(_commanderNameLabel);

        _commanderMetaLabel = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(_commanderMetaLabel, 11, AstralPalette.TextMuted, letterSpacing: 1);
        cmdInfoCol.AddChild(_commanderMetaLabel);

        // Tabular Mono Telemetry Grid (3 columns x 2 rows)
        _statsGrid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _statsGrid.AddThemeConstantOverride("h_separation", 12);
        _statsGrid.AddThemeConstantOverride("v_separation", 12);
        rootCol.AddChild(_statsGrid);

        // Post-Mortem / Victory Commendation Inset Block
        _debriefPanel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _debriefPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        rootCol.AddChild(_debriefPanel);

        var debriefShell = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        debriefShell.AddThemeConstantOverride("separation", 0);
        _debriefPanel.AddChild(debriefShell);

        _debriefAccentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f, vertical: true);
        debriefShell.AddChild(_debriefAccentStrip);

        var debriefMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        debriefMargin.AddThemeConstantOverride("margin_left", 16);
        debriefMargin.AddThemeConstantOverride("margin_right", 16);
        debriefMargin.AddThemeConstantOverride("margin_top", 12);
        debriefMargin.AddThemeConstantOverride("margin_bottom", 12);
        debriefShell.AddChild(debriefMargin);

        var debriefCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        debriefCol.AddThemeConstantOverride("separation", 6);
        debriefMargin.AddChild(debriefCol);

        _debriefHeaderLabel = new Label { Text = "EXPEDITION COMMENDATION" };
        AstralUiKit.StyleMonoLabel(_debriefHeaderLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        debriefCol.AddChild(_debriefHeaderLabel);

        _debriefSummaryRich = new GlossaryRichText { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        debriefCol.AddChild(_debriefSummaryRich);

        _debriefEventsRich = new GlossaryRichText { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        debriefCol.AddChild(_debriefEventsRich);

        _victoryCosmeticHost = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Visible = false
        };
        _victoryCosmeticHost.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(_victoryCosmeticHost);

        // Relics Recovered Strip
        var relicsBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        relicsBox.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(relicsBox);

        var relicsHdrRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        relicsHdrRow.AddThemeConstantOverride("separation", 10);
        relicsBox.AddChild(relicsHdrRow);

        var relicsHdr = new Label { Text = "RELICS RECOVERED" };
        AstralUiKit.StyleMonoLabel(relicsHdr, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        relicsHdrRow.AddChild(relicsHdr);

        _relicsCountLabel = new Label { Text = "0 TOTAL" };
        AstralUiKit.StyleMonoLabel(_relicsCountLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        relicsHdrRow.AddChild(_relicsCountLabel);

        var relicsScroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(0f, 92f),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled
        };
        relicsBox.AddChild(relicsScroll);

        _relicsRow = new HBoxContainer();
        _relicsRow.AddThemeConstantOverride("separation", 10);
        relicsScroll.AddChild(_relicsRow);

        rootCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.HairlineStrong, 0.65f));

        // Bottom CTA Row
        var btnRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        btnRow.AddThemeConstantOverride("separation", 16);
        rootCol.AddChild(btnRow);

        Button newRunBtn = AstralUiKit.CreatePrimaryButton("NEW EXPEDITION", minHeight: 46f, fontSize: 14);
        newRunBtn.CustomMinimumSize = new Vector2(232f, 46f);
        newRunBtn.Pressed += () => PlayAgainRequested?.Invoke();
        btnRow.AddChild(newRunBtn);

        Button titleBtn = AstralUiKit.CreateSecondaryButton("RETURN TO TITLE", minHeight: 46f, fontSize: 14);
        titleBtn.CustomMinimumSize = new Vector2(232f, 46f);
        titleBtn.Pressed += () => ReturnToTitleRequested?.Invoke();
        btnRow.AddChild(titleBtn);
    }

    private void RefreshBackdrop()
    {
        if (_backdropHost is null)
        {
            return;
        }

        string desiredKey = ResolveBackdropKey(_snapshot);
        string resolvedKey = ArtRegistry.GetBackdrop(desiredKey) is not null
            ? desiredKey
            : "bg_astral_breach";

        if (string.Equals(_currentBackdropKey, resolvedKey, StringComparison.Ordinal) && _backdropHost.GetChildCount() > 0)
        {
            return;
        }

        _currentBackdropKey = resolvedKey;
        ClearChildren(_backdropHost);
        _backdropHost.AddChild(AstralUiKit.CreateBackdropLayer(resolvedKey, AstralPalette.VoidBg, scrimAlpha: 0.84f));
    }

    private static string ResolveBackdropKey(RunSnapshot? snapshot)
    {
        if (snapshot is null)
        {
            return "bg_astral_breach";
        }

        if (snapshot.Phase == RunPhase.Victory)
        {
            return "bg_title_citadel";
        }

        return snapshot.ActNumber switch
        {
            >= 3 => "bg_act3_singularity",
            2 => "bg_act2_forge_spire",
            _ => "bg_astral_breach"
        };
    }

    private void ApplySummary(RunSnapshot snapshot, IContentCatalog catalog)
    {
        bool isVictory = snapshot.Phase == RunPhase.Victory;
        Color outcomeAccent = isVictory ? AstralPalette.AccentBrass : AstralPalette.EnemyAccent;
        string modeLabel = snapshot.Mode == BattleModeKind.TacticalClash ? "TACTICAL CLASH" : "REAL-TIME BLITZ";
        BreachDepthModifiers depthMods = BreachDepthModifiers.ForDepth(snapshot.BreachDepth);

        if (_topAccentBar is not null)
        {
            _topAccentBar.Color = outcomeAccent;
        }

        if (_outcomeEyebrowLabel is not null)
        {
            _outcomeEyebrowLabel.Text =
                $"{snapshot.CommanderName.ToUpperInvariant()}  ·  DEPTH {snapshot.BreachDepth}  ·  {modeLabel}  ·  SEED {snapshot.Seed}";
        }

        if (_outcomeTitleLabel is not null)
        {
            _outcomeTitleLabel.Text = isVictory ? "BREACH CONQUERED" : "EXPEDITION TERMINATED";
            _outcomeTitleLabel.AddThemeColorOverride("font_color", outcomeAccent);
        }

        if (_outcomeSubtitleLabel is not null)
        {
            _outcomeSubtitleLabel.Text = isVictory
                ? $"Act {snapshot.ActNumber} of {snapshot.TotalActs} cleared. The Singularity Citadel core falls silent beneath your command."
                : $"Expedition signal lost in Act {snapshot.ActNumber} of {snapshot.TotalActs}. Telemetry archive sealed.";
        }

        if (_headerDividerHost is not null)
        {
            ClearChildren(_headerDividerHost);
            _headerDividerHost.AddChild(AstralUiKit.CreateFiligreeDivider(outcomeAccent, 0.55f));
        }

        if (_commanderPortrait is not null && _commanderInitialLabel is not null)
        {
            Texture2D? portrait = catalog.Commanders.TryGetValue(snapshot.CommanderId, out CommanderDefinition? cmd)
                ? ArtRegistry.GetUnitPortrait(cmd.UnitDefId)
                : null;

            _commanderPortrait.Texture = portrait;
            _commanderPortrait.Visible = portrait is not null;
            _commanderInitialLabel.Visible = portrait is null;
            _commanderInitialLabel.Text = snapshot.CommanderName.Length > 0
                ? snapshot.CommanderName[0].ToString()
                : "?";
        }

        if (_commanderNameLabel is not null)
        {
            _commanderNameLabel.Text = $"{snapshot.CommanderName}  —  {snapshot.CommanderTitle}";
        }

        if (_commanderMetaLabel is not null)
        {
            string faction = AstralPalette.FormatFactionLabel(snapshot.FactionTag);
            _commanderMetaLabel.Text =
                $"{faction}  ·  HP {snapshot.CurrentHp}/{snapshot.MaxHp}  ·  D{snapshot.BreachDepth} {depthMods.Title.ToUpperInvariant()}  ·  {snapshot.ElitesDefeated} ELITES SLAIN";
        }

        if (_statsGrid is not null)
        {
            ClearChildren(_statsGrid);
            int floorsCleared = ((Math.Max(1, snapshot.ActNumber) - 1) * snapshot.Map.TotalFloors) + snapshot.VisitedNodeIds.Count;

            AddStatTray(_statsGrid, "ACT REACHED", $"{snapshot.ActNumber} / {snapshot.TotalActs}", outcomeAccent);
            AddStatTray(_statsGrid, "FLOORS CLEARED", floorsCleared.ToString(), AstralPalette.TextPrimary);
            AddStatTray(_statsGrid, "ENCOUNTERS WON", snapshot.BattlesWon.ToString(), AstralPalette.TextPrimary);
            AddStatTray(_statsGrid, "FINAL SALVAGE", snapshot.Salvage.ToString(), AstralPalette.AccentBrass);
            AddStatTray(_statsGrid, "DECK SIZE", snapshot.Deck.Count.ToString(), AstralPalette.TextPrimary);
            AddStatTray(_statsGrid, "RELICS", snapshot.Relics.Count.ToString(), AstralPalette.TextPrimary);
        }

        ApplyDebriefBlock(snapshot, isVictory, outcomeAccent, depthMods);
        PopulateVictoryCosmetic(snapshot, catalog);

        if (_relicsCountLabel is not null)
        {
            _relicsCountLabel.Text = snapshot.Relics.Count == 1 ? "1 RELIC" : $"{snapshot.Relics.Count} RELICS";
        }

        if (_relicsRow is not null)
        {
            ClearChildren(_relicsRow);
            if (snapshot.Relics.Count == 0)
            {
                var emptyTray = new PanelContainer
                {
                    CustomMinimumSize = new Vector2(320f, 78f)
                };
                emptyTray.AddThemeStyleboxOverride(
                    "panel",
                    AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

                var emptyMargin = new MarginContainer();
                emptyMargin.AddThemeConstantOverride("margin_left", 16);
                emptyMargin.AddThemeConstantOverride("margin_right", 16);
                emptyMargin.AddThemeConstantOverride("margin_top", 12);
                emptyMargin.AddThemeConstantOverride("margin_bottom", 12);
                emptyTray.AddChild(emptyMargin);

                var noneLbl = new Label
                {
                    Text = "No relics recovered during this expedition.",
                    VerticalAlignment = VerticalAlignment.Center
                };
                AstralUiKit.StyleBodyLabel(noneLbl, 13, AstralPalette.TextMuted);
                emptyMargin.AddChild(noneLbl);

                _relicsRow.AddChild(emptyTray);
            }
            else
            {
                foreach (RelicDefinition relic in snapshot.Relics)
                {
                    _relicsRow.AddChild(BuildRelicCard(relic));
                }
            }
        }
    }

    private void ApplyDebriefBlock(
        RunSnapshot snapshot,
        bool isVictory,
        Color outcomeAccent,
        BreachDepthModifiers depthMods)
    {
        if (_debriefPanel is null
            || _debriefAccentStrip is null
            || _debriefHeaderLabel is null
            || _debriefSummaryRich is null
            || _debriefEventsRich is null)
        {
            return;
        }

        _debriefAccentStrip.Color = outcomeAccent;
        _debriefHeaderLabel.AddThemeColorOverride("font_color", outcomeAccent);
        _debriefPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(
                isVictory ? AstralPalette.HairlineStrong : new Color(AstralPalette.EnemyAccent.R, AstralPalette.EnemyAccent.G, AstralPalette.EnemyAccent.B, 0.45f),
                cornerRadius: 2));

        if (isVictory)
        {
            _debriefHeaderLabel.Text = "EXPEDITION COMMENDATION  ·  OPERATION COMPLETE";
            string commendation =
                $"Commander {snapshot.CommanderName} completed all {snapshot.TotalActs} sectors at Breach Depth {snapshot.BreachDepth} ({depthMods.Title}), " +
                $"surviving with {snapshot.CurrentHp}/{snapshot.MaxHp} HP across {snapshot.BattlesWon} engagements and {snapshot.ElitesDefeated} elite eliminations.";
            _debriefSummaryRich.SetGlossaryText(commendation, fontSize: 13, baseColor: AstralPalette.TextPrimary);

            if (depthMods.ActiveRuleSummaries.Count > 0)
            {
                _debriefEventsRich.Visible = true;
                _debriefEventsRich.SetGlossaryText(
                    $"Active Depth Modifiers: {string.Join(" ", depthMods.ActiveRuleSummaries)}",
                    fontSize: 12,
                    baseColor: AstralPalette.TextSecondary);
            }
            else
            {
                _debriefEventsRich.Visible = false;
            }
        }
        else
        {
            _debriefHeaderLabel.Text = "POST-MORTEM DEBRIEF  ·  FINAL COMBAT LOG";
            string summaryText = !string.IsNullOrWhiteSpace(_fatalSummary)
                ? _fatalSummary
                : $"Commander fell during Act {snapshot.ActNumber} of {snapshot.TotalActs}. Telemetry archive sealed.";
            _debriefSummaryRich.SetGlossaryText(summaryText, fontSize: 13, baseColor: AstralPalette.TextPrimary);

            string eventsText = _fatalLog is { Count: > 0 }
                ? string.Join("\n", _fatalLog.TakeLast(6).Select(e => $"— {e}"))
                : string.Empty;
            _debriefEventsRich.Visible = !string.IsNullOrEmpty(eventsText);
            if (!string.IsNullOrEmpty(eventsText))
            {
                _debriefEventsRich.SetGlossaryText(eventsText, fontSize: 12, baseColor: AstralPalette.TextSecondary);
            }
        }
    }

    private static void AddStatTray(GridContainer grid, string label, string value, Color valueColor)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(220f, 70f)
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        grid.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var col = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        col.AddThemeConstantOverride("separation", 4);
        margin.AddChild(col);

        var titleLbl = new Label
        {
            Text = label,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(titleLbl, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        col.AddChild(titleLbl);

        var valLbl = new Label
        {
            Text = value,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(valLbl, 20, valueColor, bold: true);
        col.AddChild(valLbl);
    }

    private static PanelContainer BuildRelicCard(RelicDefinition relic)
    {
        Color rarityColor = ForRelicRarity(relic.Rarity);

        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(246f, 84f),
            MouseFilter = MouseFilterEnum.Pass,
            TooltipText = $"{relic.Name} [{relic.Rarity}]\n{relic.Description}"
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 2, 1, 6));

        var shell = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        shell.AddThemeConstantOverride("separation", 0);
        card.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(rarityColor, 2.0f));

        var margin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        shell.AddChild(margin);

        var col = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        col.AddThemeConstantOverride("separation", 4);
        margin.AddChild(col);

        var hdrRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = relic.Name,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var rarityLbl = new Label
        {
            Text = relic.Rarity.ToString().ToUpperInvariant(),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 9, rarityColor, bold: true, letterSpacing: 1);
        hdrRow.AddChild(rarityLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(relic.Description, fontSize: 11, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        return card;
    }

    private static Color ForRelicRarity(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Starter => AstralPalette.TextDim,
        RelicRarity.Common => AstralPalette.TextSecondary,
        RelicRarity.Rare => AstralPalette.PlayerAccent,
        RelicRarity.Boss => AstralPalette.AccentBrass,
        _ => AstralPalette.HairlineStrong
    };

    private static void ClearChildren(Node container)
    {
        foreach (Node child in container.GetChildren())
        {
            container.RemoveChild(child);
            child.QueueFree();
        }
    }

    private void PopulateVictoryCosmetic(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_victoryCosmeticHost is null)
        {
            return;
        }

        ClearChildren(_victoryCosmeticHost);
        if (!snapshot.VictoryCosmeticReward.HasValue ||
            !catalog.Cosmetics.TryGetValue(snapshot.VictoryCosmeticReward.Value, out HeroCosmeticDefinition? cosmetic))
        {
            _victoryCosmeticHost.Visible = false;
            return;
        }

        _victoryCosmeticHost.Visible = true;
        _metaProfile = _metaProfile.UnlockCosmetic(cosmetic.Id);
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = _metaProfile.GetEquippedCosmetics(snapshot.CommanderId);
        bool isEquipped = equipped.TryGetValue(cosmetic.Slot, out CosmeticDefId eqId) && eqId == cosmetic.Id;

        _victoryCosmeticHost.AddChild(AstralUiKit.BuildCosmeticDropShowcase(
            cosmetic: cosmetic,
            isEquipped: isEquipped,
            headerLabel: "FINAL BOSS COSMETIC TROPHY (0 STATS · ADDED ON TOP)",
            onToggleEquip: () =>
            {
                CosmeticDefId? nextVal = isEquipped ? null : cosmetic.Id;
                _metaProfile = _metaProfile.EquipCosmetic(snapshot.CommanderId, cosmetic.Slot, nextVal);
                EquipCosmeticRequested?.Invoke(snapshot.CommanderId, cosmetic.Slot, nextVal);
                PopulateVictoryCosmetic(snapshot, catalog);
            }));
    }

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the return-to-title button.</summary>
    internal void SmokeReturnToTitle() => ReturnToTitleRequested?.Invoke();
}
