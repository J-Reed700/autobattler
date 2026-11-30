using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Mid-Act Reliquary Vault screen presenting three mutually exclusive spoils:
/// Cybernetic Gear, an Ancient Relic, or a Salvage &amp; Schematic Calibration cache.
/// </summary>
public sealed partial class ReliquaryVaultView : Control
{
    private RunSnapshot? _snapshot;
    private IContentCatalog? _catalog;
    private bool _uiBuilt;

    private Label? _actLabel;
    private Label? _hpLabel;
    private Label? _salvageLabel;
    private HBoxContainer? _columnsRow;

    public event Action? ClaimItemRequested;
    public event Action? ClaimRelicRequested;
    public event Action? ClaimSalvageCacheRequested;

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
            "bg_anomaly_shrine",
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

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        outerCol.AddChild(scroll);

        var centerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        centerMargin.AddThemeConstantOverride("margin_left", 40);
        centerMargin.AddThemeConstantOverride("margin_right", 40);
        centerMargin.AddThemeConstantOverride("margin_top", 28);
        centerMargin.AddThemeConstantOverride("margin_bottom", 32);
        scroll.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        centerMargin.AddChild(center);

        var dossierPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(980f, 0f)
        };
        dossierPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.Hairline, 3, 1, 18));
        center.AddChild(dossierPanel);

        var shellCol = new VBoxContainer();
        shellCol.AddThemeConstantOverride("separation", 0);
        dossierPanel.AddChild(shellCol);

        shellCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f));

        var innerMargin = new MarginContainer();
        innerMargin.AddThemeConstantOverride("margin_left", 28);
        innerMargin.AddThemeConstantOverride("margin_right", 28);
        innerMargin.AddThemeConstantOverride("margin_top", 24);
        innerMargin.AddThemeConstantOverride("margin_bottom", 28);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer();
        rootCol.AddThemeConstantOverride("separation", 16);
        innerMargin.AddChild(rootCol);

        var eyebrowLbl = new Label { Text = "MID-ACT RELIQUARY CACHE" };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.AccentBrass, 10);
        rootCol.AddChild(eyebrowLbl);

        var titleLbl = new Label
        {
            Text = "RELIQUARY VAULT",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        rootCol.AddChild(titleLbl);

        var subtitleLbl = new Label
        {
            Text = "Sealed pre-Breach vault unlocked. Choose ONE spoil to secure before advancing.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(subtitleLbl, 14, AstralPalette.TextSecondary);
        rootCol.AddChild(subtitleLbl);

        rootCol.AddChild(new HSeparator());

        _columnsRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _columnsRow.AddThemeConstantOverride("separation", 16);
        rootCol.AddChild(_columnsRow);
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
            Text = "RELIQUARY VAULT",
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

        return bar;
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

        if (_columnsRow is null)
        {
            return;
        }

        ClearChildren(_columnsRow);

        VaultCacheState? vault = snapshot.ActiveVault;
        _columnsRow.AddChild(BuildGearColumn(vault, catalog));
        _columnsRow.AddChild(BuildRelicColumn(vault, catalog));
        _columnsRow.AddChild(BuildSalvageCacheColumn(vault));
    }

    private PanelContainer BuildGearColumn(VaultCacheState? vault, IContentCatalog catalog)
    {
        if (vault?.OfferedItemId is not ItemDefId itemId)
        {
            return BuildUnavailableColumn(
                eyebrow: "CYBERNETIC GEAR",
                badgeText: "UNAVAILABLE",
                title: "UNAVAILABLE",
                description: "No Cybernetic Gear module was recovered in this vault chamber.",
                buttonText: "UNAVAILABLE");
        }

        ItemDefinition? item = catalog.Items.TryGetValue(itemId, out ItemDefinition? found) ? found : null;
        ItemRarity rarity = item?.Rarity ?? ItemRarity.Common;
        Color rarityColor = AstralUiKit.ForItemRarity(rarity);
        string itemName = item?.Name ?? itemId.Value;
        string itemDesc = item?.Description ?? "Cybernetic gear module ready for unit or Commander loadout.";
        string statSummary = BuildItemStatSummary(item);

        PanelContainer card = CreateColumnShell(rarityColor, disabled: false, out VBoxContainer content);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(hdrRow);

        var eyebrow = new Label
        {
            Text = "CYBERNETIC GEAR",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.TextDim, 10);
        hdrRow.AddChild(eyebrow);

        hdrRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));

        var nameLbl = new Label
        {
            Text = itemName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 18, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (!string.IsNullOrEmpty(statSummary))
        {
            var statsLbl = new Label
            {
                Text = statSummary,
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleMonoLabel(statsLbl, 11, AstralPalette.AccentBrassBright, bold: true);
            content.AddChild(statsLbl);
        }

        content.AddChild(BuildDescriptionTray(itemDesc));

        var spacer = new Control { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        content.AddChild(spacer);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM GEAR", minHeight: 42f, fontSize: 13);
        claimBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        claimBtn.Pressed += () => ClaimItemRequested?.Invoke();
        content.AddChild(claimBtn);

        return card;
    }

    private PanelContainer BuildRelicColumn(VaultCacheState? vault, IContentCatalog catalog)
    {
        if (vault?.OfferedRelicId is not RelicDefId relicId)
        {
            return BuildUnavailableColumn(
                eyebrow: "ANCIENT RELIC",
                badgeText: "DEPLETED",
                title: "ALL RELICS OWNED",
                description: "All recoverable Astral Relics in this sector are already bound to your Commander.",
                buttonText: "ALL RELICS OWNED");
        }

        RelicDefinition? relic = catalog.Relics.TryGetValue(relicId, out RelicDefinition? found) ? found : null;
        RelicRarity rarity = relic?.Rarity ?? RelicRarity.Common;
        Color rarityColor = ForRelicRarity(rarity);
        string relicName = relic?.Name ?? relicId.Value;
        string relicDesc = relic?.Description ?? "Ancient pre-Breach artifact granting a persistent tactical effect.";

        PanelContainer card = CreateColumnShell(rarityColor, disabled: false, out VBoxContainer content);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(hdrRow);

        var eyebrow = new Label
        {
            Text = "ANCIENT RELIC",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.TextDim, 10);
        hdrRow.AddChild(eyebrow);

        hdrRow.AddChild(AstralUiKit.CreateBadge(rarity.ToString().ToUpperInvariant(), rarityColor, 9));

        var nameLbl = new Label
        {
            Text = relicName,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 18, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        content.AddChild(BuildDescriptionTray(relicDesc));

        var spacer = new Control { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        content.AddChild(spacer);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM RELIC", minHeight: 42f, fontSize: 13);
        claimBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        claimBtn.Pressed += () => ClaimRelicRequested?.Invoke();
        content.AddChild(claimBtn);

        return card;
    }

    private PanelContainer BuildSalvageCacheColumn(VaultCacheState? vault)
    {
        if (vault is null)
        {
            return BuildUnavailableColumn(
                eyebrow: "SALVAGE & CALIBRATION",
                badgeText: "UNAVAILABLE",
                title: "VAULT SEALED",
                description: "No active Reliquary Cache is currently unlocked.",
                buttonText: "UNAVAILABLE");
        }

        int salvageOffer = vault.SalvageOffer;
        PanelContainer card = CreateColumnShell(AstralPalette.ShieldCyan, disabled: false, out VBoxContainer content);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(hdrRow);

        var eyebrow = new Label
        {
            Text = "SALVAGE & CALIBRATION",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrow, AstralPalette.TextDim, 10);
        hdrRow.AddChild(eyebrow);

        hdrRow.AddChild(AstralUiKit.CreateBadge("CACHE", AstralPalette.ShieldCyan, 9));

        var headlineLbl = new Label
        {
            Text = $"+{salvageOffer} ◈ SALVAGE + UPGRADE 1 RANDOM CARD",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(headlineLbl, 17, AstralPalette.AccentBrassBright, bold: true);
        content.AddChild(headlineLbl);

        string desc =
            $"Inject +{salvageOffer} Salvage into your operational reserves and calibrate 1 random unupgraded schematic in your deck (-1 Energy cost or X+1).";
        content.AddChild(BuildDescriptionTray(desc));

        var spacer = new Control { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        content.AddChild(spacer);

        Button extractBtn = AstralUiKit.CreateSecondaryButton("EXTRACT CACHE", minHeight: 42f, fontSize: 13);
        extractBtn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        extractBtn.Pressed += () => ClaimSalvageCacheRequested?.Invoke();
        content.AddChild(extractBtn);

        return card;
    }

    private static PanelContainer BuildUnavailableColumn(
        string eyebrow,
        string badgeText,
        string title,
        string description,
        string buttonText)
    {
        PanelContainer card = CreateColumnShell(AstralPalette.Hairline, disabled: true, out VBoxContainer content);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(hdrRow);

        var eyebrowLbl = new Label
        {
            Text = eyebrow,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.TextDim, 10);
        hdrRow.AddChild(eyebrowLbl);

        hdrRow.AddChild(AstralUiKit.CreateBadge(badgeText, AstralPalette.TextDim, 9));

        var titleLbl = new Label
        {
            Text = title,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(titleLbl, 17, AstralPalette.TextMuted, bold: true);
        content.AddChild(titleLbl);

        content.AddChild(BuildDescriptionTray(description));

        var spacer = new Control { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        content.AddChild(spacer);

        Button btn = AstralUiKit.CreateSecondaryButton(buttonText, minHeight: 42f, fontSize: 12);
        btn.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        btn.Disabled = true;
        content.AddChild(btn);

        return card;
    }

    private static PanelContainer CreateColumnShell(Color accentColor, bool disabled, out VBoxContainer contentCol)
    {
        var card = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 330f),
            Modulate = disabled ? new Color(0.68f, 0.70f, 0.75f, 0.62f) : Colors.White
        };
        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                disabled ? AstralPalette.SurfaceInset : AstralPalette.SurfaceElevated,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: disabled ? 0 : 10));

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
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_top", 16);
        margin.AddThemeConstantOverride("margin_bottom", 18);
        shellCol.AddChild(margin);

        contentCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        contentCol.AddThemeConstantOverride("separation", 12);
        margin.AddChild(contentCol);

        return card;
    }

    private static PanelContainer BuildDescriptionTray(string text)
    {
        var tray = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        tray.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        tray.AddChild(margin);

        var rich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        rich.SetGlossaryText(text, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        margin.AddChild(rich);

        return tray;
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

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the salvage cache's extract button.</summary>
    internal void SmokeClaimSalvageCache() => ClaimSalvageCacheRequested?.Invoke();
}
