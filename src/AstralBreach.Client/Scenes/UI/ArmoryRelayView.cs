using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Armory Relay Outpost screen offering one logistics operation across three tabs:
/// Draft Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card in Deck.
/// </summary>
public sealed partial class ArmoryRelayView : Control
{
    private enum ArmoryTab
    {
        DraftGear = 0,
        RequisitionCard = 1,
        ReplicateCard = 2
    }

    private RunSnapshot? _snapshot;
    private IContentCatalog? _catalog;
    private bool _uiBuilt;
    private ArmoryTab _activeTab = ArmoryTab.DraftGear;

    private Label? _actLabel;
    private Label? _hpLabel;
    private Label? _salvageLabel;
    private Label? _deckCountLabel;

    private Button? _gearTabBtn;
    private Button? _cardTabBtn;
    private Button? _replicateTabBtn;

    private Control? _gearTabView;
    private HBoxContainer? _gearRow;
    private Label? _gearEmptyLabel;

    private Control? _cardTabView;
    private HBoxContainer? _cardsRow;
    private Label? _cardsEmptyLabel;

    private Control? _replicateTabView;
    private GridContainer? _replicateGrid;
    private Label? _replicateEmptyLabel;

    public event Action<ItemDefId>? ClaimGearRequested;
    public event Action<CardDefId>? ClaimCardRequested;
    public event Action<int>? ReplicateDeckCardRequested;
    public event Action? LeaveRequested;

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

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            "bg_forge_camp",
            AstralPalette.VoidBg,
            scrimAlpha: 0.78f);
        AddChild(backdrop);

        var outerCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerCol.SetAnchorsPreset(LayoutPreset.FullRect);
        outerCol.AddThemeConstantOverride("separation", 0);
        AddChild(outerCol);

        outerCol.AddChild(BuildTopBar());

        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 32);
        bodyMargin.AddThemeConstantOverride("margin_right", 32);
        bodyMargin.AddThemeConstantOverride("margin_top", 20);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 24);
        outerCol.AddChild(bodyMargin);

        var dossierPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(1040f, 0f),
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        dossierPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.Hairline, 3, 1, 18));
        bodyMargin.AddChild(dossierPanel);

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        dossierPanel.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var innerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        innerMargin.AddThemeConstantOverride("margin_left", 26);
        innerMargin.AddThemeConstantOverride("margin_right", 26);
        innerMargin.AddThemeConstantOverride("margin_top", 20);
        innerMargin.AddThemeConstantOverride("margin_bottom", 22);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rootCol.AddThemeConstantOverride("separation", 14);
        innerMargin.AddChild(rootCol);

        var headerCol = new VBoxContainer();
        headerCol.AddThemeConstantOverride("separation", 4);
        rootCol.AddChild(headerCol);

        var eyebrowLbl = new Label { Text = "TACTICAL LOGISTICS STATION" };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.AccentBrass, 10);
        headerCol.AddChild(eyebrowLbl);

        var titleLbl = new Label
        {
            Text = "ARMORY RELAY",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        headerCol.AddChild(titleLbl);

        var subtitleLbl = new Label
        {
            Text = "Select ONE logistics operation: Draft Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card in your Deck.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 13, AstralPalette.TextSecondary);
        headerCol.AddChild(subtitleLbl);

        var tabRow = new HBoxContainer();
        tabRow.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(tabRow);

        _gearTabBtn = CreateTabButton("DRAFT GEAR", "Draft 1 Cybernetic Gear module into your Armory Stash");
        _gearTabBtn.Pressed += () => SwitchTab(ArmoryTab.DraftGear);
        tabRow.AddChild(_gearTabBtn);

        _cardTabBtn = CreateTabButton("REQUISITION CARD", "Draft 1 high-tier tactical schematic into your Deck");
        _cardTabBtn.Pressed += () => SwitchTab(ArmoryTab.RequisitionCard);
        tabRow.AddChild(_cardTabBtn);

        _replicateTabBtn = CreateTabButton("REPLICATE CARD", "Duplicate an existing schematic from your Deck");
        _replicateTabBtn.Pressed += () => SwitchTab(ArmoryTab.ReplicateCard);
        tabRow.AddChild(_replicateTabBtn);

        var workspacePanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        workspacePanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        rootCol.AddChild(workspacePanel);

        var wsMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        wsMargin.AddThemeConstantOverride("margin_left", 18);
        wsMargin.AddThemeConstantOverride("margin_right", 18);
        wsMargin.AddThemeConstantOverride("margin_top", 16);
        wsMargin.AddThemeConstantOverride("margin_bottom", 16);
        workspacePanel.AddChild(wsMargin);

        var wsStack = new Control
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        wsMargin.AddChild(wsStack);

        BuildDraftGearTab(wsStack);
        BuildRequisitionCardTab(wsStack);
        BuildReplicateCardTab(wsStack);

        SwitchTab(_activeTab);
    }

    private PanelContainer BuildTopBar()
    {
        var bar = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        bar.AddThemeStyleboxOverride("panel", CreateTopBarStyle());

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        bar.AddChild(row);

        var barTitle = new Label
        {
            Text = "ARMORY RELAY OUTPOST",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(barTitle, 17, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        row.AddChild(barTitle);

        row.AddChild(AstralUiKit.CreateTelemetryCell("ACT", "1/3", out _actLabel, AstralPalette.TextPrimary, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        row.AddChild(AstralUiKit.CreateTelemetryCell("HULL HP", "75/75", out _hpLabel, AstralPalette.HpGreen, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        row.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", "0 ◈", out _salvageLabel, AstralPalette.AccentBrass, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        row.AddChild(AstralUiKit.CreateTelemetryCell("DECK", "0", out _deckCountLabel, AstralPalette.PlayerAccent, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));

        Button leaveBtn = AstralUiKit.CreateGhostButton("SKIP & DEPART", minHeight: 34f, fontSize: 12);
        leaveBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        leaveBtn.Pressed += () => LeaveRequested?.Invoke();
        row.AddChild(leaveBtn);

        return bar;
    }

    private void BuildDraftGearTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _gearTabView = col;

        var hdr = new Label { Text = "CYBERNETIC GEAR MODULES — CLAIM ONE TO STASH" };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        _gearEmptyLabel = new Label
        {
            Text = "No Cybernetic Gear modules available at this Armory Relay.",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(_gearEmptyLabel, 14, AstralPalette.TextMuted);
        col.AddChild(_gearEmptyLabel);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddChild(center);

        _gearRow = new HBoxContainer();
        _gearRow.AddThemeConstantOverride("separation", 18);
        center.AddChild(_gearRow);
    }

    private void BuildRequisitionCardTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _cardTabView = col;

        var hdr = new Label { Text = "HIGH-TIER SCHEMATICS — DRAFT ONE INTO YOUR DECK" };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        _cardsEmptyLabel = new Label
        {
            Text = "No tactical schematics available for requisition.",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(_cardsEmptyLabel, 14, AstralPalette.TextMuted);
        col.AddChild(_cardsEmptyLabel);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        col.AddChild(center);

        _cardsRow = new HBoxContainer();
        _cardsRow.AddThemeConstantOverride("separation", 14);
        center.AddChild(_cardsRow);
    }

    private void BuildReplicateCardTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _replicateTabView = col;

        var hdr = new Label { Text = "SELECT A SCHEMATIC IN YOUR DECK TO REPLICATE" };
        AstralUiKit.StyleEyebrowLabel(hdr, AstralPalette.TextSecondary, 10);
        col.AddChild(hdr);

        _replicateEmptyLabel = new Label
        {
            Text = "Your deck contains no schematics to replicate.",
            HorizontalAlignment = HorizontalAlignment.Center,
            Visible = false
        };
        AstralUiKit.StyleBodyLabel(_replicateEmptyLabel, 14, AstralPalette.TextMuted);
        col.AddChild(_replicateEmptyLabel);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        col.AddChild(scroll);

        _replicateGrid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _replicateGrid.AddThemeConstantOverride("h_separation", 12);
        _replicateGrid.AddThemeConstantOverride("v_separation", 12);
        scroll.AddChild(_replicateGrid);
    }

    private void SwitchTab(ArmoryTab tab)
    {
        _activeTab = tab;

        if (_gearTabView is not null) _gearTabView.Visible = tab == ArmoryTab.DraftGear;
        if (_cardTabView is not null) _cardTabView.Visible = tab == ArmoryTab.RequisitionCard;
        if (_replicateTabView is not null) _replicateTabView.Visible = tab == ArmoryTab.ReplicateCard;

        if (_gearTabBtn is not null) AstralUiKit.ApplySegmentedState(_gearTabBtn, tab == ArmoryTab.DraftGear, AstralPalette.AccentBrass);
        if (_cardTabBtn is not null) AstralUiKit.ApplySegmentedState(_cardTabBtn, tab == ArmoryTab.RequisitionCard, AstralPalette.AccentBrass);
        if (_replicateTabBtn is not null) AstralUiKit.ApplySegmentedState(_replicateTabBtn, tab == ArmoryTab.ReplicateCard, AstralPalette.AccentBrass);
    }

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_actLabel is not null)
        {
            _actLabel.Text = $"{snapshot.ActNumber}/{snapshot.TotalActs}";
        }

        if (_hpLabel is not null)
        {
            bool lowHp = snapshot.CurrentHp <= snapshot.MaxHp * 0.35f;
            _hpLabel.Text = $"{snapshot.CurrentHp}/{snapshot.MaxHp}";
            _hpLabel.AddThemeColorOverride("font_color", lowHp ? AstralPalette.HpRed : AstralPalette.HpGreen);
        }

        if (_salvageLabel is not null)
        {
            _salvageLabel.Text = $"{snapshot.Salvage} ◈";
        }

        if (_deckCountLabel is not null)
        {
            _deckCountLabel.Text = snapshot.Deck.Count.ToString();
        }

        ArmoryRelayState? armory = snapshot.ActiveArmory;

        PopulateGearTab(armory, catalog);
        PopulateRequisitionTab(armory, catalog);
        PopulateReplicateTab(snapshot, armory is not null);
    }

    private void PopulateGearTab(ArmoryRelayState? armory, IContentCatalog catalog)
    {
        if (_gearRow is null || _gearEmptyLabel is null)
        {
            return;
        }

        ClearChildren(_gearRow);

        IReadOnlyList<ItemDefId> choices = armory?.GearChoices ?? [];
        int count = Math.Min(choices.Count, 2);
        _gearEmptyLabel.Visible = count == 0;

        for (int i = 0; i < count; i++)
        {
            _gearRow.AddChild(BuildGearOfferCard(choices[i], catalog));
        }
    }

    private PanelContainer BuildGearOfferCard(ItemDefId itemId, IContentCatalog catalog)
    {
        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;
        ItemRarity rarity = item?.Rarity ?? ItemRarity.Common;
        Color rarityColor = AstralUiKit.ForItemRarity(rarity);
        string name = item?.Name ?? itemId.Value;
        string desc = item?.Description ?? "Cybernetic gear module ready for loadout.";
        string stats = BuildItemStatSummary(item);

        PanelContainer card = CreateCardShell(
            rarityColor,
            new Vector2(390f, 300f),
            expandHorizontal: false,
            out VBoxContainer content);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(topRow);

        var eyebrow = new Label
        {
            Text = "CYBERNETIC GEAR",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.TextDim, 10);
        topRow.AddChild(eyebrow);

        topRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));

        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 18, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (!string.IsNullOrEmpty(stats))
        {
            var statsLbl = new Label
            {
                Text = stats,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 11, AstralPalette.AccentBrassBright, bold: true);
            content.AddChild(statsLbl);
        }

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(desc, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM MODULE", minHeight: 40f, fontSize: 13);
        claimBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        claimBtn.Pressed += () => ClaimGearRequested?.Invoke(itemId);
        content.AddChild(claimBtn);

        return card;
    }

    private void PopulateRequisitionTab(ArmoryRelayState? armory, IContentCatalog catalog)
    {
        if (_cardsRow is null || _cardsEmptyLabel is null)
        {
            return;
        }

        ClearChildren(_cardsRow);

        IReadOnlyList<CardDefId> cards = armory?.RequisitionCards ?? [];
        int upgradeLevel = armory?.RequisitionUpgradeLevel ?? 0;
        int count = Math.Min(cards.Count, 3);
        _cardsEmptyLabel.Visible = count == 0;

        for (int i = 0; i < count; i++)
        {
            _cardsRow.AddChild(BuildRequisitionCardTile(cards[i], upgradeLevel, catalog));
        }
    }

    private PanelContainer BuildRequisitionCardTile(CardDefId cardId, int upgradeLevel, IContentCatalog catalog)
    {
        CardDefinition? cardDef = catalog.Cards.TryGetValue(cardId, out CardDefinition? found) ? found : null;
        CardType cardType = cardDef?.CardType ?? CardType.Unit;
        CardRarity rarity = cardDef?.Rarity ?? CardRarity.Common;
        Color typeColor = AstralPalette.ForCardType(cardType);
        Color rarityColor = AstralUiKit.ForCardRarity(rarity);

        string baseName = cardDef?.Name ?? cardId.Value;
        string displayName = upgradeLevel > 0 ? $"{baseName} +{upgradeLevel}" : baseName;
        string desc = cardDef?.Description ?? string.Empty;

        bool isXCost = cardDef?.IsXCost == true;
        int rawCost = cardDef?.EnergyCost ?? 0;
        int effectiveCost = isXCost ? 0 : Math.Max(0, rawCost - (upgradeLevel > 0 ? 1 : 0));
        string costText = isXCost
            ? (upgradeLevel > 0 ? $"X+{upgradeLevel}" : "X")
            : effectiveCost.ToString();

        PanelContainer card = CreateCardShell(
            typeColor,
            new Vector2(292f, 330f),
            expandHorizontal: false,
            out VBoxContainer content);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        content.AddChild(topRow);

        topRow.AddChild(CreateEnergyCostSquare(costText));

        var badgeCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        badgeCol.AddThemeConstantOverride("separation", 4);
        topRow.AddChild(badgeCol);

        var typeRow = new HBoxContainer();
        typeRow.AddThemeConstantOverride("separation", 6);
        badgeCol.AddChild(typeRow);

        typeRow.AddChild(AstralUiKit.CreateBadge(cardType.ToString().ToUpperInvariant(), typeColor, 9));
        typeRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));

        if (upgradeLevel > 0)
        {
            var upgradeRow = new HBoxContainer();
            badgeCol.AddChild(upgradeRow);
            upgradeRow.AddChild(AstralUiKit.CreateBadge($"+{upgradeLevel} UPGRADED", AstralPalette.AccentBrass, 9));
        }

        if (cardDef?.DeployUnitDefId is UnitDefId unitId)
        {
            Texture2D? portrait = ArtRegistry.GetUnitPortrait(unitId);
            if (portrait is not null)
            {
                content.AddChild(BuildFramedPortrait(portrait, 64f));
            }
        }

        var nameLbl = new Label
        {
            Text = displayName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 16, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(desc, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button draftBtn = AstralUiKit.CreatePrimaryButton("DRAFT SCHEMATIC", minHeight: 38f, fontSize: 12);
        draftBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        draftBtn.Pressed += () => ClaimCardRequested?.Invoke(cardId);
        content.AddChild(draftBtn);

        return card;
    }

    private void PopulateReplicateTab(RunSnapshot snapshot, bool hasActiveArmory)
    {
        if (_replicateGrid is null || _replicateEmptyLabel is null)
        {
            return;
        }

        ClearChildren(_replicateGrid);
        _replicateEmptyLabel.Visible = snapshot.Deck.Count == 0;

        foreach (RunCardSnapshot card in snapshot.Deck)
        {
            _replicateGrid.AddChild(BuildReplicateDeckTile(card, hasActiveArmory));
        }
    }

    private PanelContainer BuildReplicateDeckTile(RunCardSnapshot card, bool enabled)
    {
        Color typeColor = AstralPalette.ForCardType(card.CardType);
        Color rarityColor = AstralUiKit.ForCardRarity(card.Rarity);
        int runCardId = card.RunCardId;

        string displayName = card.UpgradeLevel > 0
            ? $"{card.Name} +{card.UpgradeLevel}"
            : card.Name;
        string costText = card.IsXCost
            ? (card.UpgradeLevel > 0 ? $"X+{card.UpgradeLevel}" : "X")
            : card.EffectiveCost.ToString();

        PanelContainer tile = CreateCardShell(
            typeColor,
            new Vector2(0f, 196f),
            expandHorizontal: true,
            out VBoxContainer content);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        content.AddChild(topRow);

        topRow.AddChild(CreateEnergyCostSquare(costText));

        var spacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        topRow.AddChild(AstralUiKit.CreateBadge(card.CardType.ToString().ToUpperInvariant(), typeColor, 9));
        if (card.Rarity != CardRarity.Starter)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(card.Rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        }

        var nameLbl = new Label
        {
            Text = displayName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (!string.IsNullOrEmpty(card.EnchantmentName))
        {
            var enchRow = new HBoxContainer();
            content.AddChild(enchRow);
            enchRow.AddChild(AstralUiKit.CreateBadge($"✦ {card.EnchantmentName}", AstralPalette.FluxViolet, 9));
        }

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button replicateBtn = AstralUiKit.CreateSecondaryButton("REPLICATE", minHeight: 34f, fontSize: 11);
        replicateBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        replicateBtn.Disabled = !enabled;
        replicateBtn.Pressed += () => ReplicateDeckCardRequested?.Invoke(runCardId);
        content.AddChild(replicateBtn);

        return tile;
    }

    private static PanelContainer CreateCardShell(
        Color accentColor,
        Vector2 minSize,
        bool expandHorizontal,
        out VBoxContainer contentCol)
    {
        var card = new PanelContainer
        {
            CustomMinimumSize = minSize,
            SizeFlagsHorizontal = expandHorizontal ? SizeFlags.ExpandFill : SizeFlags.ShrinkCenter
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 10));

        var shellCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        shellCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(accentColor, 2f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 14);
        shellCol.AddChild(margin);

        contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 8);
        margin.AddChild(contentCol);

        return card;
    }

    private static PanelContainer CreateEnergyCostSquare(string costText)
    {
        var square = new PanelContainer
        {
            CustomMinimumSize = new Vector2(32f, 32f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        square.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.ShieldCyan, 2));

        var lbl = new Label
        {
            Text = costText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(lbl, 13, AstralPalette.ShieldCyan, bold: true);
        square.AddChild(lbl);

        return square;
    }

    private static PanelContainer BuildFramedPortrait(Texture2D texture, float height)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0f, height),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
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
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        margin.AddChild(rect);
        return frame;
    }

    private static Button CreateTabButton(string text, string tooltip)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 40f),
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

    private static StyleBoxFlat CreateTopBarStyle()
    {
        return new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceElevated,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ContentMarginLeft = 24f,
            ContentMarginRight = 24f,
            ContentMarginTop = 10f,
            ContentMarginBottom = 10f,
            AntiAliasing = true,
            AntiAliasingSize = 1.0f
        };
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
        if (item.BonusManaRegen > 0.0) parts.Add($"+{item.BonusManaRegen:0.##} MP/s");
        if (item.StartingManaPercent > 0.0) parts.Add($"+{item.StartingManaPercent * 100:0}% START MP");
        if (item.ThornsDamage != 0) parts.Add($"+{item.ThornsDamage} THRN");
        if (item.ExecuteThresholdPercent > 0.0) parts.Add($"{item.ExecuteThresholdPercent * 100:0}% EXEC");
        return string.Join(" · ", parts);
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

    /// <summary>Presses the leave button.</summary>
    internal void SmokeLeave() => LeaveRequested?.Invoke();
}
