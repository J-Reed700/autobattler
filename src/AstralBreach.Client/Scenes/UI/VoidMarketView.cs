using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Void Market merchant screen with Card offers, Cybernetic Gear offers, Astral Relic offers,
/// inline Card Purge deck picker, clickable GlossaryRichText descriptions, and Salvage affordability enforcement.
/// </summary>
public sealed partial class VoidMarketView : Control
{
    private IContentCatalog? _catalog;
    private RunSnapshot? _snapshot;
    private bool _uiBuilt;
    private bool _purgePickerOpen;

    private PanelContainer? _cipherBadge;
    private Label? _salvageLabel;
    private Button? _rerollBtn;
    private GridContainer? _cardsGrid;
    private HBoxContainer? _itemsRow;
    private HBoxContainer? _relicsRow;
    private Label? _purgeStatusLabel;
    private Button? _purgeToggleBtn;
    private PanelContainer? _purgePickerPanel;
    private GridContainer? _purgeDeckGrid;

    public event Action<int>? BuyCardRequested;
    public event Action<int>? BuyItemRequested;
    public event Action<int>? BuyRelicRequested;
    public event Action<int>? RemoveCardRequested;
    public event Action? RerollShopRequested;
    public event Action? LeaveShopRequested;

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

        if (snapshot.ActiveShop?.CardRemovalUsed == true)
        {
            _purgePickerOpen = false;
        }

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
            "bg_void_market",
            AstralPalette.VoidBg,
            scrimAlpha: 0.78f);
        AddChild(backdrop);

        var outerMargin = new MarginContainer();
        outerMargin.SetAnchorsPreset(LayoutPreset.FullRect);
        outerMargin.AddThemeConstantOverride("margin_left", 40);
        outerMargin.AddThemeConstantOverride("margin_right", 40);
        outerMargin.AddThemeConstantOverride("margin_top", 24);
        outerMargin.AddThemeConstantOverride("margin_bottom", 24);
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
        titleCol.AddThemeConstantOverride("separation", 4);
        headerRow.AddChild(titleCol);

        var titleTopRow = new HBoxContainer();
        titleTopRow.AddThemeConstantOverride("separation", 12);
        titleCol.AddChild(titleTopRow);

        titleTopRow.AddChild(AstralUiKit.CreateSectionHeader("SECTOR EXCHANGE", "VOID MARKET", AstralPalette.AccentBrass));

        _cipherBadge = AstralUiKit.CreateBadge(
            "MERCHANT'S CIPHER -20%",
            AstralPalette.AccentBrass,
            10,
            "Merchant's Cipher reduces all Void Market & Chassis Purge prices by 20%.");
        _cipherBadge.Visible = false;
        titleTopRow.AddChild(_cipherBadge);

        var subtitleLbl = new Label
        {
            Text = "Black-market schematics, cybernetic gear, Astral Relics, and Chassis Purge services.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 12, AstralPalette.TextMuted);
        titleCol.AddChild(subtitleLbl);

        // Salvage Telemetry Cell
        var salvageBox = new PanelContainer { SizeFlagsVertical = SizeFlags.ShrinkCenter };
        salvageBox.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));
        headerRow.AddChild(salvageBox);

        var salvageMargin = new MarginContainer();
        salvageMargin.AddThemeConstantOverride("margin_left", 14);
        salvageMargin.AddThemeConstantOverride("margin_right", 14);
        salvageMargin.AddThemeConstantOverride("margin_top", 6);
        salvageMargin.AddThemeConstantOverride("margin_bottom", 6);
        salvageBox.AddChild(salvageMargin);

        VBoxContainer salvageCell = AstralUiKit.CreateTelemetryCell(
            "SALVAGE",
            "0 ◈",
            out _salvageLabel,
            AstralPalette.AccentBrass,
            valueFontSize: 20);
        salvageMargin.AddChild(salvageCell);

        headerRow.AddChild(AstralUiKit.CreateVerticalRule(34f));

        Button leaveBtn = AstralUiKit.CreateSecondaryButton("LEAVE MARKET", minHeight: 40f, fontSize: 13);
        leaveBtn.CustomMinimumSize = new Vector2(168f, 40f);
        leaveBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        leaveBtn.Pressed += OnLeavePressed;
        headerRow.AddChild(leaveBtn);

        // Body Container
        var bodyMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        bodyMargin.AddThemeConstantOverride("margin_left", 24);
        bodyMargin.AddThemeConstantOverride("margin_right", 24);
        bodyMargin.AddThemeConstantOverride("margin_top", 18);
        bodyMargin.AddThemeConstantOverride("margin_bottom", 20);
        shellCol.AddChild(bodyMargin);

        var bodyScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        bodyMargin.AddChild(bodyScroll);

        var bodyCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        bodyCol.AddThemeConstantOverride("separation", 18);
        bodyScroll.AddChild(bodyCol);

        // Section 1: Card Offers + Restock Action
        _rerollBtn = AstralUiKit.CreateSecondaryButton("RESTOCK — 25 ◈", minHeight: 30f, fontSize: 11);
        _rerollBtn.CustomMinimumSize = new Vector2(180f, 30f);
        _rerollBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _rerollBtn.TooltipText = "Restock Void Market cards, gear, and relics. Cost increases each restock.";
        _rerollBtn.Pressed += () => RerollShopRequested?.Invoke();
        bodyCol.AddChild(CreateOfferSectionHeader("SCHEMATIC OFFERS", _rerollBtn));

        _cardsGrid = new GridContainer
        {
            Columns = 3,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _cardsGrid.AddThemeConstantOverride("h_separation", 12);
        _cardsGrid.AddThemeConstantOverride("v_separation", 12);
        bodyCol.AddChild(_cardsGrid);

        // Section 2: Cybernetic Gear Offers
        bodyCol.AddChild(CreateOfferSectionHeader("CYBERNETIC GEAR"));

        _itemsRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _itemsRow.AddThemeConstantOverride("separation", 12);
        bodyCol.AddChild(_itemsRow);

        // Section 3: Relics + Card Purge
        var bottomRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        bottomRow.AddThemeConstantOverride("separation", 18);
        bodyCol.AddChild(bottomRow);

        var relicsCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        relicsCol.AddThemeConstantOverride("separation", 8);
        bottomRow.AddChild(relicsCol);

        relicsCol.AddChild(CreateOfferSectionHeader("ASTRAL RELICS"));

        _relicsRow = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _relicsRow.AddThemeConstantOverride("separation", 12);
        relicsCol.AddChild(_relicsRow);

        // Chassis Purge Service Tray
        var purgeCol = new VBoxContainer { CustomMinimumSize = new Vector2(320f, 0f) };
        purgeCol.AddThemeConstantOverride("separation", 8);
        bottomRow.AddChild(purgeCol);

        purgeCol.AddChild(CreateOfferSectionHeader("CHASSIS PURGE"));

        var purgePanel = new PanelContainer { CustomMinimumSize = new Vector2(0f, 168f) };
        purgePanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        purgeCol.AddChild(purgePanel);

        var purgeMargin = new MarginContainer();
        purgeMargin.AddThemeConstantOverride("margin_left", 14);
        purgeMargin.AddThemeConstantOverride("margin_right", 14);
        purgeMargin.AddThemeConstantOverride("margin_top", 12);
        purgeMargin.AddThemeConstantOverride("margin_bottom", 12);
        purgePanel.AddChild(purgeMargin);

        var purgeInner = new VBoxContainer();
        purgeInner.AddThemeConstantOverride("separation", 10);
        purgeMargin.AddChild(purgeInner);

        _purgeStatusLabel = new Label
        {
            Text = "Permanently remove a card from your deck.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleBodyLabel(_purgeStatusLabel, 13, AstralPalette.TextSecondary);
        purgeInner.AddChild(_purgeStatusLabel);

        _purgeToggleBtn = AstralUiKit.CreateSecondaryButton("PURGE A CARD", minHeight: 38f, fontSize: 12);
        _purgeToggleBtn.Pressed += OnTogglePurgePicker;
        purgeInner.AddChild(_purgeToggleBtn);

        // Inline Scrollable Deck Picker for Card Purge
        _purgePickerPanel = new PanelContainer
        {
            Visible = false,
            CustomMinimumSize = new Vector2(0f, 260f)
        };
        _purgePickerPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 3));
        bodyCol.AddChild(_purgePickerPanel);

        var pickerMargin = new MarginContainer();
        pickerMargin.AddThemeConstantOverride("margin_left", 16);
        pickerMargin.AddThemeConstantOverride("margin_right", 16);
        pickerMargin.AddThemeConstantOverride("margin_top", 12);
        pickerMargin.AddThemeConstantOverride("margin_bottom", 12);
        _purgePickerPanel.AddChild(pickerMargin);

        var pickerCol = new VBoxContainer();
        pickerCol.AddThemeConstantOverride("separation", 10);
        pickerMargin.AddChild(pickerCol);

        var pickerHdrRow = new HBoxContainer();
        pickerCol.AddChild(pickerHdrRow);

        var pickerTitle = new Label
        {
            Text = "SELECT A CARD TO PERMANENTLY PURGE",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(pickerTitle, AstralPalette.EnemyAccent, 11);
        pickerHdrRow.AddChild(pickerTitle);

        Button cancelPickerBtn = AstralUiKit.CreateSecondaryButton("CANCEL", minHeight: 30f, fontSize: 11);
        cancelPickerBtn.CustomMinimumSize = new Vector2(96f, 30f);
        cancelPickerBtn.Pressed += () =>
        {
            _purgePickerOpen = false;
            RefreshPurgePickerVisibility();
        };
        pickerHdrRow.AddChild(cancelPickerBtn);

        var pickerScroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(0f, 200f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        pickerCol.AddChild(pickerScroll);

        _purgeDeckGrid = new GridContainer
        {
            Columns = 4,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _purgeDeckGrid.AddThemeConstantOverride("h_separation", 8);
        _purgeDeckGrid.AddThemeConstantOverride("v_separation", 8);
        pickerScroll.AddChild(_purgeDeckGrid);
    }

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_cipherBadge is not null)
        {
            _cipherBadge.Visible = snapshot.Relics.Any(r => r.Id.Value == "merchants_cipher");
        }

        if (_salvageLabel is not null)
        {
            _salvageLabel.Text = $"{snapshot.Salvage} ◈";
        }

        ShopState? shop = snapshot.ActiveShop;
        if (_rerollBtn is not null)
        {
            if (shop is null)
            {
                _rerollBtn.Text = "RESTOCK — N/A";
                _rerollBtn.Disabled = true;
            }
            else
            {
                bool canReroll = snapshot.Salvage >= shop.RerollPrice;
                _rerollBtn.Text = $"RESTOCK — {shop.RerollPrice} ◈";
                _rerollBtn.Disabled = !canReroll;
            }
        }

        if (_cardsGrid is not null)
        {
            ClearChildren(_cardsGrid);
            if (shop is not null)
            {
                foreach (ShopCardOffer offer in shop.Cards)
                {
                    _cardsGrid.AddChild(BuildCardOfferTile(offer, snapshot.Salvage, catalog));
                }
            }
        }

        if (_itemsRow is not null)
        {
            ClearChildren(_itemsRow);
            if (shop?.Items is { Count: > 0 } itemOffers)
            {
                foreach (ShopItemOffer offer in itemOffers)
                {
                    _itemsRow.AddChild(BuildItemOfferTile(offer, snapshot.Salvage, catalog));
                }
            }
            else
            {
                var noGearLbl = new Label { Text = "No cybernetic gear available at this Void Market." };
                AstralUiKit.StyleBodyLabel(noGearLbl, 12, AstralPalette.TextMuted);
                _itemsRow.AddChild(noGearLbl);
            }
        }

        if (_relicsRow is not null)
        {
            ClearChildren(_relicsRow);
            if (shop is not null)
            {
                foreach (ShopRelicOffer offer in shop.Relics)
                {
                    _relicsRow.AddChild(BuildRelicOfferTile(offer, snapshot.Salvage, catalog));
                }
            }
        }

        if (_purgeStatusLabel is not null && _purgeToggleBtn is not null)
        {
            if (shop is null)
            {
                _purgeStatusLabel.Text = "Void Market unavailable.";
                _purgeToggleBtn.Text = "UNAVAILABLE";
                _purgeToggleBtn.Disabled = true;
            }
            else if (shop.CardRemovalUsed)
            {
                _purgeStatusLabel.Text = "Chassis purge already performed at this Void Market.";
                _purgeToggleBtn.Text = "PURGE USED";
                _purgeToggleBtn.Disabled = true;
            }
            else if (snapshot.Deck.Count <= RunAggregate.MinimumDeckSize)
            {
                _purgeStatusLabel.Text = $"Deck is at minimum size ({RunAggregate.MinimumDeckSize} cards). Cannot purge further.";
                _purgeToggleBtn.Text = "DECK AT MINIMUM";
                _purgeToggleBtn.Disabled = true;
            }
            else
            {
                bool affordable = snapshot.Salvage >= shop.CardRemovalPrice;
                _purgeStatusLabel.Text = $"Permanently purge 1 card from your deck.\nDeck: {snapshot.Deck.Count} cards (Min {RunAggregate.MinimumDeckSize}).";
                _purgeToggleBtn.Text = affordable
                    ? $"PURGE CARD — {shop.CardRemovalPrice} ◈"
                    : $"NEED {shop.CardRemovalPrice} ◈";
                _purgeToggleBtn.Disabled = !affordable;
            }
        }

        PopulatePurgeDeckGrid(snapshot, catalog);
        RefreshPurgePickerVisibility();
    }

    private PanelContainer BuildCardOfferTile(ShopCardOffer offer, int salvage, IContentCatalog catalog)
    {
        CardDefinition? cardDef = catalog.Cards.TryGetValue(offer.CardDefId, out CardDefinition? found) ? found : null;
        string baseName = cardDef?.Name ?? offer.CardDefId.Value;
        string displayName = offer.UpgradeLevel > 0 ? $"{baseName} +{offer.UpgradeLevel}" : baseName;
        string desc = cardDef?.Description ?? string.Empty;
        CardType cardType = cardDef?.CardType ?? CardType.Unit;
        CardRarity rarity = cardDef?.Rarity ?? CardRarity.Common;
        int cost = cardDef?.EnergyCost ?? 0;
        int effectiveCost = offer.UpgradeLevel > 0 ? Math.Max(0, cost - offer.UpgradeLevel) : cost;
        bool isXCost = cardDef?.IsXCost == true;

        Color typeColor = AstralPalette.ForCardType(cardType);
        Color rarityColor = AstralUiKit.ForCardRarity(rarity);
        bool affordable = !offer.IsPurchased && salvage >= offer.Price;

        PanelContainer panel = CreateOfferTileFrame(
            offer.IsExotic ? AstralPalette.AccentBrass : rarityColor,
            offer.IsPurchased,
            minSize: new Vector2(220f, 248f),
            out VBoxContainer col);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        col.AddChild(topRow);

        Color costBadgeColor = offer.UpgradeLevel > 0 && !isXCost
            ? AstralPalette.HpGreen
            : AstralPalette.ShieldCyan;
        topRow.AddChild(AstralUiKit.CreateBadge(
            isXCost ? "X ⚡" : $"{effectiveCost} ⚡",
            costBadgeColor,
            10));

        var spacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        if (offer.IsExotic)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(
                "EXOTIC",
                AstralPalette.AccentBrass,
                9,
                "Black-market cross-faction schematic."));

            if (cardDef is not null && !string.IsNullOrWhiteSpace(cardDef.FactionTag))
            {
                topRow.AddChild(AstralUiKit.CreateBadge(
                    cardDef.FactionTag.ToUpperInvariant(),
                    AstralPalette.ForFaction(cardDef.FactionTag),
                    9,
                    AstralPalette.FormatFactionLabel(cardDef.FactionTag)));
            }
        }

        topRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        topRow.AddChild(AstralUiKit.CreateBadge(cardType.ToString().ToUpperInvariant(), typeColor, 9));

        Texture2D? portrait = cardDef?.DeployUnitDefId.HasValue == true
            ? ArtRegistry.GetUnitPortrait(cardDef.DeployUnitDefId.Value)
            : null;
        if (portrait is not null)
        {
            col.AddChild(BuildFramedPortrait(portrait, 64f));
        }

        var nameLbl = new Label
        {
            Text = displayName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(
            nameLbl,
            14,
            offer.UpgradeLevel > 0 ? AstralPalette.AccentBrassBright : AstralPalette.TextPrimary,
            bold: true);
        col.AddChild(nameLbl);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(desc, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        int offerIndex = offer.OfferIndex;
        col.AddChild(BuildOfferFooterRow(offer.Price, offer.IsPurchased, affordable, () => BuyCardRequested?.Invoke(offerIndex)));

        return panel;
    }

    private PanelContainer BuildItemOfferTile(ShopItemOffer offer, int salvage, IContentCatalog catalog)
    {
        ItemDefinition? item = catalog.Items.TryGetValue(offer.ItemDefId, out ItemDefinition? found) ? found : null;
        string name = item?.Name ?? offer.ItemDefId.Value;
        string desc = item?.Description ?? string.Empty;
        ItemRarity rarity = item?.Rarity ?? ItemRarity.Common;
        Color rarityColor = AstralUiKit.ForItemRarity(rarity);

        bool affordable = !offer.IsPurchased && salvage >= offer.Price;

        PanelContainer panel = CreateOfferTileFrame(
            rarityColor,
            offer.IsPurchased,
            minSize: new Vector2(220f, 174f),
            out VBoxContainer col);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        hdrRow.AddChild(BuildFramedEmblem("⚙", rarityColor, 34f));

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);
        hdrRow.AddChild(titleCol);

        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        titleCol.AddChild(nameLbl);

        var badgeRow = new HBoxContainer();
        badgeRow.AddThemeConstantOverride("separation", 6);
        titleCol.AddChild(badgeRow);

        badgeRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        badgeRow.AddChild(AstralUiKit.CreateBadge("GEAR", AstralPalette.TextSecondary, 9));

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(desc, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        int offerIndex = offer.OfferIndex;
        col.AddChild(BuildOfferFooterRow(offer.Price, offer.IsPurchased, affordable, () => BuyItemRequested?.Invoke(offerIndex)));

        return panel;
    }

    private PanelContainer BuildRelicOfferTile(ShopRelicOffer offer, int salvage, IContentCatalog catalog)
    {
        RelicDefinition? relic = catalog.Relics.TryGetValue(offer.RelicDefId, out RelicDefinition? found) ? found : null;
        string name = relic?.Name ?? offer.RelicDefId.Value;
        string desc = relic?.Description ?? string.Empty;
        RelicRarity rarity = relic?.Rarity ?? RelicRarity.Common;
        Color rarityColor = ForRelicRarity(rarity);

        bool affordable = !offer.IsPurchased && salvage >= offer.Price;

        PanelContainer panel = CreateOfferTileFrame(
            rarityColor,
            offer.IsPurchased,
            minSize: new Vector2(220f, 174f),
            out VBoxContainer col);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(hdrRow);

        hdrRow.AddChild(BuildFramedEmblem("◆", rarityColor, 34f));

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);
        hdrRow.AddChild(titleCol);

        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        titleCol.AddChild(nameLbl);

        var badgeRow = new HBoxContainer();
        badgeRow.AddThemeConstantOverride("separation", 6);
        titleCol.AddChild(badgeRow);

        badgeRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));
        badgeRow.AddChild(AstralUiKit.CreateBadge("RELIC", AstralPalette.AccentBrass, 9));

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(desc, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descRich);

        int offerIndex = offer.OfferIndex;
        col.AddChild(BuildOfferFooterRow(offer.Price, offer.IsPurchased, affordable, () => BuyRelicRequested?.Invoke(offerIndex)));

        return panel;
    }

    private static PanelContainer CreateOfferTileFrame(
        Color rarityColor,
        bool isPurchased,
        Vector2 minSize,
        out VBoxContainer contentCol)
    {
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = minSize,
            Modulate = isPurchased ? new Color(0.68f, 0.70f, 0.76f, 0.65f) : Colors.White
        };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceElevated, AstralPalette.Hairline, 3, 1, 8));

        var stack = new VBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        stack.AddThemeConstantOverride("separation", 0);
        panel.AddChild(stack);

        stack.AddChild(AstralUiKit.CreateAccentStrip(isPurchased ? AstralPalette.Hairline : rarityColor, 2f));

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

        contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 7);
        margin.AddChild(contentCol);

        return panel;
    }

    private static HBoxContainer BuildOfferFooterRow(int price, bool isPurchased, bool affordable, Action onPressed)
    {
        var footer = new HBoxContainer();
        footer.AddThemeConstantOverride("separation", 10);

        var priceLbl = new Label
        {
            Text = isPurchased ? "SOLD" : $"{price} ◈",
            VerticalAlignment = VerticalAlignment.Center
        };
        Color priceColor = isPurchased
            ? AstralPalette.TextDim
            : affordable
                ? AstralPalette.AccentBrass
                : AstralPalette.HpRed;
        AstralUiKit.StyleMonoLabel(priceLbl, 14, priceColor, bold: true);
        footer.AddChild(priceLbl);

        Button buyBtn = affordable && !isPurchased
            ? AstralUiKit.CreatePrimaryButton("ACQUIRE", minHeight: 34f, fontSize: 12)
            : AstralUiKit.CreateSecondaryButton(isPurchased ? "SOLD" : "LOCKED", minHeight: 34f, fontSize: 11);

        buyBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        buyBtn.Disabled = !affordable || isPurchased;
        buyBtn.Pressed += onPressed;
        footer.AddChild(buyBtn);

        return footer;
    }

    private static PanelContainer BuildFramedPortrait(Texture2D portrait, float height)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0f, height),
            MouseFilter = MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_right", 4);
        margin.AddThemeConstantOverride("margin_top", 4);
        margin.AddThemeConstantOverride("margin_bottom", 4);
        frame.AddChild(margin);

        var texRect = new TextureRect
        {
            Texture = portrait,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        margin.AddChild(texRect);

        return frame;
    }

    private static PanelContainer BuildFramedEmblem(string glyph, Color accent, float size)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(size, size),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 2));

        var label = new Label
        {
            Text = glyph,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(label, 15, accent, bold: true);
        frame.AddChild(label);
        return frame;
    }

    private static VBoxContainer CreateOfferSectionHeader(string title, Control? trailingAction = null)
    {
        var col = new VBoxContainer
        {
            MouseFilter = trailingAction is null ? MouseFilterEnum.Ignore : MouseFilterEnum.Pass
        };
        col.AddThemeConstantOverride("separation", 4);

        var row = new HBoxContainer
        {
            MouseFilter = trailingAction is null ? MouseFilterEnum.Ignore : MouseFilterEnum.Pass
        };
        row.AddThemeConstantOverride("separation", 12);
        col.AddChild(row);

        var label = new Label
        {
            Text = title,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Bottom,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleEyebrowLabel(label, AstralPalette.TextSecondary, 11);
        row.AddChild(label);

        if (trailingAction is not null)
        {
            row.AddChild(trailingAction);
        }

        col.AddChild(new HSeparator { MouseFilter = MouseFilterEnum.Ignore });
        return col;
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

    private static Color ForRelicRarity(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Starter => AstralPalette.TextDim,
        RelicRarity.Common => AstralPalette.TextSecondary,
        RelicRarity.Rare => AstralPalette.PlayerAccent,
        RelicRarity.Boss => AstralPalette.AccentBrass,
        _ => AstralPalette.HairlineStrong
    };

    private void PopulatePurgeDeckGrid(RunSnapshot snapshot, IContentCatalog catalog)
    {
        if (_purgeDeckGrid is null)
        {
            return;
        }

        ClearChildren(_purgeDeckGrid);

        foreach (RunCardSnapshot card in snapshot.Deck)
        {
            string suffix = card.UpgradeLevel > 0 ? $" +{card.UpgradeLevel}" : "";
            string enchLine = !string.IsNullOrEmpty(card.EnchantmentName) ? $"\n✦ {card.EnchantmentName}" : "";

            string costLabel = card.IsXCost ? "X" : card.EffectiveCost.ToString();
            Button btn = AstralUiKit.CreateSecondaryButton(
                $"[{costLabel}⚡] {card.Name}{suffix}\n({card.CardType}){enchLine}",
                minHeight: 70f,
                fontSize: 12);
            btn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            btn.TooltipText = card.Description;

            if (catalog.Cards.TryGetValue(card.CardDefId, out CardDefinition? def) && def.DeployUnitDefId.HasValue)
            {
                Texture2D? icon = ArtRegistry.GetUnitPortrait(def.DeployUnitDefId.Value);
                if (icon is not null)
                {
                    btn.Icon = icon;
                    btn.ExpandIcon = true;
                }
            }

            int runCardId = card.RunCardId;
            btn.Pressed += () =>
            {
                _purgePickerOpen = false;
                RefreshPurgePickerVisibility();
                RemoveCardRequested?.Invoke(runCardId);
            };

            _purgeDeckGrid.AddChild(btn);
        }
    }

    private void OnTogglePurgePicker()
    {
        if (_snapshot?.ActiveShop?.CardRemovalUsed == true)
        {
            return;
        }

        _purgePickerOpen = !_purgePickerOpen;
        RefreshPurgePickerVisibility();
    }

    private void RefreshPurgePickerVisibility()
    {
        if (_purgePickerPanel is not null)
        {
            _purgePickerPanel.Visible = _purgePickerOpen;
        }
    }

    private void OnLeavePressed()
    {
        _purgePickerOpen = false;
        LeaveShopRequested?.Invoke();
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

    /// <summary>Presses LEAVE MARKET.</summary>
    internal void SmokeLeave() => OnLeavePressed();
}
