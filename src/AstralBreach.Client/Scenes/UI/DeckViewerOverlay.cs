using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Full-height matte obsidian tactical manifest drawer displaying the Command Deck,
/// Cybernetic Armory gear loadout, and recovered Relics.
/// </summary>
public sealed partial class DeckViewerOverlay : Control
{
    private enum ManifestTab
    {
        Deck,
        Armory,
        Relics,
        Wardrobe
    }

    private enum DeckFilter
    {
        All,
        Unit,
        Banner,
        Order,
        Augment
    }

    private static readonly Color BackdropScrimColor = new(8f / 255f, 10f / 255f, 14f / 255f, 0.82f);

    private RunSnapshot? _snapshot;
    private IContentCatalog? _catalog;
    private MetaProfile _metaProfile = MetaProfile.Empty;
    private ItemDefId? _selectedStashItem;
    private int? _selectedStashIndex;
    private ManifestTab _activeTab = ManifestTab.Deck;
    private DeckFilter _activeFilter = DeckFilter.All;
    private bool _uiBuilt;

    private HBoxContainer? _summaryStrip;
    private Label? _battleNoteLabel;
    private Button? _deckTabBtn;
    private Button? _armoryTabBtn;
    private Button? _relicsTabBtn;
    private Button? _wardrobeTabBtn;
    private HBoxContainer? _filterBar;
    private PanelContainer? _armedItemBar;
    private Control? _armedItemBarContent;
    private VBoxContainer? _contentHost;

    public event Action? CloseRequested;
    public event Action<int, ItemDefId>? EquipItemOnCardRequested;
    public event Action<int, ItemDefId>? UnequipItemFromCardRequested;
    public event Action<ItemDefId>? EquipItemOnCommanderRequested;
    public event Action<ItemDefId>? UnequipItemFromCommanderRequested;
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        if (_snapshot is not null && _catalog is not null)
        {
            PopulateDeck(_snapshot, _catalog);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape)
        {
            GetViewport().SetInputAsHandled();
            CloseRequested?.Invoke();
        }
    }

    /// <summary>
    /// Refreshes the drawer with the latest run snapshot and content catalog, then displays it.
    /// </summary>
    public void ShowDeck(RunSnapshot snapshot, IContentCatalog catalog, MetaProfile? metaProfile = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        _catalog = catalog;
        if (metaProfile is not null)
        {
            _metaProfile = metaProfile;
        }

        BuildUiIfNeeded();
        PopulateDeck(snapshot, catalog);
        Visible = true;
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        SetAnchorsPreset(LayoutPreset.FullRect);
        ZIndex = 120;
        MouseFilter = MouseFilterEnum.Stop;

        var backdropDim = new ColorRect
        {
            Color = BackdropScrimColor,
            MouseFilter = MouseFilterEnum.Stop
        };
        backdropDim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(backdropDim);

        var outerMargin = new MarginContainer();
        outerMargin.SetAnchorsPreset(LayoutPreset.FullRect);
        outerMargin.AddThemeConstantOverride("margin_left", 44);
        outerMargin.AddThemeConstantOverride("margin_right", 44);
        outerMargin.AddThemeConstantOverride("margin_top", 0);
        outerMargin.AddThemeConstantOverride("margin_bottom", 0);
        AddChild(outerMargin);

        var modalPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        modalPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 20));
        outerMargin.AddChild(modalPanel);

        var drawerShell = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        drawerShell.AddThemeConstantOverride("separation", 0);
        modalPanel.AddChild(drawerShell);

        // Crisp 2px top brushed brass architectural bar
        drawerShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));

        var innerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        innerMargin.AddThemeConstantOverride("margin_left", 28);
        innerMargin.AddThemeConstantOverride("margin_right", 28);
        innerMargin.AddThemeConstantOverride("margin_top", 20);
        innerMargin.AddThemeConstantOverride("margin_bottom", 20);
        drawerShell.AddChild(innerMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        innerMargin.AddChild(rootCol);

        BuildHeader(rootCol);
        BuildNavigationBar(rootCol);

        _armedItemBar = new PanelContainer
        {
            Visible = false,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _armedItemBar.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass, cornerRadius: 2));
        rootCol.AddChild(_armedItemBar);

        var armedBarShell = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        armedBarShell.AddThemeConstantOverride("separation", 0);
        _armedItemBar.AddChild(armedBarShell);
        armedBarShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f, vertical: true));

        var armedMargin = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        armedMargin.AddThemeConstantOverride("margin_left", 12);
        armedMargin.AddThemeConstantOverride("margin_right", 12);
        armedMargin.AddThemeConstantOverride("margin_top", 8);
        armedMargin.AddThemeConstantOverride("margin_bottom", 8);
        armedBarShell.AddChild(armedMargin);

        var armedRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        armedRow.AddThemeConstantOverride("separation", 12);
        armedMargin.AddChild(armedRow);
        _armedItemBarContent = armedRow;

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        rootCol.AddChild(scroll);

        _contentHost = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _contentHost.AddThemeConstantOverride("separation", 16);
        scroll.AddChild(_contentHost);
    }

    private void BuildHeader(VBoxContainer rootCol)
    {
        var headerRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        headerRow.AddThemeConstantOverride("separation", 20);
        rootCol.AddChild(headerRow);

        VBoxContainer sectionHeader = AstralUiKit.CreateSectionHeader(
            "TACTICAL MANIFEST",
            "DECK & ARMORY",
            AstralPalette.AccentBrass);
        sectionHeader.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        headerRow.AddChild(sectionHeader);

        var rightMetaCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        rightMetaCol.AddThemeConstantOverride("separation", 6);
        headerRow.AddChild(rightMetaCol);

        var topMetaRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.End
        };
        topMetaRow.AddThemeConstantOverride("separation", 14);
        rightMetaCol.AddChild(topMetaRow);

        _summaryStrip = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        _summaryStrip.AddThemeConstantOverride("separation", 14);
        topMetaRow.AddChild(_summaryStrip);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE [ESC]", 34, 11);
        closeBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        closeBtn.Pressed += () => CloseRequested?.Invoke();
        topMetaRow.AddChild(closeBtn);

        _battleNoteLabel = new Label
        {
            Text = "BATTLE IN PROGRESS — ARMORY LOADOUT CHANGES APPLY NEXT ENCOUNTER",
            HorizontalAlignment = HorizontalAlignment.Right,
            Visible = false
        };
        AstralUiKit.StyleMonoLabel(_battleNoteLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        rightMetaCol.AddChild(_battleNoteLabel);

        rootCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.HairlineStrong, 0.70f));
    }

    private void BuildNavigationBar(VBoxContainer rootCol)
    {
        var navRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        navRow.AddThemeConstantOverride("separation", 12);
        rootCol.AddChild(navRow);

        var tabsRow = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        tabsRow.AddThemeConstantOverride("separation", 6);
        navRow.AddChild(tabsRow);

        _deckTabBtn = CreateSegmentedNavButton("DECK", () => SwitchTab(ManifestTab.Deck));
        _armoryTabBtn = CreateSegmentedNavButton("CYBERNETIC ARMORY", () => SwitchTab(ManifestTab.Armory));
        _relicsTabBtn = CreateSegmentedNavButton("RELICS", () => SwitchTab(ManifestTab.Relics));
        _wardrobeTabBtn = CreateSegmentedNavButton("WARDROBE", () => SwitchTab(ManifestTab.Wardrobe));

        tabsRow.AddChild(_deckTabBtn);
        tabsRow.AddChild(_armoryTabBtn);
        tabsRow.AddChild(_relicsTabBtn);
        tabsRow.AddChild(_wardrobeTabBtn);

        var spacer = new Control
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        navRow.AddChild(spacer);

        _filterBar = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        _filterBar.AddThemeConstantOverride("separation", 6);
        navRow.AddChild(_filterBar);
    }

    private static Button CreateSegmentedNavButton(string text, Action onPressed)
    {
        var btn = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(0f, 34f),
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 11);
        if (ArtRegistry.MonoBoldFont is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation
            {
                BaseFont = ArtRegistry.MonoBoldFont,
                SpacingGlyph = 1
            });
        }
        btn.Pressed += onPressed;
        return btn;
    }

    private void SwitchTab(ManifestTab tab)
    {
        if (_activeTab == tab)
        {
            return;
        }

        _activeTab = tab;
        if (_snapshot is not null && _catalog is not null)
        {
            PopulateDeck(_snapshot, _catalog);
        }
    }

    private void SwitchFilter(DeckFilter filter)
    {
        if (_activeFilter == filter)
        {
            return;
        }

        _activeFilter = filter;
        if (_snapshot is not null && _catalog is not null)
        {
            PopulateDeck(_snapshot, _catalog);
        }
    }

    private void PopulateDeck(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ReconcileSelectedStashItem(snapshot);

        int unitCount = snapshot.Deck.Count(c => c.CardType == CardType.Unit);
        int bannerCount = snapshot.Deck.Count(c => c.CardType == CardType.Banner);
        int orderCount = snapshot.Deck.Count(c => c.CardType == CardType.Order);
        int augmentCount = snapshot.Deck.Count(c => c.CardType == CardType.Augment);
        int stashCount = snapshot.ItemStash?.Count ?? 0;
        int relicCount = snapshot.Relics.Count;

        if (_summaryStrip is not null)
        {
            ClearChildren(_summaryStrip);
            AddSummaryCell(_summaryStrip, "DECK", snapshot.Deck.Count.ToString(), AstralPalette.TextPrimary);
            _summaryStrip.AddChild(AstralUiKit.CreateVerticalRule(24f));
            AddSummaryCell(_summaryStrip, "UNITS", unitCount.ToString(), AstralPalette.TextSecondary);
            AddSummaryCell(_summaryStrip, "BANNERS", bannerCount.ToString(), AstralPalette.TextSecondary);
            AddSummaryCell(_summaryStrip, "ORDERS", orderCount.ToString(), AstralPalette.TextSecondary);
            AddSummaryCell(_summaryStrip, "AUGMENTS", augmentCount.ToString(), AstralPalette.TextSecondary);
            _summaryStrip.AddChild(AstralUiKit.CreateVerticalRule(24f));
            AddSummaryCell(_summaryStrip, "STASH", stashCount.ToString(), stashCount > 0 ? AstralPalette.AccentBrass : AstralPalette.TextMuted);
            AddSummaryCell(_summaryStrip, "RELICS", relicCount.ToString(), relicCount > 0 ? AstralPalette.AccentBrass : AstralPalette.TextMuted);
        }

        if (_battleNoteLabel is not null)
        {
            _battleNoteLabel.Visible = snapshot.Phase == RunPhase.InBattle;
        }

        if (_deckTabBtn is not null)
        {
            _deckTabBtn.Text = $"DECK ({snapshot.Deck.Count})";
            AstralUiKit.ApplySegmentedState(_deckTabBtn, _activeTab == ManifestTab.Deck, AstralPalette.AccentBrass);
        }

        if (_armoryTabBtn is not null)
        {
            _armoryTabBtn.Text = $"CYBERNETIC ARMORY ({stashCount})";
            AstralUiKit.ApplySegmentedState(_armoryTabBtn, _activeTab == ManifestTab.Armory, AstralPalette.AccentBrass);
        }

        if (_relicsTabBtn is not null)
        {
            _relicsTabBtn.Text = $"RELICS ({relicCount})";
            AstralUiKit.ApplySegmentedState(_relicsTabBtn, _activeTab == ManifestTab.Relics, AstralPalette.AccentBrass);
        }

        if (_wardrobeTabBtn is not null)
        {
            int unlockedTrophies = _metaProfile.SafeUnlockedCosmeticIds.Count;
            _wardrobeTabBtn.Text = $"WARDROBE ({unlockedTrophies}/{catalog.Cosmetics.Count})";
            AstralUiKit.ApplySegmentedState(_wardrobeTabBtn, _activeTab == ManifestTab.Wardrobe, AstralPalette.EclipseViolet);
        }

        PopulateFilterBar(snapshot, unitCount, bannerCount, orderCount, augmentCount);
        PopulateArmedItemBanner(catalog);

        if (_contentHost is null)
        {
            return;
        }

        ClearChildren(_contentHost);

        switch (_activeTab)
        {
            case ManifestTab.Deck:
                PopulateDeckTab(snapshot, catalog);
                break;
            case ManifestTab.Armory:
                PopulateArmoryTab(snapshot, catalog);
                break;
            case ManifestTab.Relics:
                PopulateRelicsTab(snapshot);
                break;
            case ManifestTab.Wardrobe:
                PopulateWardrobeTab(snapshot, catalog);
                break;
        }
    }

    private void PopulateFilterBar(
        RunSnapshot snapshot,
        int unitCount,
        int bannerCount,
        int orderCount,
        int augmentCount)
    {
        if (_filterBar is null)
        {
            return;
        }

        ClearChildren(_filterBar);
        bool showFilters = _activeTab == ManifestTab.Deck;
        _filterBar.Visible = showFilters;
        if (!showFilters)
        {
            return;
        }

        AddFilterChip("ALL", snapshot.Deck.Count, DeckFilter.All);
        AddFilterChip("UNITS", unitCount, DeckFilter.Unit);
        AddFilterChip("BANNERS", bannerCount, DeckFilter.Banner);
        AddFilterChip("ORDERS", orderCount, DeckFilter.Order);
        AddFilterChip("AUGMENTS", augmentCount, DeckFilter.Augment);
    }

    private void AddFilterChip(string label, int count, DeckFilter filter)
    {
        if (_filterBar is null)
        {
            return;
        }

        Button chip = CreateSegmentedNavButton($"{label} [{count}]", () => SwitchFilter(filter));
        chip.CustomMinimumSize = new Vector2(0f, 30f);
        AstralUiKit.ApplySegmentedState(chip, _activeFilter == filter, AstralPalette.AccentBrass);
        _filterBar.AddChild(chip);
    }

    private void PopulateArmedItemBanner(IContentCatalog catalog)
    {
        if (_armedItemBar is null || _armedItemBarContent is null)
        {
            return;
        }

        ClearChildren(_armedItemBarContent);

        if (!_selectedStashItem.HasValue)
        {
            _armedItemBar.Visible = false;
            return;
        }

        _armedItemBar.Visible = true;
        ItemDefId itemId = _selectedStashItem.Value;
        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;

        var tagLbl = new Label
        {
            Text = "EQUIP MODE ARMED",
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        AstralUiKit.StyleMonoLabel(tagLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        _armedItemBarContent.AddChild(tagLbl);

        _armedItemBarContent.AddChild(AstralUiKit.CreateVerticalRule(18f));

        string descText = item is not null
            ? $"{item.Name}: {item.Description}"
            : itemId.Value;
        var readout = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        readout.SetGlossaryText(descText, 12, AstralPalette.TextPrimary);
        _armedItemBarContent.AddChild(readout);

        Button cancelBtn = AstralUiKit.CreateGhostButton("CANCEL EQUIP", 28, 10);
        cancelBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        cancelBtn.Pressed += () =>
        {
            _selectedStashItem = null;
            _selectedStashIndex = null;
            if (_snapshot is not null && _catalog is not null)
            {
                PopulateDeck(_snapshot, _catalog);
            }
        };
        _armedItemBarContent.AddChild(cancelBtn);
    }

    private void PopulateDeckTab(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_contentHost is null)
        {
            return;
        }

        List<RunCardSnapshot> filtered = snapshot.Deck
            .Where(card => _activeFilter switch
            {
                DeckFilter.Unit => card.CardType == CardType.Unit,
                DeckFilter.Banner => card.CardType == CardType.Banner,
                DeckFilter.Order => card.CardType == CardType.Order,
                DeckFilter.Augment => card.CardType == CardType.Augment,
                _ => true
            })
            .ToList();

        if (filtered.Count == 0)
        {
            _contentHost.AddChild(BuildEmptyTray("No cards match the active filter."));
            return;
        }

        var grid = new GridContainer
        {
            Columns = 4,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", 12);
        _contentHost.AddChild(grid);

        foreach (RunCardSnapshot card in filtered)
        {
            grid.AddChild(BuildDeckCardTile(card, catalog));
        }
    }

    private void PopulateArmoryTab(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_contentHost is null)
        {
            return;
        }

        // Commander Loadout Panel
        _contentHost.AddChild(BuildCommanderArmoryPanel(snapshot, catalog));

        // Cybernetic Gear Stash Section
        IReadOnlyList<ItemDefId> stash = snapshot.ItemStash ?? [];

        var stashHeaderRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        stashHeaderRow.AddThemeConstantOverride("separation", 12);
        _contentHost.AddChild(stashHeaderRow);

        var stashTitle = new Label
        {
            Text = $"CYBERNETIC GEAR STASH  ({stash.Count})",
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(stashTitle, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        stashHeaderRow.AddChild(stashTitle);

        var stashHint = new Label
        {
            Text = _selectedStashItem.HasValue
                ? "SELECT AN ELIGIBLE TARGET SLOT BELOW OR IN THE DECK TAB"
                : "SELECT AN ITEM MODULE TO MOUNT ON COMMANDER, UNIT, OR BANNER"
        };
        AstralUiKit.StyleMonoLabel(
            stashHint,
            10,
            _selectedStashItem.HasValue ? AstralPalette.AccentBrass : AstralPalette.TextDim,
            bold: true,
            letterSpacing: 1);
        stashHeaderRow.AddChild(stashHint);

        if (stash.Count == 0)
        {
            _contentHost.AddChild(BuildEmptyTray("No unequipped cybernetic gear in stash. Loot modules from Elite encounters and Void Markets."));
        }
        else
        {
            var stashGrid = new GridContainer
            {
                Columns = 3,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            stashGrid.AddThemeConstantOverride("h_separation", 12);
            stashGrid.AddThemeConstantOverride("v_separation", 12);
            _contentHost.AddChild(stashGrid);

            for (int i = 0; i < stash.Count; i++)
            {
                int index = i;
                ItemDefId itemId = stash[i];
                stashGrid.AddChild(BuildStashItemCard(itemId, index, snapshot, catalog));
            }
        }

        // Direct Unit / Banner Loadout Table inside Armory Tab
        List<RunCardSnapshot> equippableCards = snapshot.Deck
            .Where(c => c.CardType is CardType.Unit or CardType.Banner)
            .ToList();

        if (equippableCards.Count > 0)
        {
            var unitsHdr = new Label
            {
                Text = $"UNIT & BANNER GEAR SLOTS  ({equippableCards.Count} DEPLOYABLES)"
            };
            AstralUiKit.StyleMonoLabel(unitsHdr, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
            _contentHost.AddChild(unitsHdr);

            var targetsGrid = new GridContainer
            {
                Columns = 2,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            targetsGrid.AddThemeConstantOverride("h_separation", 12);
            targetsGrid.AddThemeConstantOverride("v_separation", 10);
            _contentHost.AddChild(targetsGrid);

            foreach (RunCardSnapshot card in equippableCards)
            {
                targetsGrid.AddChild(BuildArmoryTargetRow(card, catalog));
            }
        }
    }

    private void PopulateRelicsTab(RunSnapshot snapshot)
    {
        if (_contentHost is null)
        {
            return;
        }

        if (snapshot.Relics.Count == 0)
        {
            _contentHost.AddChild(BuildEmptyTray("No relics recovered yet during this expedition."));
            return;
        }

        var grid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", 12);
        _contentHost.AddChild(grid);

        foreach (RelicDefinition relic in snapshot.Relics)
        {
            grid.AddChild(BuildRelicCard(relic));
        }
    }

    private PanelContainer BuildCommanderArmoryPanel(RunSnapshot snapshot, IContentCatalog catalog)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f));

        var margin = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        shell.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 16);
        margin.AddChild(row);

        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(68f, 68f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        row.AddChild(portraitFrame);

        var portraitPad = new MarginContainer();
        portraitPad.AddThemeConstantOverride("margin_left", 4);
        portraitPad.AddThemeConstantOverride("margin_right", 4);
        portraitPad.AddThemeConstantOverride("margin_top", 4);
        portraitPad.AddThemeConstantOverride("margin_bottom", 4);
        portraitFrame.AddChild(portraitPad);

        Texture2D? portrait = catalog.Commanders.TryGetValue(snapshot.CommanderId, out CommanderDefinition? cmd)
            ? ArtRegistry.GetUnitPortrait(cmd.UnitDefId)
            : null;

        if (portrait is not null)
        {
            portraitPad.AddChild(new TextureRect
            {
                Texture = portrait,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
            });
        }
        else
        {
            var initialLbl = new Label
            {
                Text = snapshot.CommanderName.Length > 0 ? snapshot.CommanderName[0].ToString() : "?",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            AstralUiKit.StyleDisplayLabel(initialLbl, 24, AstralPalette.AccentBrass, bold: true);
            portraitPad.AddChild(initialLbl);
        }

        var infoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        infoCol.AddThemeConstantOverride("separation", 6);
        row.AddChild(infoCol);

        IReadOnlyList<ItemDefId> equipped = snapshot.CommanderEquippedItemIds ?? [];
        var hdrRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        hdrRow.AddThemeConstantOverride("separation", 10);
        infoCol.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = $"{snapshot.CommanderName}  —  {snapshot.CommanderTitle}",
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 16, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var slotCountLbl = new Label
        {
            Text = $"COMMANDER SLOTS  {equipped.Count} / {RunAggregate.MaxItemsPerUnit}",
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        AstralUiKit.StyleMonoLabel(slotCountLbl, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        hdrRow.AddChild(slotCountLbl);

        var slotsFlow = new HFlowContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        slotsFlow.AddThemeConstantOverride("h_separation", 8);
        slotsFlow.AddThemeConstantOverride("v_separation", 6);
        infoCol.AddChild(slotsFlow);

        foreach (ItemDefId itemId in equipped)
        {
            slotsFlow.AddChild(CreateEquippedItemButton(
                itemId,
                catalog,
                () => UnequipItemFromCommanderRequested?.Invoke(itemId)));
        }

        if (_selectedStashItem.HasValue && equipped.Count < RunAggregate.MaxItemsPerUnit)
        {
            ItemDefId selectedId = _selectedStashItem.Value;
            Button equipBtn = CreateEquipConfirmButton("+ EQUIP TO COMMANDER", selectedId, snapshot.CommanderName, catalog);
            equipBtn.Pressed += () => EquipItemOnCommanderRequested?.Invoke(selectedId);
            slotsFlow.AddChild(equipBtn);
        }
        else if (equipped.Count == 0)
        {
            var emptyLbl = new Label { Text = "NO GEAR EQUIPPED — SELECT STASH MODULE BELOW TO MOUNT" };
            AstralUiKit.StyleMonoLabel(emptyLbl, 10, AstralPalette.TextDim, bold: false, letterSpacing: 1);
            slotsFlow.AddChild(emptyLbl);
        }

        return panel;
    }

    private PanelContainer BuildStashItemCard(
        ItemDefId itemId,
        int index,
        RunSnapshot snapshot,
        IContentCatalog catalog)
    {
        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;
        string name = item?.Name ?? itemId.Value;
        ItemRarity rarity = item?.Rarity ?? ItemRarity.Common;
        Color rarityColor = AstralUiKit.ForItemRarity(rarity);
        bool isSelected = _selectedStashItem == itemId && _selectedStashIndex == index;

        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 126f)
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                isSelected ? AstralPalette.AccentBrass : AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(isSelected ? AstralPalette.AccentBrass : rarityColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 6);
        margin.AddChild(col);

        var topRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        topRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(topRow);

        var rarityLbl = new Label
        {
            Text = $"{rarity.ToString().ToUpperInvariant()} MODULE",
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        topRow.AddChild(rarityLbl);

        if (isSelected)
        {
            var armedLbl = new Label { Text = "ARMED" };
            AstralUiKit.StyleMonoLabel(armedLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
            topRow.AddChild(armedLbl);
        }

        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(
            item?.Description ?? "Cybernetic combat module.",
            fontSize: 12,
            baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        string statSummary = BuildItemStatSummary(item);
        if (!string.IsNullOrEmpty(statSummary))
        {
            var statsLbl = new Label
            {
                Text = statSummary,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 10, AstralPalette.TextMuted);
            col.AddChild(statsLbl);
        }

        Button actionBtn = isSelected
            ? AstralUiKit.CreatePrimaryButton("SELECTED — CLICK TO CANCEL", minHeight: 30f, fontSize: 11)
            : AstralUiKit.CreateSecondaryButton("SELECT TO EQUIP", minHeight: 30f, fontSize: 11);
        actionBtn.Pressed += () =>
        {
            if (_selectedStashItem == itemId && _selectedStashIndex == index)
            {
                _selectedStashItem = null;
                _selectedStashIndex = null;
            }
            else
            {
                _selectedStashItem = itemId;
                _selectedStashIndex = index;
            }

            PopulateDeck(snapshot, catalog);
        };
        col.AddChild(actionBtn);

        return panel;
    }

    private PanelContainer BuildArmoryTargetRow(RunCardSnapshot card, IContentCatalog catalog)
    {
        IReadOnlyList<ItemDefId> equipped = card.EquippedItemIds ?? [];
        bool canEquip = _selectedStashItem.HasValue && equipped.Count < RunAggregate.MaxItemsPerUnit;

        var panel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                canEquip ? AstralPalette.AccentBrass : AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 6));

        var shell = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.ForCardType(card.CardType), 2.0f));

        var margin = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 8);
        margin.AddChild(col);

        var hdrRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        string displayName = card.UpgradeLevel > 0 ? $"{card.Name} +{card.UpgradeLevel}" : card.Name;
        var nameLbl = new Label
        {
            Text = displayName,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        var slotsLbl = new Label
        {
            Text = $"{card.CardType.ToString().ToUpperInvariant()}  ·  SLOTS {equipped.Count}/{RunAggregate.MaxItemsPerUnit}"
        };
        AstralUiKit.StyleMonoLabel(slotsLbl, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        hdrRow.AddChild(slotsLbl);

        var gearFlow = new HFlowContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        gearFlow.AddThemeConstantOverride("h_separation", 6);
        gearFlow.AddThemeConstantOverride("v_separation", 6);
        col.AddChild(gearFlow);

        int runCardId = card.RunCardId;
        foreach (ItemDefId itemId in equipped)
        {
            gearFlow.AddChild(CreateEquippedItemButton(
                itemId,
                catalog,
                () => UnequipItemFromCardRequested?.Invoke(runCardId, itemId)));
        }

        if (canEquip)
        {
            ItemDefId selectedId = _selectedStashItem!.Value;
            Button equipBtn = CreateEquipConfirmButton("+ EQUIP", selectedId, card.Name, catalog);
            equipBtn.Pressed += () => EquipItemOnCardRequested?.Invoke(runCardId, selectedId);
            gearFlow.AddChild(equipBtn);
        }
        else if (equipped.Count == 0)
        {
            var emptyLbl = new Label { Text = "OPEN SLOTS" };
            AstralUiKit.StyleMonoLabel(emptyLbl, 10, AstralPalette.TextDim);
            gearFlow.AddChild(emptyLbl);
        }

        return panel;
    }

    private PanelContainer BuildDeckCardTile(RunCardSnapshot card, IContentCatalog catalog)
    {
        Color typeColor = AstralPalette.ForCardType(card.CardType);
        Color rarityColor = AstralUiKit.ForCardRarity(card.Rarity);
        bool isHeroic = card.Rarity == CardRarity.Heroic;
        bool isUpgraded = card.UpgradeLevel > 0;
        bool isEnchanted = card.EnchantmentId.HasValue && !string.IsNullOrEmpty(card.EnchantmentName);

        Color topStripColor = isHeroic ? AstralPalette.AccentBrass : typeColor;

        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(216f, 240f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8));

        var shell = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);

        // Thin 2px top rarity/type indicator strip
        shell.AddChild(AstralUiKit.CreateAccentStrip(topStripColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);

        // Top Mono Telemetry Row (Cost + Type + Rarity + Upgrade)
        var topRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        topRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(topRow);

        string costText = card.IsXCost
            ? (isUpgraded ? $"X+{card.UpgradeLevel} EN" : "X EN")
            : $"{card.EffectiveCost} EN";
        var costLbl = new Label { Text = costText };
        AstralUiKit.StyleMonoLabel(costLbl, 11, AstralPalette.AccentBrass, bold: true);
        topRow.AddChild(costLbl);

        topRow.AddChild(AstralUiKit.CreateVerticalRule(12f));

        var typeLbl = new Label
        {
            Text = card.CardType.ToString().ToUpperInvariant(),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(typeLbl, 10, typeColor, bold: true, letterSpacing: 1);
        topRow.AddChild(typeLbl);

        if (card.Rarity != CardRarity.Common)
        {
            var rarityLbl = new Label { Text = card.Rarity.ToString().ToUpperInvariant() };
            AstralUiKit.StyleMonoLabel(rarityLbl, 9, rarityColor, bold: true, letterSpacing: 1);
            topRow.AddChild(rarityLbl);
        }

        if (isUpgraded)
        {
            var upgLbl = new Label { Text = $"+{card.UpgradeLevel}" };
            AstralUiKit.StyleMonoLabel(upgLbl, 10, AstralPalette.AccentBrassBright, bold: true);
            topRow.AddChild(upgLbl);
        }

        // Framed Portrait + Unit Stats Strip for Units / Banners
        if (catalog.Cards.TryGetValue(card.CardDefId, out CardDefinition? def) && def.DeployUnitDefId.HasValue)
        {
            Texture2D? portrait = ArtRegistry.GetUnitPortrait(def.DeployUnitDefId.Value);
            catalog.Units.TryGetValue(def.DeployUnitDefId.Value, out UnitDefinition? unitDef);

            if (portrait is not null || unitDef is not null)
            {
                var unitInset = new PanelContainer
                {
                    MouseFilter = MouseFilterEnum.Ignore,
                    SizeFlagsHorizontal = SizeFlags.ExpandFill
                };
                unitInset.AddThemeStyleboxOverride(
                    "panel",
                    AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
                col.AddChild(unitInset);

                var unitPad = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
                unitPad.AddThemeConstantOverride("margin_left", 6);
                unitPad.AddThemeConstantOverride("margin_right", 6);
                unitPad.AddThemeConstantOverride("margin_top", 5);
                unitPad.AddThemeConstantOverride("margin_bottom", 5);
                unitInset.AddChild(unitPad);

                var unitRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
                unitRow.AddThemeConstantOverride("separation", 8);
                unitPad.AddChild(unitRow);

                if (portrait is not null)
                {
                    unitRow.AddChild(new TextureRect
                    {
                        Texture = portrait,
                        CustomMinimumSize = new Vector2(44f, 44f),
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                        MouseFilter = MouseFilterEnum.Ignore
                    });
                }

                if (unitDef is not null)
                {
                    UnitStats s = unitDef.BaseStats.WithCardUpgradeBonus(card.UpgradeLevel);
                    var statsCol = new VBoxContainer
                    {
                        SizeFlagsHorizontal = SizeFlags.ExpandFill,
                        SizeFlagsVertical = SizeFlags.ShrinkCenter,
                        MouseFilter = MouseFilterEnum.Ignore
                    };
                    statsCol.AddThemeConstantOverride("separation", 2);
                    unitRow.AddChild(statsCol);

                    var primaryStatsLbl = new Label
                    {
                        Text = $"HP {s.MaxHp}  ·  ATK {s.Attack}",
                        MouseFilter = MouseFilterEnum.Ignore
                    };
                    AstralUiKit.StyleMonoLabel(primaryStatsLbl, 10, AstralPalette.TextPrimary, bold: true);
                    statsCol.AddChild(primaryStatsLbl);

                    var secondaryStatsLbl = new Label
                    {
                        Text = $"FLX {s.Flux}  ·  ARM {s.Armor}  ·  RNG {s.Range}",
                        MouseFilter = MouseFilterEnum.Ignore
                    };
                    AstralUiKit.StyleMonoLabel(secondaryStatsLbl, 9, AstralPalette.TextDim);
                    statsCol.AddChild(secondaryStatsLbl);
                }
            }
        }

        // Card Name
        string displayName = isUpgraded ? $"{card.Name} +{card.UpgradeLevel}" : card.Name;
        var nameLbl = new Label
        {
            Text = displayName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(
            nameLbl,
            15,
            isHeroic ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary,
            bold: true);
        col.AddChild(nameLbl);

        // Description (clickable glossary keywords)
        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Description, 12, AstralPalette.TextSecondary);
        col.AddChild(descRich);

        // Enchantment Inset Tray
        if (isEnchanted)
        {
            var enchPanel = new PanelContainer { MouseFilter = MouseFilterEnum.Pass };
            enchPanel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
            col.AddChild(enchPanel);

            var enchShell = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
            enchShell.AddThemeConstantOverride("separation", 0);
            enchPanel.AddChild(enchShell);
            enchShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.FluxViolet, 2.0f, vertical: true));

            var enchMargin = new MarginContainer
            {
                MouseFilter = MouseFilterEnum.Pass,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            enchMargin.AddThemeConstantOverride("margin_left", 8);
            enchMargin.AddThemeConstantOverride("margin_right", 8);
            enchMargin.AddThemeConstantOverride("margin_top", 5);
            enchMargin.AddThemeConstantOverride("margin_bottom", 5);
            enchShell.AddChild(enchMargin);

            var enchCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
            enchCol.AddThemeConstantOverride("separation", 2);
            enchMargin.AddChild(enchCol);

            var enchNameLbl = new Label { Text = (card.EnchantmentName ?? string.Empty).ToUpperInvariant() };
            AstralUiKit.StyleMonoLabel(enchNameLbl, 10, AstralPalette.FluxViolet, bold: true, letterSpacing: 1);
            enchCol.AddChild(enchNameLbl);

            if (!string.IsNullOrEmpty(card.EnchantmentDescription))
            {
                var enchDescRich = new GlossaryRichText { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                enchDescRich.SetGlossaryText(card.EnchantmentDescription, 11, AstralPalette.TextPrimary);
                enchCol.AddChild(enchDescRich);
            }
        }

        // Gear Slots for Units & Banners
        if (card.CardType is CardType.Unit or CardType.Banner)
        {
            IReadOnlyList<ItemDefId> equipped = card.EquippedItemIds ?? [];
            bool canEquip = _selectedStashItem.HasValue && equipped.Count < RunAggregate.MaxItemsPerUnit;

            col.AddChild(new HSeparator());

            var gearHdr = new Label
            {
                Text = $"GEAR SLOTS  {equipped.Count}/{RunAggregate.MaxItemsPerUnit}"
            };
            AstralUiKit.StyleMonoLabel(gearHdr, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
            col.AddChild(gearHdr);

            if (equipped.Count > 0 || canEquip)
            {
                var gearFlow = new HFlowContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                gearFlow.AddThemeConstantOverride("h_separation", 6);
                gearFlow.AddThemeConstantOverride("v_separation", 4);
                col.AddChild(gearFlow);

                int runCardId = card.RunCardId;
                foreach (ItemDefId itemId in equipped)
                {
                    gearFlow.AddChild(CreateEquippedItemButton(
                        itemId,
                        catalog,
                        () => UnequipItemFromCardRequested?.Invoke(runCardId, itemId)));
                }

                if (canEquip)
                {
                    ItemDefId selectedId = _selectedStashItem!.Value;
                    Button equipBtn = CreateEquipConfirmButton("+ EQUIP", selectedId, card.Name, catalog);
                    equipBtn.Pressed += () => EquipItemOnCardRequested?.Invoke(runCardId, selectedId);
                    gearFlow.AddChild(equipBtn);
                }
            }
            else
            {
                var emptyGearLbl = new Label { Text = "NO GEAR MOUNTED" };
                AstralUiKit.StyleMonoLabel(emptyGearLbl, 10, AstralPalette.TextDim);
                col.AddChild(emptyGearLbl);
            }
        }

        return panel;
    }

    private static PanelContainer BuildRelicCard(RelicDefinition relic)
    {
        Color rarityColor = ForRelicRarity(relic.Rarity);

        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 116f),
            MouseFilter = MouseFilterEnum.Pass,
            TooltipText = $"{relic.Name} [{relic.Rarity}]\n{relic.Description}"
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var shell = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        shell.AddThemeConstantOverride("separation", 0);
        panel.AddChild(shell);
        shell.AddChild(AstralUiKit.CreateAccentStrip(rarityColor, 2.0f));

        var margin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 6);
        margin.AddChild(col);

        var topRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        topRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(topRow);

        var rarityLbl = new Label
        {
            Text = $"{relic.Rarity.ToString().ToUpperInvariant()} RELIC",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, rarityColor, bold: true, letterSpacing: 1);
        topRow.AddChild(rarityLbl);

        var factionLbl = new Label
        {
            Text = AstralPalette.FormatFactionLabel(relic.FactionTag),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(factionLbl, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        topRow.AddChild(factionLbl);

        var nameLbl = new Label
        {
            Text = relic.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 15, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(relic.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        return panel;
    }

    private static PanelContainer BuildEmptyTray(string message)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 84f)
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 16);
        margin.AddThemeConstantOverride("margin_bottom", 16);
        panel.AddChild(margin);

        var lbl = new Label
        {
            Text = message,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(lbl, 13, AstralPalette.TextMuted);
        margin.AddChild(lbl);

        return panel;
    }

    private static Button CreateEquippedItemButton(ItemDefId itemId, IContentCatalog catalog, Action onUnequip)
    {
        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;
        string name = item?.Name ?? itemId.Value;

        Button btn = AstralUiKit.CreateGhostButton($"⚙ {name}  [×]", minHeight: 28f, fontSize: 10);
        btn.TooltipText = item is not null
            ? $"{item.Name} ({item.Rarity})\n{item.Description}\nClick to unequip to stash."
            : $"{itemId.Value}\nClick to unequip to stash.";
        btn.Pressed += onUnequip;
        return btn;
    }

    private static Button CreateEquipConfirmButton(string text, ItemDefId itemId, string targetName, IContentCatalog catalog)
    {
        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;
        Button btn = AstralUiKit.CreatePrimaryButton(text, minHeight: 28f, fontSize: 11);
        btn.TooltipText = item is not null
            ? $"Equip {item.Name} onto {targetName}\n{item.Description}"
            : $"Equip {itemId.Value} onto {targetName}";
        return btn;
    }

    private static void AddSummaryCell(HBoxContainer strip, string eyebrow, string value, Color valueColor)
    {
        VBoxContainer cell = AstralUiKit.CreateTelemetryCell(eyebrow, value, out _, valueColor, valueFontSize: 13);
        strip.AddChild(cell);
    }

    private static string BuildItemStatSummary(ItemDefinition? item)
    {
        if (item is null)
        {
            return string.Empty;
        }

        var parts = new List<string>();
        if (item.BonusMaxHp != 0) parts.Add($"+{item.BonusMaxHp} HP");
        if (item.BonusAttack != 0) parts.Add($"+{item.BonusAttack} ATK");
        if (item.BonusFlux != 0) parts.Add($"+{item.BonusFlux} FLX");
        if (item.BonusArmor != 0) parts.Add($"+{item.BonusArmor} ARM");
        if (item.StartingShield != 0) parts.Add($"+{item.StartingShield} SHD");
        if (item.BonusHaste > 0.0) parts.Add($"+{item.BonusHaste:0.##} HST");
        if (item.BonusCritChance > 0.0) parts.Add($"+{item.BonusCritChance * 100:0}% CRIT");
        if (item.BonusLeech > 0.0) parts.Add($"+{item.BonusLeech * 100:0}% LCH");
        return string.Join(" · ", parts);
    }

    private static Color ForRelicRarity(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Starter => AstralPalette.TextDim,
        RelicRarity.Common => AstralPalette.TextSecondary,
        RelicRarity.Rare => AstralPalette.PlayerAccent,
        RelicRarity.Boss => AstralPalette.AccentBrass,
        _ => AstralPalette.HairlineStrong
    };

    private void ReconcileSelectedStashItem(RunSnapshot snapshot)
    {
        if (!_selectedStashItem.HasValue)
        {
            _selectedStashIndex = null;
            return;
        }

        IReadOnlyList<ItemDefId>? stash = snapshot.ItemStash;
        if (stash is null || stash.Count == 0)
        {
            _selectedStashItem = null;
            _selectedStashIndex = null;
            return;
        }

        ItemDefId selectedId = _selectedStashItem.Value;
        if (_selectedStashIndex.HasValue
            && _selectedStashIndex.Value >= 0
            && _selectedStashIndex.Value < stash.Count
            && stash[_selectedStashIndex.Value] == selectedId)
        {
            return;
        }

        int fallbackIndex = -1;
        for (int i = 0; i < stash.Count; i++)
        {
            if (stash[i] == selectedId)
            {
                fallbackIndex = i;
                break;
            }
        }

        if (fallbackIndex >= 0)
        {
            _selectedStashIndex = fallbackIndex;
        }
        else
        {
            _selectedStashItem = null;
            _selectedStashIndex = null;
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

    private void PopulateWardrobeTab(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_contentHost is null)
        {
            return;
        }

        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = _metaProfile.GetEquippedCosmetics(snapshot.CommanderId);

        var headerTray = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        headerTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.EclipseViolet, cornerRadius: 2));
        _contentHost.AddChild(headerTray);

        var hdrMargin = new MarginContainer();
        hdrMargin.AddThemeConstantOverride("margin_left", 16);
        hdrMargin.AddThemeConstantOverride("margin_right", 16);
        hdrMargin.AddThemeConstantOverride("margin_top", 12);
        hdrMargin.AddThemeConstantOverride("margin_bottom", 12);
        headerTray.AddChild(hdrMargin);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 16);
        hdrMargin.AddChild(hdrRow);

        var infoCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        infoCol.AddThemeConstantOverride("separation", 4);
        hdrRow.AddChild(infoCol);

        var titleLbl = new Label { Text = $"{snapshot.CommanderName.ToUpperInvariant()} — HERO COSMETIC WARDROBE" };
        AstralUiKit.StyleDisplayLabel(titleLbl, 16, AstralPalette.TextPrimary, bold: true);
        infoCol.AddChild(titleLbl);

        var subLbl = new Label
        {
            Text = "Pure visual trophies earned on top of Elite & Boss rewards. Zero combat stats — updates your 3D Commander standee live."
        };
        AstralUiKit.StyleBodyLabel(subLbl, 12, AstralPalette.TextSecondary);
        infoCol.AddChild(subLbl);

        foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
        {
            string eqName = equipped.TryGetValue(slot, out CosmeticDefId eqId) && catalog.Cosmetics.TryGetValue(eqId, out HeroCosmeticDefinition? eqDef)
                ? eqDef.Name
                : "NONE";
            hdrRow.AddChild(AstralUiKit.CreateTelemetryCell(
                slot.ToString().ToUpperInvariant(),
                eqName,
                out _,
                eqName == "NONE" ? AstralPalette.TextMuted : AstralPalette.AccentBrass,
                valueFontSize: 12));
        }

        foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
        {
            List<HeroCosmeticDefinition> slotItems = catalog.Cosmetics.Values
                .Where(c => c.Slot == slot)
                .OrderBy(c => _metaProfile.IsCosmeticUnlocked(c.Id) ? 0 : 1)
                .ThenByDescending(c => c.Rarity)
                .ThenBy(c => c.Name, StringComparer.Ordinal)
                .ToList();

            var slotHdr = new Label { Text = $"{slot.ToString().ToUpperInvariant()} SLOT ({slotItems.Count(c => _metaProfile.IsCosmeticUnlocked(c.Id))}/{slotItems.Count} UNLOCKED)" };
            AstralUiKit.StyleMonoLabel(slotHdr, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
            _contentHost.AddChild(slotHdr);

            var grid = new GridContainer { Columns = 2, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            grid.AddThemeConstantOverride("h_separation", 10);
            grid.AddThemeConstantOverride("v_separation", 10);
            _contentHost.AddChild(grid);

            equipped.TryGetValue(slot, out CosmeticDefId activeSlotId);

            foreach (HeroCosmeticDefinition cos in slotItems)
            {
                bool unlocked = _metaProfile.IsCosmeticUnlocked(cos.Id);
                bool isEq = unlocked && activeSlotId == cos.Id;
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
                        shadowSize: isEq ? 10 : 4));
                grid.AddChild(card);

                var cMargin = new MarginContainer();
                cMargin.AddThemeConstantOverride("margin_left", 12);
                cMargin.AddThemeConstantOverride("margin_right", 12);
                cMargin.AddThemeConstantOverride("margin_top", 10);
                cMargin.AddThemeConstantOverride("margin_bottom", 10);
                card.AddChild(cMargin);

                var row = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                row.AddThemeConstantOverride("separation", 10);
                cMargin.AddChild(row);

                var swatch = new ColorRect
                {
                    Color = primary,
                    CustomMinimumSize = new Vector2(8f, 44f),
                    SizeFlagsVertical = SizeFlags.ExpandFill
                };
                row.AddChild(swatch);

                var textCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
                textCol.AddThemeConstantOverride("separation", 3);
                row.AddChild(textCol);

                var nameLbl = new Label { Text = $"{cos.Name}  [{cos.Rarity.ToString().ToUpperInvariant()}]" };
                AstralUiKit.StyleDisplayLabel(nameLbl, 13, unlocked ? AstralPalette.TextPrimary : AstralPalette.TextMuted, bold: true);
                textCol.AddChild(nameLbl);

                var descLbl = new Label
                {
                    Text = unlocked ? cos.Description : $"LOCKED — {cos.SourceHint}",
                    AutowrapMode = TextServer.AutowrapMode.WordSmart
                };
                AstralUiKit.StyleBodyLabel(descLbl, 11, unlocked ? AstralPalette.TextSecondary : AstralPalette.TextDim);
                textCol.AddChild(descLbl);

                if (unlocked)
                {
                    Button btn = isEq
                        ? AstralUiKit.CreateSecondaryButton("UNEQUIP", minHeight: 32f, fontSize: 10)
                        : AstralUiKit.CreatePrimaryButton("EQUIP", minHeight: 32f, fontSize: 10);
                    btn.CustomMinimumSize = new Vector2(92f, 32f);
                    btn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                    CosmeticDefId cid = cos.Id;
                    CosmeticSlot cslot = cos.Slot;
                    btn.Pressed += () =>
                    {
                        CosmeticDefId? nextVal = isEq ? null : cid;
                        _metaProfile = _metaProfile.EquipCosmetic(snapshot.CommanderId, cslot, nextVal);
                        EquipCosmeticRequested?.Invoke(snapshot.CommanderId, cslot, nextVal);
                        PopulateDeck(snapshot, catalog);
                    };
                    row.AddChild(btn);
                }
            }
        }
    }
}
