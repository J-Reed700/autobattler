using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Atmospheric Anomaly Shrine dossier displaying narrative lore via clickable GlossaryRichText,
/// Hull HP / Salvage telemetry, and matte tactical choice cards with risk/reward mono summaries.
/// </summary>
public sealed partial class AnomalyShrineView : Control
{
    private RunSnapshot? _snapshot;
    private bool _uiBuilt;

    private Label? _titleLabel;
    private GlossaryRichText? _descriptionRichText;
    private Label? _hpLabel;
    private Label? _salvageLabel;
    private VBoxContainer? _choicesCol;

    public event Action<int>? ChoiceSelected;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        if (_snapshot is not null)
        {
            ApplySnapshot(_snapshot);
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _snapshot = snapshot;
        BuildUiIfNeeded();
        ApplySnapshot(snapshot);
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
            scrimAlpha: 0.80f);
        AddChild(backdrop);

        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        scroll.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(scroll);

        var centerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        centerMargin.AddThemeConstantOverride("margin_left", 60);
        centerMargin.AddThemeConstantOverride("margin_right", 60);
        centerMargin.AddThemeConstantOverride("margin_top", 40);
        centerMargin.AddThemeConstantOverride("margin_bottom", 40);
        scroll.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        centerMargin.AddChild(center);

        var shrinePanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(820f, 0f)
        };
        shrinePanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.Hairline, 3, 1, 18));
        center.AddChild(shrinePanel);

        var shellCol = new VBoxContainer();
        shellCol.AddThemeConstantOverride("separation", 0);
        shrinePanel.AddChild(shellCol);

        // 2px top muted amethyst/brass strip
        Color shrineAccent = AstralPalette.FluxViolet.Lerp(AstralPalette.AccentBrass, 0.45f);
        shellCol.AddChild(AstralUiKit.CreateAccentStrip(shrineAccent, 2f));

        var innerMargin = new MarginContainer();
        innerMargin.AddThemeConstantOverride("margin_left", 32);
        innerMargin.AddThemeConstantOverride("margin_right", 32);
        innerMargin.AddThemeConstantOverride("margin_top", 24);
        innerMargin.AddThemeConstantOverride("margin_bottom", 28);
        shellCol.AddChild(innerMargin);

        var rootCol = new VBoxContainer();
        rootCol.AddThemeConstantOverride("separation", 16);
        innerMargin.AddChild(rootCol);

        // Dossier Header + Telemetry Readout
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 12);
        rootCol.AddChild(topRow);

        var eyebrowLbl = new Label
        {
            Text = "SECTOR ANOMALY // SIGNAL INTERCEPT",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, shrineAccent, 10);
        topRow.AddChild(eyebrowLbl);

        topRow.AddChild(AstralUiKit.CreateTelemetryCell("HULL HP", "75/75", out _hpLabel, AstralPalette.HpGreen, 14));
        topRow.AddChild(AstralUiKit.CreateVerticalRule(24f));
        topRow.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", "80 ◈", out _salvageLabel, AstralPalette.AccentBrass, 14));

        // Crisp Chakra Petch Title
        _titleLabel = new Label
        {
            Text = "Astral Anomaly",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(_titleLabel, 26, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        rootCol.AddChild(_titleLabel);

        rootCol.AddChild(new HSeparator());

        // Matte Inset Narrative Tray
        var descPanel = new PanelContainer();
        descPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        rootCol.AddChild(descPanel);

        var descMargin = new MarginContainer();
        descMargin.AddThemeConstantOverride("margin_left", 20);
        descMargin.AddThemeConstantOverride("margin_right", 20);
        descMargin.AddThemeConstantOverride("margin_top", 18);
        descMargin.AddThemeConstantOverride("margin_bottom", 18);
        descPanel.AddChild(descMargin);

        _descriptionRichText = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        descMargin.AddChild(_descriptionRichText);

        // Choices
        var choicesHdr = new Label { Text = "CHOOSE YOUR RESPONSE" };
        AstralUiKit.StyleEyebrowLabel(choicesHdr, AstralPalette.TextDim, 10);
        rootCol.AddChild(choicesHdr);

        _choicesCol = new VBoxContainer();
        _choicesCol.AddThemeConstantOverride("separation", 10);
        rootCol.AddChild(_choicesCol);
    }

    private void ApplySnapshot(RunSnapshot snapshot)
    {
        if (_hpLabel is not null)
        {
            bool lowHp = snapshot.Commander.CurrentHp <= snapshot.Commander.MaxHp * 0.35f;
            Color hpColor = lowHp ? AstralPalette.HpRed : AstralPalette.HpGreen;
            _hpLabel.Text = $"{snapshot.Commander.CurrentHp}/{snapshot.Commander.MaxHp}";
            _hpLabel.AddThemeColorOverride("font_color", hpColor);
        }

        if (_salvageLabel is not null)
        {
            _salvageLabel.Text = $"{snapshot.Inventory.Salvage} ◈";
        }

        AnomalyEventDefinition? evt = snapshot.PhaseState.ActiveEvent;
        if (_titleLabel is not null)
        {
            _titleLabel.Text = evt?.Title ?? "Dormant Shrine";
        }

        if (_descriptionRichText is not null)
        {
            string desc = evt?.Description ?? "The anomaly signal has already dissipated.";
            _descriptionRichText.SetGlossaryText(desc, fontSize: 15, baseColor: AstralPalette.TextPrimary);
        }

        if (_choicesCol is null)
        {
            return;
        }

        ClearChildren(_choicesCol);

        if (evt is null)
        {
            return;
        }

        for (int i = 0; i < evt.Choices.Count; i++)
        {
            AnomalyChoiceDefinition choice = evt.Choices[i];
            int choiceIndex = i;
            bool insufficientSalvage = choice.SalvageDelta < 0 && snapshot.Inventory.Salvage < -choice.SalvageDelta;

            _choicesCol.AddChild(BuildChoiceCard(choice, choiceIndex, insufficientSalvage));
        }
    }

    private PanelContainer BuildChoiceCard(AnomalyChoiceDefinition choice, int choiceIndex, bool insufficientSalvage)
    {
        StyleBoxFlat normalStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 6);
        StyleBoxFlat hoverStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceHover,
            AstralPalette.AccentBrass,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 8);

        var card = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = insufficientSalvage ? MouseFilterEnum.Pass : MouseFilterEnum.Stop,
            MouseDefaultCursorShape = insufficientSalvage ? CursorShape.Arrow : CursorShape.PointingHand,
            Modulate = insufficientSalvage ? new Color(0.65f, 0.67f, 0.72f, 0.62f) : Colors.White
        };
        card.AddThemeStyleboxOverride("panel", normalStyle);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        card.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 16);
        margin.AddChild(row);

        var infoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        infoCol.AddThemeConstantOverride("separation", 6);
        row.AddChild(infoCol);

        var label = new Label
        {
            Text = choice.Label,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(
            label,
            15,
            insufficientSalvage ? AstralPalette.TextMuted : AstralPalette.TextPrimary,
            semiBold: true);
        infoCol.AddChild(label);

        List<(string Text, Color Color)> outcomes = BuildOutcomeTokens(choice, insufficientSalvage);
        if (outcomes.Count > 0)
        {
            var summaryFlow = new HFlowContainer { MouseFilter = MouseFilterEnum.Ignore };
            summaryFlow.AddThemeConstantOverride("h_separation", 8);
            summaryFlow.AddThemeConstantOverride("v_separation", 4);
            infoCol.AddChild(summaryFlow);

            for (int i = 0; i < outcomes.Count; i++)
            {
                if (i > 0)
                {
                    var sep = new Label { Text = "·", MouseFilter = MouseFilterEnum.Ignore };
                    AstralUiKit.StyleMonoLabel(sep, 11, AstralPalette.TextDim, bold: true);
                    summaryFlow.AddChild(sep);
                }

                (string tokenText, Color tokenColor) = outcomes[i];
                var tokenLbl = new Label { Text = tokenText, MouseFilter = MouseFilterEnum.Ignore };
                AstralUiKit.StyleMonoLabel(tokenLbl, 11, tokenColor, bold: true, letterSpacing: 1);
                summaryFlow.AddChild(tokenLbl);
            }
        }

        string btnText = insufficientSalvage ? $"NEED {-choice.SalvageDelta} ◈" : "CHOOSE";
        Button chooseBtn = AstralUiKit.CreateSecondaryButton(btnText, minHeight: 38f, fontSize: 12);
        chooseBtn.CustomMinimumSize = new Vector2(136f, 38f);
        chooseBtn.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        chooseBtn.Disabled = insufficientSalvage;
        chooseBtn.Pressed += () => ChoiceSelected?.Invoke(choiceIndex);
        row.AddChild(chooseBtn);

        if (!insufficientSalvage)
        {
            bool cardHovered = false;
            bool btnHovered = false;

            void SyncHover()
            {
                card.AddThemeStyleboxOverride("panel", (cardHovered || btnHovered) ? hoverStyle : normalStyle);
            }

            card.MouseEntered += () =>
            {
                cardHovered = true;
                SyncHover();
            };
            card.MouseExited += () =>
            {
                cardHovered = false;
                SyncHover();
            };
            chooseBtn.MouseEntered += () =>
            {
                btnHovered = true;
                SyncHover();
            };
            chooseBtn.MouseExited += () =>
            {
                btnHovered = false;
                SyncHover();
            };
            card.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
                {
                    ChoiceSelected?.Invoke(choiceIndex);
                    card.AcceptEvent();
                }
            };
        }

        return card;
    }

    private static List<(string Text, Color Color)> BuildOutcomeTokens(AnomalyChoiceDefinition choice, bool insufficientSalvage)
    {
        var tokens = new List<(string Text, Color Color)>();

        if (choice.HpDelta != 0)
        {
            string sign = choice.HpDelta > 0 ? "+" : string.Empty;
            tokens.Add(($"{sign}{choice.HpDelta} HP", choice.HpDelta > 0 ? AstralPalette.HpGreen : AstralPalette.HpRed));
        }

        if (choice.MaxHpDelta != 0)
        {
            string sign = choice.MaxHpDelta > 0 ? "+" : string.Empty;
            tokens.Add(($"{sign}{choice.MaxHpDelta} MAX HP", choice.MaxHpDelta > 0 ? AstralPalette.HpGreen : AstralPalette.HpRed));
        }

        if (choice.SalvageDelta != 0)
        {
            string sign = choice.SalvageDelta > 0 ? "+" : string.Empty;
            Color color = choice.SalvageDelta > 0
                ? AstralPalette.AccentBrass
                : insufficientSalvage ? AstralPalette.HpRed : AstralPalette.AccentBrass;
            tokens.Add(($"{sign}{choice.SalvageDelta} ◈ SALVAGE", color));
        }

        if (choice.GrantRandomRelic)
        {
            tokens.Add(("RANDOM RELIC", AstralPalette.AccentBrass));
        }

        if (choice.GrantRandomItem)
        {
            tokens.Add(("CYBERNETIC GEAR", AstralPalette.FluxViolet));
        }

        if (choice.GrantRandomCard)
        {
            tokens.Add(("RANDOM CARD", AstralPalette.PlayerAccent));
        }

        if (choice.UpgradeRandomCard)
        {
            tokens.Add(("UPGRADE CARD", AstralPalette.ShieldCyan));
        }

        if (choice.RemoveRandomCard)
        {
            tokens.Add(("PURGE RANDOM CARD", AstralPalette.EnemyAccent));
        }

        return tokens;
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

    /// <summary>Presses CHOOSE on the choice at <paramref name="choiceIndex"/>.</summary>
    internal void SmokeChoose(int choiceIndex) => ChoiceSelected?.Invoke(choiceIndex);
}
