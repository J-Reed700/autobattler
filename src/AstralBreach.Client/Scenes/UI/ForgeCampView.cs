using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Forge Camp screen offering 3 distinct actions: Repair Hull (+30% Max HP),
/// Upgrade Schematic (-1 Energy cost / X+1 for X-Cost), and Enchant Chassis (bind a Forge Enchantment to a Unit/Banner card).
/// </summary>
public sealed partial class ForgeCampView : Control
{
    private enum ForgeTab
    {
        Rest = 0,
        Upgrade = 1,
        Enchant = 2
    }

    private IContentCatalog? _catalog;
    private RunSnapshot? _snapshot;
    private bool _uiBuilt;

    private int? _selectedUpgradeCardId;
    private int? _selectedEnchantCardId;
    private EnchantmentDefId? _selectedEnchantmentId;

    private Label? _hpStatusLabel;
    private Label? _salvageStatusLabel;
    private Button? _restTabBtn;
    private Button? _upgradeTabBtn;
    private Button? _enchantTabBtn;

    private Control? _restView;
    private Label? _restDetailLabel;
    private Button? _restActionBtn;

    private Control? _upgradeView;
    private GridContainer? _upgradeGrid;
    private Label? _upgradeEmptyLabel;
    private Label? _upgradeSummaryLabel;
    private Button? _applyUpgradeBtn;

    private Control? _enchantView;
    private VBoxContainer? _enchantCardsList;
    private VBoxContainer? _enchantmentsList;
    private Label? _enchantSummaryLabel;
    private Button? _applyEnchantBtn;

    private readonly Dictionary<int, PanelContainer> _upgradeCardPanels = [];
    private readonly Dictionary<int, Button> _upgradeCardSelectBtns = [];
    private readonly Dictionary<int, PanelContainer> _enchantCardPanels = [];
    private readonly Dictionary<int, Button> _enchantCardSelectBtns = [];
    private readonly Dictionary<EnchantmentDefId, PanelContainer> _enchantmentPanels = [];
    private readonly Dictionary<EnchantmentDefId, Button> _enchantmentSelectBtns = [];

    public event Action? RestRequested;
    public event Action<int>? UpgradeCardRequested;
    public event Action<int, EnchantmentDefId>? EnchantCardRequested;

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
        _selectedUpgradeCardId = null;
        _selectedEnchantCardId = null;
        _selectedEnchantmentId = null;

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

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            "bg_forge_camp",
            AstralPalette.VoidBg,
            scrimAlpha: 0.78f);
        AddChild(backdrop);

        var outerMargin = new MarginContainer();
        outerMargin.SetAnchorsPreset(LayoutPreset.FullRect);
        outerMargin.AddThemeConstantOverride("margin_left", 48);
        outerMargin.AddThemeConstantOverride("margin_right", 48);
        outerMargin.AddThemeConstantOverride("margin_top", 28);
        outerMargin.AddThemeConstantOverride("margin_bottom", 28);
        AddChild(outerMargin);

        var mainPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        mainPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.Hairline, 3, 1, 16));
        outerMargin.AddChild(mainPanel);

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        mainPanel.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        // Matte Header Bar
        var headerBar = new PanelContainer();
        headerBar.AddThemeStyleboxOverride("panel", CreateHeaderBarStyle());
        shellCol.AddChild(headerBar);

        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 16);
        headerBar.AddChild(headerRow);

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);
        headerRow.AddChild(titleCol);

        titleCol.AddChild(AstralUiKit.CreateSectionHeader("ORBITAL SMITHY", "ASTRAL FORGE CAMP", AstralPalette.AccentBrass));

        var subtitleLbl = new Label
        {
            Text = "Choose one forge operation before charting your next sector jump.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 12, AstralPalette.TextMuted);
        titleCol.AddChild(subtitleLbl);

        // Clean HP & Salvage Telemetry Cells
        headerRow.AddChild(WrapTelemetryTray("HULL HP", "75/75", out _hpStatusLabel, AstralPalette.HpGreen));
        headerRow.AddChild(AstralUiKit.CreateVerticalRule(30f));
        headerRow.AddChild(WrapTelemetryTray("SALVAGE", "80 ◈", out _salvageStatusLabel, AstralPalette.AccentBrass));

        // Body Container
        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 24);
        bodyMargin.AddThemeConstantOverride("margin_right", 24);
        bodyMargin.AddThemeConstantOverride("margin_top", 16);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 20);
        shellCol.AddChild(bodyMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        bodyMargin.AddChild(rootCol);

        // Sleek 3-Segment Horizontal Tab Bar
        var tabRow = new HBoxContainer();
        tabRow.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(tabRow);

        _restTabBtn = CreateTabButton("REPAIR HULL", "Restore +30% Max HP");
        _restTabBtn.Pressed += () => SwitchTab(ForgeTab.Rest);
        tabRow.AddChild(_restTabBtn);

        _upgradeTabBtn = CreateTabButton("UPGRADE SCHEMATIC", "Reduce card Energy cost by 1");
        _upgradeTabBtn.Pressed += () => SwitchTab(ForgeTab.Upgrade);
        tabRow.AddChild(_upgradeTabBtn);

        _enchantTabBtn = CreateTabButton("ENCHANT CHASSIS", "Bind a Forge Enchantment to a Unit/Banner");
        _enchantTabBtn.Pressed += () => SwitchTab(ForgeTab.Enchant);
        tabRow.AddChild(_enchantTabBtn);

        // Workspace inset container
        var workspacePanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        workspacePanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        rootCol.AddChild(workspacePanel);

        var wsMargin = new MarginContainer();
        wsMargin.AddThemeConstantOverride("margin_left", 22);
        wsMargin.AddThemeConstantOverride("margin_right", 22);
        wsMargin.AddThemeConstantOverride("margin_top", 20);
        wsMargin.AddThemeConstantOverride("margin_bottom", 20);
        workspacePanel.AddChild(wsMargin);

        var wsStack = new Control
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        wsMargin.AddChild(wsStack);

        BuildRestTab(wsStack);
        BuildUpgradeTab(wsStack);
        BuildEnchantTab(wsStack);

        SwitchTab(ForgeTab.Rest);
    }

    private void BuildRestTab(Control parent)
    {
        var center = new CenterContainer();
        center.SetAnchorsPreset(LayoutPreset.FullRect);
        parent.AddChild(center);
        _restView = center;

        var repairCard = new PanelContainer { CustomMinimumSize = new Vector2(560f, 0f) };
        repairCard.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 12));
        center.AddChild(repairCard);

        var cardStack = new VBoxContainer();
        cardStack.AddThemeConstantOverride("separation", 0);
        repairCard.AddChild(cardStack);
        cardStack.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.HpGreen, 2f));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 28);
        margin.AddThemeConstantOverride("margin_right", 28);
        margin.AddThemeConstantOverride("margin_top", 24);
        margin.AddThemeConstantOverride("margin_bottom", 26);
        cardStack.AddChild(margin);

        var box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 14);
        margin.AddChild(box);

        var eyebrow = new Label
        {
            Text = "FIELD MAINTENANCE",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.HpGreen, 10);
        box.AddChild(eyebrow);

        var hdr = new Label
        {
            Text = "HULL REPAIR BAY",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(hdr, 22, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        box.AddChild(hdr);

        box.AddChild(new HSeparator());

        _restDetailLabel = new Label
        {
            Text = "",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_restDetailLabel, 15, AstralPalette.TextSecondary);
        box.AddChild(_restDetailLabel);

        _restActionBtn = AstralUiKit.CreatePrimaryButton("REPAIR HULL", minHeight: 46f, fontSize: 14);
        _restActionBtn.CustomMinimumSize = new Vector2(260f, 46f);
        _restActionBtn.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _restActionBtn.Pressed += () => RestRequested?.Invoke();
        box.AddChild(_restActionBtn);
    }

    private void BuildUpgradeTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _upgradeView = col;

        var hdr = new Label
        {
            Text = "SELECT AN UNUPGRADED SCHEMATIC TO UPGRADE (-1 ENERGY COST)",
            HorizontalAlignment = HorizontalAlignment.Left
        };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        _upgradeEmptyLabel = new Label
        {
            Text = "All cards in your deck are already upgraded.",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(_upgradeEmptyLabel, 14, AstralPalette.TextMuted);
        col.AddChild(_upgradeEmptyLabel);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        col.AddChild(scroll);

        _upgradeGrid = new GridContainer
        {
            Columns = 4,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _upgradeGrid.AddThemeConstantOverride("h_separation", 12);
        _upgradeGrid.AddThemeConstantOverride("v_separation", 12);
        scroll.AddChild(_upgradeGrid);

        // Bottom Confirm Bar
        var footerRow = new HBoxContainer();
        footerRow.AddThemeConstantOverride("separation", 16);
        col.AddChild(footerRow);

        _upgradeSummaryLabel = new Label
        {
            Text = "Select an unupgraded schematic to upgrade.",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(_upgradeSummaryLabel, 13, AstralPalette.TextMuted);
        footerRow.AddChild(_upgradeSummaryLabel);

        _applyUpgradeBtn = AstralUiKit.CreatePrimaryButton("UPGRADE SCHEMATIC", minHeight: 44f, fontSize: 13);
        _applyUpgradeBtn.CustomMinimumSize = new Vector2(236f, 44f);
        _applyUpgradeBtn.Disabled = true;
        _applyUpgradeBtn.Pressed += OnApplyUpgradePressed;
        footerRow.AddChild(_applyUpgradeBtn);
    }

    private void BuildEnchantTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _enchantView = col;

        var splitRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        splitRow.AddThemeConstantOverride("separation", 20);
        col.AddChild(splitRow);

        // Step 1: Pick Unit/Banner card
        var leftCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        leftCol.AddThemeConstantOverride("separation", 8);
        splitRow.AddChild(leftCol);

        var step1Lbl = new Label { Text = "STEP 1: PICK A UNIT OR BANNER CARD" };
        AstralUiKit.StyleEyebrowLabel(step1Lbl, AstralPalette.TextSecondary, 10);
        leftCol.AddChild(step1Lbl);

        var leftScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        leftCol.AddChild(leftScroll);

        _enchantCardsList = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _enchantCardsList.AddThemeConstantOverride("separation", 8);
        leftScroll.AddChild(_enchantCardsList);

        // Step 2: Pick Enchantment
        var rightCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rightCol.AddThemeConstantOverride("separation", 8);
        splitRow.AddChild(rightCol);

        var step2Lbl = new Label { Text = "STEP 2: PICK A FORGE ENCHANTMENT" };
        AstralUiKit.StyleEyebrowLabel(step2Lbl, AstralPalette.TextSecondary, 10);
        rightCol.AddChild(step2Lbl);

        var rightScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        rightCol.AddChild(rightScroll);

        _enchantmentsList = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _enchantmentsList.AddThemeConstantOverride("separation", 8);
        rightScroll.AddChild(_enchantmentsList);

        // Bottom Confirm Bar
        var footerRow = new HBoxContainer();
        footerRow.AddThemeConstantOverride("separation", 16);
        col.AddChild(footerRow);

        _enchantSummaryLabel = new Label
        {
            Text = "Select a Unit/Banner card and a Forge Enchantment.",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(_enchantSummaryLabel, 13, AstralPalette.TextMuted);
        footerRow.AddChild(_enchantSummaryLabel);

        _applyEnchantBtn = AstralUiKit.CreatePrimaryButton("APPLY ENCHANTMENT", minHeight: 44f, fontSize: 13);
        _applyEnchantBtn.CustomMinimumSize = new Vector2(236f, 44f);
        _applyEnchantBtn.Disabled = true;
        _applyEnchantBtn.Pressed += OnApplyEnchantPressed;
        footerRow.AddChild(_applyEnchantBtn);
    }

    private void SwitchTab(ForgeTab tab)
    {
        if (_restView is not null) _restView.Visible = tab == ForgeTab.Rest;
        if (_upgradeView is not null) _upgradeView.Visible = tab == ForgeTab.Upgrade;
        if (_enchantView is not null) _enchantView.Visible = tab == ForgeTab.Enchant;

        if (_restTabBtn is not null) AstralUiKit.ApplySegmentedState(_restTabBtn, tab == ForgeTab.Rest, AstralPalette.AccentBrass);
        if (_upgradeTabBtn is not null) AstralUiKit.ApplySegmentedState(_upgradeTabBtn, tab == ForgeTab.Upgrade, AstralPalette.AccentBrass);
        if (_enchantTabBtn is not null) AstralUiKit.ApplySegmentedState(_enchantTabBtn, tab == ForgeTab.Enchant, AstralPalette.AccentBrass);
    }

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_hpStatusLabel is not null)
        {
            bool lowHp = snapshot.CurrentHp <= snapshot.MaxHp * 0.35f;
            Color hpColor = lowHp ? AstralPalette.HpRed : AstralPalette.HpGreen;
            _hpStatusLabel.Text = $"{snapshot.CurrentHp}/{snapshot.MaxHp}";
            _hpStatusLabel.AddThemeColorOverride("font_color", hpColor);
        }

        if (_salvageStatusLabel is not null)
        {
            _salvageStatusLabel.Text = $"{snapshot.Salvage} ◈";
        }

        // 1. Rest Tab
        int healAmount = Math.Max(15, (int)Math.Round(snapshot.MaxHp * 0.30));
        int afterHp = Math.Min(snapshot.MaxHp, snapshot.CurrentHp + healAmount);
        int actualGain = Math.Max(0, afterHp - snapshot.CurrentHp);

        if (_restDetailLabel is not null)
        {
            _restDetailLabel.Text =
                $"Forge drones mend your Commander's hull for +30% Max HP (+{healAmount} HP).\n" +
                $"Projected Hull: {snapshot.CurrentHp} → {afterHp} / {snapshot.MaxHp} (+{actualGain} HP)";
        }

        // 2. Upgrade Tab
        if (_upgradeGrid is not null && _upgradeEmptyLabel is not null)
        {
            ClearChildren(_upgradeGrid);
            _upgradeCardPanels.Clear();
            _upgradeCardSelectBtns.Clear();

            List<RunCardSnapshot> unupgraded = snapshot.Deck.Where(c => c.UpgradeLevel == 0).ToList();
            _upgradeEmptyLabel.Visible = unupgraded.Count == 0;

            foreach (RunCardSnapshot card in unupgraded)
            {
                _upgradeGrid.AddChild(BuildUpgradeCardTile(card, catalog));
            }
        }

        RefreshUpgradeSelectionVisuals();

        // 3. Enchant Tab
        PopulateEnchantLists(snapshot, catalog);
        RefreshEnchantSelectionVisuals();
    }

    private PanelContainer BuildUpgradeCardTile(RunCardSnapshot card, IContentCatalog catalog)
    {
        Color typeColor = AstralPalette.ForCardType(card.CardType);
        Color rarityColor = AstralUiKit.ForCardRarity(card.Rarity);
        int runCardId = card.RunCardId;

        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(210f, 248f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeAccentCardStyle(typeColor, selected: false, AstralPalette.SurfaceElevated, 3));

        var stack = new VBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        stack.AddThemeConstantOverride("separation", 0);
        panel.AddChild(stack);
        stack.AddChild(AstralUiKit.CreateAccentStrip(typeColor, 2f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        stack.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddThemeConstantOverride("separation", 7);
        margin.AddChild(col);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(topRow);

        int upgradedCost = Math.Max(0, card.EffectiveCost - 1);
        string costPreview = card.IsXCost ? "X → X+1 ⚡" : $"{card.EffectiveCost} → {upgradedCost} ⚡";
        topRow.AddChild(AstralUiKit.CreateBadge(costPreview, AstralPalette.AccentBrass, 10));

        var spacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        topRow.AddChild(AstralUiKit.CreateBadge(
            card.CardType.ToString().ToUpperInvariant(),
            typeColor,
            9));

        AddFramedCardPortraitIfAvailable(col, card.CardDefId, catalog, 58f, expandHorizontal: true);

        var nameRow = new HBoxContainer();
        nameRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(nameRow);

        var nameLbl = new Label
        {
            Text = $"{card.Name} +1",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        nameRow.AddChild(nameLbl);

        if (card.Rarity != CardRarity.Starter)
        {
            nameRow.AddChild(AstralUiKit.CreateBadge(card.Rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        }

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        if (!string.IsNullOrEmpty(card.EnchantmentName))
        {
            col.AddChild(AstralUiKit.CreateBadge($"✦ {card.EnchantmentName}", AstralPalette.FluxViolet, 9));
        }

        Button selectBtn = AstralUiKit.CreateSecondaryButton("SELECT", minHeight: 32f, fontSize: 11);
        selectBtn.Pressed += () =>
        {
            _selectedUpgradeCardId = runCardId;
            RefreshUpgradeSelectionVisuals();
        };
        col.AddChild(selectBtn);

        _upgradeCardPanels[runCardId] = panel;
        _upgradeCardSelectBtns[runCardId] = selectBtn;
        return panel;
    }

    private void RefreshUpgradeSelectionVisuals()
    {
        foreach ((int cardId, PanelContainer panel) in _upgradeCardPanels)
        {
            bool selected = _selectedUpgradeCardId == cardId;
            panel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeAccentCardStyle(
                    AstralPalette.AccentBrass,
                    selected,
                    selected ? AstralPalette.SurfaceHover : AstralPalette.SurfaceElevated,
                    3));

            if (_upgradeCardSelectBtns.TryGetValue(cardId, out Button? btn))
            {
                ApplySelectionButtonVisual(btn, selected);
            }
        }

        bool ready = _selectedUpgradeCardId.HasValue;
        if (_applyUpgradeBtn is not null)
        {
            _applyUpgradeBtn.Disabled = !ready;
        }

        if (_upgradeSummaryLabel is not null && _snapshot is not null)
        {
            if (ready)
            {
                RunCardSnapshot? card = _snapshot.Deck.FirstOrDefault(c => c.RunCardId == _selectedUpgradeCardId!.Value);
                string cardName = card?.Name ?? "Card";
                string effect = card?.IsXCost == true ? "X+1 ⚡" : "-1 ⚡";
                _upgradeSummaryLabel.Text = $"Ready: Upgrade [{cardName}] ({effect}).";
                _upgradeSummaryLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
            }
            else
            {
                _upgradeSummaryLabel.Text = "Select an unupgraded schematic to upgrade.";
                _upgradeSummaryLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
            }
        }
    }

    private void OnApplyUpgradePressed()
    {
        if (_selectedUpgradeCardId.HasValue)
        {
            UpgradeCardRequested?.Invoke(_selectedUpgradeCardId.Value);
        }
    }

    private void PopulateEnchantLists(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_enchantCardsList is null || _enchantmentsList is null)
        {
            return;
        }

        ClearChildren(_enchantCardsList);
        ClearChildren(_enchantmentsList);
        _enchantCardPanels.Clear();
        _enchantCardSelectBtns.Clear();
        _enchantmentPanels.Clear();
        _enchantmentSelectBtns.Clear();

        List<RunCardSnapshot> eligible = snapshot.Deck
            .Where(c => c.CardType is CardType.Unit or CardType.Banner)
            .ToList();

        if (eligible.Count == 0)
        {
            var empty = new Label { Text = "No Unit or Banner cards in deck." };
            AstralUiKit.StyleBodyLabel(empty, 13, AstralPalette.TextMuted);
            _enchantCardsList.AddChild(empty);
        }
        else
        {
            foreach (RunCardSnapshot card in eligible)
            {
                _enchantCardsList.AddChild(BuildEnchantCardRow(card, catalog));
            }
        }

        List<CardEnchantmentDefinition> enchantments = catalog.Enchantments.Values
            .OrderBy(e => e.Name, StringComparer.Ordinal)
            .ToList();

        foreach (CardEnchantmentDefinition ench in enchantments)
        {
            _enchantmentsList.AddChild(BuildEnchantmentRow(ench));
        }
    }

    private PanelContainer BuildEnchantCardRow(RunCardSnapshot card, IContentCatalog catalog)
    {
        Color typeColor = AstralPalette.ForCardType(card.CardType);
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(0f, 76f) };
        int cardId = card.RunCardId;

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);

        AddFramedCardPortraitIfAvailable(row, card.CardDefId, catalog, 48f, expandHorizontal: false);

        var textCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        textCol.AddThemeConstantOverride("separation", 4);
        row.AddChild(textCol);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 6);
        textCol.AddChild(hdrRow);

        string costStr = card.IsXCost ? "X" : card.EffectiveCost.ToString();
        string nameSuffix = card.UpgradeLevel > 0 ? $" +{card.UpgradeLevel}" : "";
        var nameLbl = new Label
        {
            Text = $"[{costStr}⚡] {card.Name}{nameSuffix}",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        hdrRow.AddChild(AstralUiKit.CreateBadge(card.CardType.ToString().ToUpperInvariant(), typeColor, 9));

        if (!string.IsNullOrEmpty(card.EnchantmentName))
        {
            hdrRow.AddChild(AstralUiKit.CreateBadge(
                $"✦ {card.EnchantmentName}",
                AstralPalette.FluxViolet,
                9,
                "Applying a new Forge Enchantment will overwrite the current enchantment."));
        }

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        descRich.SetGlossaryText(card.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        textCol.AddChild(descRich);

        Button selectBtn = AstralUiKit.CreateSecondaryButton("SELECT", minHeight: 34f, fontSize: 11);
        selectBtn.CustomMinimumSize = new Vector2(112f, 34f);
        selectBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        selectBtn.Pressed += () =>
        {
            _selectedEnchantCardId = cardId;
            RefreshEnchantSelectionVisuals();
        };
        row.AddChild(selectBtn);

        _enchantCardPanels[card.RunCardId] = panel;
        _enchantCardSelectBtns[card.RunCardId] = selectBtn;
        return panel;
    }

    private PanelContainer BuildEnchantmentRow(CardEnchantmentDefinition ench)
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(0f, 70f) };
        EnchantmentDefId enchId = ench.Id;

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);

        var col = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", 4);
        row.AddChild(col);

        var nameLbl = new Label { Text = $"✦ {ench.Name}" };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        descRich.SetGlossaryText(ench.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        Button selectBtn = AstralUiKit.CreateSecondaryButton("SELECT", minHeight: 34f, fontSize: 11);
        selectBtn.CustomMinimumSize = new Vector2(112f, 34f);
        selectBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        selectBtn.Pressed += () =>
        {
            _selectedEnchantmentId = enchId;
            RefreshEnchantSelectionVisuals();
        };
        row.AddChild(selectBtn);

        _enchantmentPanels[ench.Id] = panel;
        _enchantmentSelectBtns[ench.Id] = selectBtn;
        return panel;
    }

    private void RefreshEnchantSelectionVisuals()
    {
        foreach ((int cardId, PanelContainer panel) in _enchantCardPanels)
        {
            bool selected = _selectedEnchantCardId == cardId;
            panel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeAccentCardStyle(
                    AstralPalette.AccentBrass,
                    selected,
                    selected ? AstralPalette.SurfaceHover : AstralPalette.SurfaceElevated,
                    3));

            if (_enchantCardSelectBtns.TryGetValue(cardId, out Button? btn))
            {
                ApplySelectionButtonVisual(btn, selected);
            }
        }

        foreach ((EnchantmentDefId enchId, PanelContainer panel) in _enchantmentPanels)
        {
            bool selected = _selectedEnchantmentId == enchId;
            panel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeAccentCardStyle(
                    AstralPalette.AccentBrass,
                    selected,
                    selected ? AstralPalette.SurfaceHover : AstralPalette.SurfaceElevated,
                    3));

            if (_enchantmentSelectBtns.TryGetValue(enchId, out Button? btn))
            {
                ApplySelectionButtonVisual(btn, selected);
            }
        }

        bool ready = _selectedEnchantCardId.HasValue && _selectedEnchantmentId.HasValue;
        if (_applyEnchantBtn is not null)
        {
            _applyEnchantBtn.Disabled = !ready;
        }

        if (_enchantSummaryLabel is not null && _snapshot is not null && _catalog is not null)
        {
            if (ready)
            {
                string cardName = _snapshot.Deck.FirstOrDefault(c => c.RunCardId == _selectedEnchantCardId!.Value)?.Name ?? "Card";
                string enchName = _catalog.Enchantments.TryGetValue(_selectedEnchantmentId!.Value, out CardEnchantmentDefinition? e)
                    ? e.Name
                    : _selectedEnchantmentId.Value.Value;
                _enchantSummaryLabel.Text = $"Ready: Bind [{enchName}] onto [{cardName}].";
                _enchantSummaryLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
            }
            else
            {
                _enchantSummaryLabel.Text = "Select both a Unit/Banner card and a Forge Enchantment.";
                _enchantSummaryLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
            }
        }
    }

    private void OnApplyEnchantPressed()
    {
        if (_selectedEnchantCardId.HasValue && _selectedEnchantmentId.HasValue)
        {
            EnchantCardRequested?.Invoke(_selectedEnchantCardId.Value, _selectedEnchantmentId.Value);
        }
    }

    private static PanelContainer WrapTelemetryTray(string eyebrow, string initialValue, out Label valueLabel, Color valueColor)
    {
        var box = new PanelContainer { SizeFlagsVertical = SizeFlags.ShrinkCenter };
        box.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 6);
        margin.AddThemeConstantOverride("margin_bottom", 6);
        box.AddChild(margin);

        margin.AddChild(AstralUiKit.CreateTelemetryCell(eyebrow, initialValue, out valueLabel, valueColor, 16));
        return box;
    }

    private static StyleBoxFlat CreateHeaderBarStyle()
    {
        return new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceElevated,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ContentMarginLeft = 24f,
            ContentMarginRight = 24f,
            ContentMarginTop = 14f,
            ContentMarginBottom = 14f,
            AntiAliasing = true,
            AntiAliasingSize = 1.0f
        };
    }

    private static void AddFramedCardPortraitIfAvailable(
        Node parent,
        CardDefId cardDefId,
        IContentCatalog catalog,
        float size,
        bool expandHorizontal)
    {
        if (!catalog.Cards.TryGetValue(cardDefId, out CardDefinition? def) || !def.DeployUnitDefId.HasValue)
        {
            return;
        }

        Texture2D? tex = ArtRegistry.GetUnitPortrait(def.DeployUnitDefId.Value);
        if (tex is null)
        {
            return;
        }

        var frame = new PanelContainer
        {
            CustomMinimumSize = expandHorizontal ? new Vector2(0f, size) : new Vector2(size, size),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_right", 4);
        margin.AddThemeConstantOverride("margin_top", 4);
        margin.AddThemeConstantOverride("margin_bottom", 4);
        frame.AddChild(margin);

        var rect = new TextureRect
        {
            Texture = tex,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        margin.AddChild(rect);
        parent.AddChild(frame);
    }

    private static void ApplySelectionButtonVisual(Button btn, bool selected)
    {
        btn.Text = selected ? "SELECTED ✓" : "SELECT";
        btn.AddThemeColorOverride("font_color", selected ? AstralPalette.AccentBrass : AstralPalette.TextPrimary);
    }

    private static Button CreateTabButton(string text, string tooltip)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 42f),
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 12);
        Font? font = ArtRegistry.MonoBoldFont ?? ArtRegistry.DisplayFont;
        if (font is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation { BaseFont = font, SpacingGlyph = 1 });
        }

        AstralUiKit.ApplySegmentedState(btn, false, AstralPalette.AccentBrass);
        return btn;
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

    /// <summary>Presses REPAIR HULL.</summary>
    internal void SmokeRest() => RestRequested?.Invoke();
}
