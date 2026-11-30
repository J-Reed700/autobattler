using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Cinematic AAA Act transition interstitial displayed after conquering an Act Boss.
/// Presents stark chapter completion typography, a Boss Relic dossier selection vault,
/// bonus Hero Cosmetic Trophy drops, compact Act Readiness telemetry, and the Advance CTA.
/// </summary>
public sealed partial class ActTransitionScreen : Control
{
    private RunSnapshot? _snapshot;
    private IContentCatalog? _catalog;
    private MetaProfile _metaProfile = MetaProfile.Empty;
    private string? _currentBackdropKey;
    private bool _uiBuilt;

    private Control? _backdropHost;
    private Label? _eyebrowLabel;
    private Label? _titleLabel;
    private Label? _subtitleLabel;
    private Label? _vaultStatusLabel;
    private HBoxContainer? _relicColumns;
    private VBoxContainer? _cosmeticTrophyHost;
    private HBoxContainer? _readinessStrip;
    private Control? _proceedButtonHost;

    public event Action<RelicDefId>? RelicSelected;
    public event Action? ProceedToNextActRequested;
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        if (_snapshot is not null && _catalog is not null)
        {
            ApplySnapshot(_snapshot, _catalog);
        }
    }

    /// <summary>
    /// Refreshes the transition screen with the latest run snapshot, content catalog, and optional meta profile.
    /// </summary>
    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog, MetaProfile? metaProfile = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        _catalog = catalog;
        _metaProfile = metaProfile ?? MetaProfile.Empty;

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

        _backdropHost = new Control { MouseFilter = MouseFilterEnum.Ignore };
        _backdropHost.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_backdropHost);
        UpdateBackdrop("bg_act2_forge_spire");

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
        outerMargin.AddThemeConstantOverride("margin_left", 64);
        outerMargin.AddThemeConstantOverride("margin_right", 64);
        outerMargin.AddThemeConstantOverride("margin_top", 36);
        outerMargin.AddThemeConstantOverride("margin_bottom", 36);
        scroll.AddChild(outerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerMargin.AddChild(center);

        var rootCol = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(940f, 0f),
            MouseFilter = MouseFilterEnum.Pass
        };
        rootCol.AddThemeConstantOverride("separation", 22);
        center.AddChild(rootCol);

        // Centered Cinematic Chapter Header
        var headerCol = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        headerCol.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(headerCol);

        _eyebrowLabel = new Label
        {
            Text = "ACT I COMPLETE  ·  SECTOR BREACHED",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_eyebrowLabel, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 3);
        headerCol.AddChild(_eyebrowLabel);

        _titleLabel = new Label
        {
            Text = "SECTOR BREACHED",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_titleLabel, 34, AstralPalette.TextPrimary, bold: true, letterSpacing: 2);
        headerCol.AddChild(_titleLabel);

        headerCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));

        _subtitleLabel = new Label
        {
            Text = "Approaching next sector.",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(_subtitleLabel, 15, AstralPalette.TextSecondary);
        headerCol.AddChild(_subtitleLabel);

        // Boss Relic Vault Dossiers
        var vaultSection = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        vaultSection.AddThemeConstantOverride("separation", 12);
        rootCol.AddChild(vaultSection);

        _vaultStatusLabel = new Label
        {
            Text = "SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_vaultStatusLabel, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        vaultSection.AddChild(_vaultStatusLabel);

        _relicColumns = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Pass
        };
        _relicColumns.AddThemeConstantOverride("separation", 16);
        vaultSection.AddChild(_relicColumns);

        _cosmeticTrophyHost = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass,
            Visible = false
        };
        _cosmeticTrophyHost.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(_cosmeticTrophyHost);

        // Compact Act Readiness Strip
        var readinessTray = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        readinessTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        rootCol.AddChild(readinessTray);

        var readinessMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        readinessMargin.AddThemeConstantOverride("margin_left", 20);
        readinessMargin.AddThemeConstantOverride("margin_right", 20);
        readinessMargin.AddThemeConstantOverride("margin_top", 12);
        readinessMargin.AddThemeConstantOverride("margin_bottom", 12);
        readinessTray.AddChild(readinessMargin);

        _readinessStrip = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _readinessStrip.AddThemeConstantOverride("separation", 20);
        readinessMargin.AddChild(_readinessStrip);

        // Primary CTA Row
        _proceedButtonHost = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Pass
        };
        rootCol.AddChild(_proceedButtonHost);
    }

    private void ApplySnapshot(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ActTransitionState transition = snapshot.PendingActTransition ?? new ActTransitionState(
            CompletedActNumber: snapshot.ActNumber,
            NextActNumber: Math.Min(snapshot.TotalActs, snapshot.ActNumber + 1),
            SalvageAwarded: 0,
            HpRestored: 0,
            MaxHpBonus: 0,
            RelicChoices: []);

        ActMapScreen.ActThemeInfo nextTheme = ActMapScreen.GetActTheme(transition.NextActNumber);
        UpdateBackdrop(nextTheme.BackdropKey);

        if (_eyebrowLabel is not null)
        {
            _eyebrowLabel.Text = $"ACT {ToRoman(transition.CompletedActNumber)} COMPLETE  ·  SECTOR BREACHED";
        }

        if (_titleLabel is not null)
        {
            _titleLabel.Text = nextTheme.Title;
        }

        if (_subtitleLabel is not null)
        {
            _subtitleLabel.Text =
                $"Act {transition.NextActNumber} of {snapshot.TotalActs} — {nextTheme.Subtitle}. " +
                "Systems repaired and tactical manifest synchronized for descent.";
        }

        PopulateRelicVault(transition, catalog);
        PopulateCosmeticTrophy(snapshot, transition, catalog);
        PopulateReadinessStrip(snapshot, transition);
        RebuildProceedButton();
    }

    private void PopulateCosmeticTrophy(RunSnapshot snapshot, ActTransitionState transition, IContentCatalog catalog)
    {
        if (_cosmeticTrophyHost is null)
        {
            return;
        }

        ClearChildren(_cosmeticTrophyHost);
        if (!transition.CosmeticReward.HasValue ||
            !catalog.Cosmetics.TryGetValue(transition.CosmeticReward.Value, out HeroCosmeticDefinition? cosmetic))
        {
            _cosmeticTrophyHost.Visible = false;
            return;
        }

        _cosmeticTrophyHost.Visible = true;
        _metaProfile = _metaProfile.UnlockCosmetic(cosmetic.Id);
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = _metaProfile.GetEquippedCosmetics(snapshot.CommanderId);
        bool isEquipped = equipped.TryGetValue(cosmetic.Slot, out CosmeticDefId eqId) && eqId == cosmetic.Id;

        _cosmeticTrophyHost.AddChild(AstralUiKit.BuildCosmeticDropShowcase(
            cosmetic: cosmetic,
            isEquipped: isEquipped,
            headerLabel: "BOSS TROPHY UNLOCKED (0 STATS · ADDED ON TOP)",
            onToggleEquip: () =>
            {
                CosmeticDefId? nextVal = isEquipped ? null : cosmetic.Id;
                _metaProfile = _metaProfile.EquipCosmetic(snapshot.CommanderId, cosmetic.Slot, nextVal);
                EquipCosmeticRequested?.Invoke(snapshot.CommanderId, cosmetic.Slot, nextVal);
                PopulateCosmeticTrophy(snapshot, transition, catalog);
            }));
    }

    private void PopulateReadinessStrip(RunSnapshot snapshot, ActTransitionState transition)
    {
        if (_readinessStrip is null)
        {
            return;
        }

        ClearChildren(_readinessStrip);

        string hpDetail = transition.MaxHpBonus > 0
            ? $"{snapshot.CurrentHp}/{snapshot.MaxHp}  (+{transition.HpRestored} HP, +{transition.MaxHpBonus} MAX)"
            : $"{snapshot.CurrentHp}/{snapshot.MaxHp}  (+{transition.HpRestored} REPAIRED)";
        Color hpColor = snapshot.CurrentHp <= snapshot.MaxHp * 0.35f
            ? AstralPalette.EnemyAccent
            : AstralPalette.HpGreen;

        _readinessStrip.AddChild(AstralUiKit.CreateTelemetryCell("COMMANDER HP", hpDetail, out _, hpColor, valueFontSize: 13));
        _readinessStrip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        string salvageText = transition.SalvageAwarded > 0
            ? $"{snapshot.Salvage}  (+{transition.SalvageAwarded})"
            : snapshot.Salvage.ToString();
        _readinessStrip.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", salvageText, out _, AstralPalette.AccentBrass, valueFontSize: 13));
        _readinessStrip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        _readinessStrip.AddChild(AstralUiKit.CreateTelemetryCell("DECK SIZE", $"{snapshot.Deck.Count} CARDS", out _, AstralPalette.TextPrimary, valueFontSize: 13));
        _readinessStrip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        BreachDepthModifiers depthMods = BreachDepthModifiers.ForDepth(snapshot.BreachDepth);
        _readinessStrip.AddChild(AstralUiKit.CreateTelemetryCell("BREACH DEPTH", $"D{snapshot.BreachDepth} · {depthMods.Title.ToUpperInvariant()}", out _, AstralPalette.TextSecondary, valueFontSize: 13));
    }

    private void PopulateRelicVault(ActTransitionState transition, IContentCatalog catalog)
    {
        bool anyClaimed = transition.ClaimedRelicId.HasValue;

        if (_vaultStatusLabel is not null)
        {
            _vaultStatusLabel.Text = transition.RelicChoices.Count == 0
                ? "SANCTUM ARMORY  ·  VAULT DEPLETED"
                : anyClaimed
                    ? "SANCTUM ARMORY  ·  BOSS RELIC ACQUIRED"
                    : "SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC";
            _vaultStatusLabel.AddThemeColorOverride(
                "font_color",
                anyClaimed ? AstralPalette.HpGreen : AstralPalette.TextSecondary);
        }

        if (_relicColumns is null)
        {
            return;
        }

        ClearChildren(_relicColumns);

        if (transition.RelicChoices.Count == 0)
        {
            var emptyTray = new PanelContainer
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                MouseFilter = MouseFilterEnum.Ignore
            };
            emptyTray.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));

            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left", 20);
            margin.AddThemeConstantOverride("margin_right", 20);
            margin.AddThemeConstantOverride("margin_top", 18);
            margin.AddThemeConstantOverride("margin_bottom", 18);
            emptyTray.AddChild(margin);

            var emptyLabel = new Label
            {
                Text = "All Boss Relics in this Sanctum Vault have already been acquired.",
                HorizontalAlignment = HorizontalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleBodyLabel(emptyLabel, 14, AstralPalette.TextMuted);
            margin.AddChild(emptyLabel);

            _relicColumns.AddChild(emptyTray);
            return;
        }

        int count = Math.Min(3, transition.RelicChoices.Count);
        for (int i = 0; i < count; i++)
        {
            RelicDefId relicId = transition.RelicChoices[i];
            if (!catalog.Relics.TryGetValue(relicId, out RelicDefinition? relic))
            {
                continue;
            }

            bool isThisClaimed = transition.ClaimedRelicId == relicId;
            bool isDimmed = anyClaimed && !isThisClaimed;
            _relicColumns.AddChild(BuildRelicDossier(relic, isThisClaimed, anyClaimed, isDimmed));
        }
    }

    private PanelContainer BuildRelicDossier(
        RelicDefinition relic,
        bool isThisClaimed,
        bool anyClaimed,
        bool isDimmed)
    {
        StyleBoxFlat normalStyle = AstralUiKit.MakeTacticalPanel(
            isThisClaimed ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceBase,
            isThisClaimed ? AstralPalette.AccentBrass : AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: isDimmed ? 4 : 14);

        StyleBoxFlat hoverStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.AccentBrass,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 16);

        var dossier = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(280f, 224f),
            MouseFilter = MouseFilterEnum.Pass,
            Modulate = isDimmed ? new Color(0.68f, 0.70f, 0.76f, 0.68f) : Colors.White
        };
        dossier.AddThemeStyleboxOverride("panel", normalStyle);

        if (!anyClaimed)
        {
            dossier.MouseEntered += () => dossier.AddThemeStyleboxOverride("panel", hoverStyle);
            dossier.MouseExited += () => dossier.AddThemeStyleboxOverride("panel", normalStyle);
        }

        var shell = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        shell.AddThemeConstantOverride("separation", 0);
        dossier.AddChild(shell);

        // Crisp 2px top brass bar
        Color topBarColor = isDimmed ? AstralPalette.HairlineStrong : AstralPalette.AccentBrass;
        shell.AddChild(AstralUiKit.CreateAccentStrip(topBarColor, 2.0f));

        var margin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_top", 14);
        margin.AddThemeConstantOverride("margin_bottom", 14);
        shell.AddChild(margin);

        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        col.AddThemeConstantOverride("separation", 10);
        margin.AddChild(col);

        var headerRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        headerRow.AddThemeConstantOverride("separation", 8);
        col.AddChild(headerRow);

        var rarityLbl = new Label
        {
            Text = $"{relic.Rarity.ToString().ToUpperInvariant()} RELIC",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(rarityLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        headerRow.AddChild(rarityLbl);

        if (isThisClaimed)
        {
            var claimedLbl = new Label
            {
                Text = "CLAIMED",
                MouseFilter = MouseFilterEnum.Ignore
            };
            AstralUiKit.StyleMonoLabel(claimedLbl, 10, AstralPalette.HpGreen, bold: true, letterSpacing: 1);
            headerRow.AddChild(claimedLbl);
        }

        var nameLabel = new Label
        {
            Text = relic.Name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(nameLabel, 18, AstralPalette.TextPrimary, bold: true);
        col.AddChild(nameLabel);

        var descText = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        descText.SetGlossaryText(relic.Description, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        col.AddChild(descText);

        Button claimBtn;
        if (isThisClaimed)
        {
            claimBtn = AstralUiKit.CreateSecondaryButton("RELIC CLAIMED", minHeight: 38f, fontSize: 12);
            claimBtn.Disabled = true;
        }
        else if (anyClaimed)
        {
            claimBtn = AstralUiKit.CreateGhostButton("UNAVAILABLE", minHeight: 38f, fontSize: 11);
            claimBtn.Disabled = true;
        }
        else
        {
            claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM RELIC", minHeight: 38f, fontSize: 12);
            RelicDefId capturedId = relic.Id;
            claimBtn.Pressed += () => RelicSelected?.Invoke(capturedId);
        }

        col.AddChild(claimBtn);
        return dossier;
    }

    private void RebuildProceedButton()
    {
        if (_proceedButtonHost is null)
        {
            return;
        }

        ClearChildren(_proceedButtonHost);

        Button proceedBtn = AstralUiKit.CreatePrimaryButton("ADVANCE TO NEXT ACT", minHeight: 48f, fontSize: 15);
        proceedBtn.CustomMinimumSize = new Vector2(340f, 48f);
        proceedBtn.Pressed += () => ProceedToNextActRequested?.Invoke();
        _proceedButtonHost.AddChild(proceedBtn);
    }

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
        _backdropHost.AddChild(AstralUiKit.CreateBackdropLayer(resolvedKey, AstralPalette.VoidBg, scrimAlpha: 0.80f));
    }

    private static string ToRoman(int number) => number switch
    {
        1 => "I",
        2 => "II",
        3 => "III",
        4 => "IV",
        5 => "V",
        _ => number.ToString()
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

    /// <summary>Presses the claim button of the offered relic <paramref name="relicId"/>.</summary>
    internal void SmokeClaimRelic(RelicDefId relicId) => RelicSelected?.Invoke(relicId);

    /// <summary>Presses the proceed-to-next-act button.</summary>
    internal void SmokeProceed() => ProceedToNextActRequested?.Invoke();
}
