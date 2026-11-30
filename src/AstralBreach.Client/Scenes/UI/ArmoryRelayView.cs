using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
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

    private RunTopBar? _topBar;
    private Label? _deckCountLabel;

    private readonly SegmentedTabs<ArmoryTab> _tabs = new();

    private HBoxContainer? _gearRow;
    private Label? _gearEmptyLabel;

    private HBoxContainer? _cardsRow;
    private Label? _cardsEmptyLabel;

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

        Button gearTabBtn = TabButton.Create("DRAFT GEAR", "Draft 1 Cybernetic Gear module into your Armory Stash", 40f);
        _tabs.AddButton(ArmoryTab.DraftGear, gearTabBtn);
        tabRow.AddChild(gearTabBtn);

        Button cardTabBtn = TabButton.Create("REQUISITION CARD", "Draft 1 high-tier tactical schematic into your Deck", 40f);
        _tabs.AddButton(ArmoryTab.RequisitionCard, cardTabBtn);
        tabRow.AddChild(cardTabBtn);

        Button replicateTabBtn = TabButton.Create("REPLICATE CARD", "Duplicate an existing schematic from your Deck", 40f);
        _tabs.AddButton(ArmoryTab.ReplicateCard, replicateTabBtn);
        tabRow.AddChild(replicateTabBtn);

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

        _tabs.Select(ArmoryTab.DraftGear);
    }

    private PanelContainer BuildTopBar()
    {
        _topBar = new RunTopBar("ARMORY RELAY OUTPOST");
        HBoxContainer row = _topBar.Row;
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        row.AddChild(AstralUiKit.CreateTelemetryCell("DECK", "0", out _deckCountLabel, AstralPalette.PlayerAccent, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));

        Button leaveBtn = AstralUiKit.CreateGhostButton("SKIP & DEPART", minHeight: 34f, fontSize: 12);
        leaveBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        leaveBtn.Pressed += () => LeaveRequested?.Invoke();
        row.AddChild(leaveBtn);

        return _topBar.Panel;
    }

    private void BuildDraftGearTab(Control parent)
    {
        var col = new VBoxContainer();
        col.SetAnchorsPreset(LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        parent.AddChild(col);
        _tabs.AddPage(ArmoryTab.DraftGear, col);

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
        _tabs.AddPage(ArmoryTab.RequisitionCard, col);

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
        _tabs.AddPage(ArmoryTab.ReplicateCard, col);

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

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        _topBar?.Show(snapshot);

        if (_deckCountLabel is not null)
        {
            _deckCountLabel.Text = snapshot.Inventory.Deck.Count.ToString();
        }

        ArmoryRelaySnapshot? armory = snapshot.PhaseState.ActiveArmory;

        PopulateGearTab(armory, catalog);
        PopulateRequisitionTab(armory, catalog);
        PopulateReplicateTab(snapshot, armory is not null);
    }

    private void PopulateGearTab(ArmoryRelaySnapshot? armory, IContentCatalog catalog)
    {
        if (_gearRow is null || _gearEmptyLabel is null)
        {
            return;
        }

        NodeChildren.Clear(_gearRow);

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
        ItemDefinition item = catalog.GetItem(itemId);
        ItemRarity rarity = item.Rarity;
        Color rarityColor = AstralUiKit.ForItemRarity(rarity);
        string name = item.Name;
        string desc = item.Description;
        string stats = ItemStatSummaryText.For(item);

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

    private void PopulateRequisitionTab(ArmoryRelaySnapshot? armory, IContentCatalog catalog)
    {
        if (_cardsRow is null || _cardsEmptyLabel is null)
        {
            return;
        }

        NodeChildren.Clear(_cardsRow);

        IReadOnlyList<OfferedCardSnapshot> cards = armory?.RequisitionCards ?? [];
        int count = Math.Min(cards.Count, 3);
        _cardsEmptyLabel.Visible = count == 0;

        for (int i = 0; i < count; i++)
        {
            _cardsRow.AddChild(BuildRequisitionCardTile(cards[i], catalog));
        }
    }

    private PanelContainer BuildRequisitionCardTile(OfferedCardSnapshot offer, IContentCatalog catalog)
    {
        CardDefId cardId = offer.CardDefId;
        int upgradeLevel = offer.UpgradeLevel;
        CardDefinition? cardDef = catalog.Cards.TryGetValue(cardId, out CardDefinition? found) ? found : null;
        CardType cardType = cardDef?.CardType ?? CardType.Unit;
        CardRarity rarity = cardDef?.Rarity ?? CardRarity.Common;
        Color typeColor = AstralPalette.ForCardType(cardType);
        Color rarityColor = AstralUiKit.ForCardRarity(rarity);

        string baseName = cardDef?.Name ?? cardId.Value;
        string displayName = CardNameText.WithUpgrade(baseName, upgradeLevel);
        string desc = cardDef?.Description ?? string.Empty;

        string costText = CardCostText.For(offer.Cost);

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
                content.AddChild(FramedPortrait.Create(portrait, new Vector2(0f, 64f), SizeFlags.ExpandFill, SizeFlags.Fill));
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

        NodeChildren.Clear(_replicateGrid);
        _replicateEmptyLabel.Visible = snapshot.Inventory.Deck.Count == 0;

        foreach (RunCardSnapshot card in snapshot.Inventory.Deck)
        {
            _replicateGrid.AddChild(BuildReplicateDeckTile(card, hasActiveArmory));
        }
    }

    private PanelContainer BuildReplicateDeckTile(RunCardSnapshot card, bool enabled)
    {
        Color typeColor = AstralPalette.ForCardType(card.Definition.CardType);
        Color rarityColor = AstralUiKit.ForCardRarity(card.Definition.Rarity);
        int runCardId = card.RunCardId;

        string displayName = CardNameText.WithUpgrade(card.Definition.Name, card.UpgradeLevel);
        string costText = CardCostText.For(card.Cost);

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

        topRow.AddChild(AstralUiKit.CreateBadge(card.Definition.CardType.ToString().ToUpperInvariant(), typeColor, 9));
        if (card.Definition.Rarity != CardRarity.Starter)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(card.Definition.Rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        }

        var nameLbl = new Label
        {
            Text = displayName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (!string.IsNullOrEmpty(card.Enchantment?.Name))
        {
            var enchRow = new HBoxContainer();
            content.AddChild(enchRow);
            enchRow.AddChild(AstralUiKit.CreateBadge($"✦ {card.Enchantment.Name}", AstralPalette.FluxViolet, 9));
        }

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Definition.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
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

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the leave button.</summary>
    internal void SmokeLeave() => LeaveRequested?.Invoke();
}
