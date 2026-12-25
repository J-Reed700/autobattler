using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Glossary;

/// <summary>Manages the glossary scrim, breadcrumb bar, card stack layer, and viewport-aware card sizing.</summary>
internal sealed class GlossaryStageView
{
    private readonly Control _stackStage;
    private readonly PanelContainer _breadcrumbBar;
    private readonly HBoxContainer _breadcrumbTrail;
    private readonly Control _cardsLayer;

    public GlossaryStageView(
        Control host,
        Action onPop,
        Action onCloseAll,
        Control.GuiInputEventHandler onBackInput)
    {
        host.AddChild(BuildScrimButton(onPop, onBackInput));

        _stackStage = BuildStackStage();
        host.AddChild(_stackStage);

        (_breadcrumbBar, _breadcrumbTrail) = BuildBreadcrumbBar(_stackStage, onCloseAll, onBackInput);

        _cardsLayer = new Control { MouseFilter = Control.MouseFilterEnum.Pass };
        _cardsLayer.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _stackStage.AddChild(_cardsLayer);
    }

    public Control CardsLayer => _cardsLayer;

    public void ClearVisuals()
    {
        NodeChildren.Clear(_cardsLayer);
        NodeChildren.Clear(_breadcrumbTrail);
        _breadcrumbBar.Visible = false;
    }

    public void RebuildBreadcrumbs(IReadOnlyList<GlossaryStackState.GlossaryFrame> frames, Action<int> onPopTo)
    {
        _breadcrumbBar.Visible = frames.Count > 1;
        if (frames.Count <= 1)
        {
            return;
        }

        for (int i = 0; i < frames.Count; i++)
        {
            if (i > 0)
            {
                AddBreadcrumbChevron();
            }

            GlossaryEntry entry = GlossaryLookup.Get(frames[i].KeywordId);
            bool isCurrent = i == frames.Count - 1;
            int targetIndex = i;
            Button pill = GlossaryWidgets.MakeBreadcrumbPill(entry.Title, isCurrent);
            if (!isCurrent)
            {
                pill.Pressed += () => onPopTo(targetIndex);
            }

            _breadcrumbTrail.AddChild(pill);
        }
    }

    public void RefitAndCenterCards(float viewportHeight)
    {
        float effectiveMaxHeight = viewportHeight > 220.0f
            ? MathF.Min(GlossaryPalette.MaxCardHeight, viewportHeight - 180.0f)
            : GlossaryPalette.MaxCardHeight;

        float topCardHeight = 180.0f;
        foreach (Node child in _cardsLayer.GetChildren())
        {
            if (child is PanelContainer card && FitCard(card, effectiveMaxHeight) is { } topHeight)
            {
                topCardHeight = topHeight;
            }
        }

        float verticalBias = _breadcrumbBar.Visible ? 20.0f : 0.0f;
        float maxHalfHeight = viewportHeight > 220.0f ? (viewportHeight * 0.5f) - 48.0f : topCardHeight * 0.5f;
        float halfH = MathF.Min(topCardHeight * 0.5f, maxHalfHeight);
        _stackStage.OffsetTop = -halfH + verticalBias;
        _stackStage.OffsetBottom = halfH + verticalBias;
    }

    private void AddBreadcrumbChevron()
    {
        var chevron = new Label { Text = "›", VerticalAlignment = VerticalAlignment.Center };
        chevron.AddThemeFontSizeOverride("font_size", 12);
        chevron.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
        _breadcrumbTrail.AddChild(chevron);
    }

    private static float? FitCard(PanelContainer card, float maxHeight)
    {
        int depthFromTop = card.GetMeta("depth_from_top").AsInt32();
        card.CustomMinimumSize = new Vector2(GlossaryPalette.CardWidth, 0.0f);
        card.Size = new Vector2(GlossaryPalette.CardWidth, 1.0f);

        float fittedHeight = MeasureFittedCardHeight(card, maxHeight);
        card.Size = new Vector2(GlossaryPalette.CardWidth, fittedHeight);
        card.PivotOffset = new Vector2(GlossaryPalette.CardWidth * 0.5f, fittedHeight * 0.5f);

        if (depthFromTop > 0)
        {
            card.Position = new Vector2(14.0f * depthFromTop, -12.0f * depthFromTop);
            return null;
        }

        card.Position = Vector2.Zero;
        return fittedHeight;
    }

    private static float MeasureFittedCardHeight(PanelContainer card, float maxHeight)
    {
        float minY = card.GetCombinedMinimumSize().Y;
        if (card.FindChild("GlossaryBodyRichText", recursive: true, owned: false) is RichTextLabel rich)
        {
            float contentH = rich.GetContentHeight();
            if (contentH > 0.0f)
            {
                rich.CustomMinimumSize = new Vector2(rich.CustomMinimumSize.X, MathF.Min(contentH + 6.0f, maxHeight - 120.0f));
                minY = card.GetCombinedMinimumSize().Y;
            }
        }

        return Math.Clamp(minY, 136.0f, maxHeight);
    }

    private static Button BuildScrimButton(Action onPop, Control.GuiInputEventHandler onBackInput)
    {
        var scrim = new Button
        {
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var scrimStyle = new StyleBoxFlat { BgColor = GlossaryPalette.ScrimColor };
        scrim.AddThemeStyleboxOverride("normal", scrimStyle);
        scrim.AddThemeStyleboxOverride("hover", scrimStyle);
        scrim.AddThemeStyleboxOverride("pressed", scrimStyle);
        scrim.AddThemeStyleboxOverride("focus", scrimStyle);
        scrim.Pressed += onPop;
        scrim.GuiInput += onBackInput;
        return scrim;
    }

    private static Control BuildStackStage() => new()
    {
        AnchorLeft = 0.5f,
        AnchorRight = 0.5f,
        AnchorTop = 0.5f,
        AnchorBottom = 0.5f,
        OffsetLeft = -GlossaryPalette.CardWidth * 0.5f,
        OffsetRight = GlossaryPalette.CardWidth * 0.5f,
        OffsetTop = -140.0f,
        OffsetBottom = 140.0f,
        MouseFilter = Control.MouseFilterEnum.Pass
    };

    private static (PanelContainer Bar, HBoxContainer Trail) BuildBreadcrumbBar(
        Control stackStage,
        Action onCloseAll,
        Control.GuiInputEventHandler onBackInput)
    {
        var bar = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.0f,
            AnchorBottom = 0.0f,
            GrowHorizontal = Control.GrowDirection.Both,
            GrowVertical = Control.GrowDirection.Begin,
            OffsetTop = -16.0f,
            OffsetBottom = -16.0f,
            Visible = false,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        bar.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(GlossaryPalette.BreadcrumbBarBg, AstralPalette.PanelBorder, cornerRadius: 4, borderWidth: 1, shadowSize: 8));
        bar.GuiInput += onBackInput;
        stackStage.AddChild(bar);

        HBoxContainer barRow = AddBreadcrumbBarFrame(bar);
        var trail = new HBoxContainer();
        trail.AddThemeConstantOverride("separation", 4);
        barRow.AddChild(trail);
        barRow.AddChild(new VSeparator());

        var hintLabel = new Label { Text = "ESC / CLICK OUTSIDE TO BACK", VerticalAlignment = VerticalAlignment.Center };
        hintLabel.AddThemeFontSizeOverride("font_size", 10);
        hintLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
        barRow.AddChild(hintLabel);

        Button closeAllBtn = GlossaryWidgets.MakeCloseAllButton("CLOSE ALL [✕]");
        closeAllBtn.Pressed += onCloseAll;
        barRow.AddChild(closeAllBtn);
        return (bar, trail);
    }

    private static HBoxContainer AddBreadcrumbBarFrame(PanelContainer bar)
    {
        var barMargin = new MarginContainer();
        barMargin.AddThemeConstantOverride("margin_left", 12);
        barMargin.AddThemeConstantOverride("margin_right", 12);
        barMargin.AddThemeConstantOverride("margin_top", 6);
        barMargin.AddThemeConstantOverride("margin_bottom", 6);
        bar.AddChild(barMargin);

        var barRow = new HBoxContainer();
        barRow.AddThemeConstantOverride("separation", 10);
        barMargin.AddChild(barRow);
        return barRow;
    }
}
