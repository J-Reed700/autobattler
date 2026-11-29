using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Global BG3 / Downsample-inspired multi-depth stacked keyword tooltip overlay.
/// Displays up to 4 visually stacked cards with breadcrumb navigation, related keyword chips,
/// and recursive clickable glossary links.
/// </summary>
public sealed partial class GlossaryStackOverlay : Control
{
    private const float CardWidth = 440.0f;
    private const float MaxCardHeight = 460.0f;
    private const int MaxVisibleCards = 4;

    private static readonly Color ScrimColor = new(0.012f, 0.015f, 0.022f, 0.78f);
    private static readonly Color CardBgColor = AstralPalette.SurfaceBase;
    private static readonly Color BreadcrumbBarBg = AstralPalette.SurfaceInset;
    private static readonly Color ChipBgColor = AstralPalette.PanelBg;

    private readonly GlossaryStackState _stack = new();

    private Button? _scrimButton;
    private Control? _stackStage;
    private PanelContainer? _breadcrumbBar;
    private HBoxContainer? _breadcrumbTrail;
    private Control? _cardsLayer;
    private Tween? _pushTween;
    private bool _uiBuilt;
    private bool _hubSubscribed;
    private bool _viewportResizeWired;

    public override void _Ready()
    {
        BuildUiIfNeeded();

        if (!_hubSubscribed)
        {
            _hubSubscribed = true;
            GlossaryHub.KeywordOpened += OnKeywordOpened;
            GlossaryHub.StackCloseAllRequested += OnStackCloseAllRequested;
        }

        if (!_viewportResizeWired && GetViewport() is Viewport vp)
        {
            _viewportResizeWired = true;
            vp.SizeChanged += OnViewportSizeChanged;
        }
    }

    public override void _ExitTree()
    {
        if (_hubSubscribed)
        {
            _hubSubscribed = false;
            GlossaryHub.KeywordOpened -= OnKeywordOpened;
            GlossaryHub.StackCloseAllRequested -= OnStackCloseAllRequested;
        }

        if (_viewportResizeWired && GetViewport() is Viewport vp)
        {
            _viewportResizeWired = false;
            vp.SizeChanged -= OnViewportSizeChanged;
        }
    }

    private void OnViewportSizeChanged()
    {
        if (Visible && !_stack.IsEmpty)
        {
            CallDeferred(MethodName.RefitAndCenterCards);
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
            Pop();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
        {
            Pop();
            GetViewport().SetInputAsHandled();
        }
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        ZIndex = 300;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        Visible = false;

        // Full-screen semi-transparent backdrop scrim consuming outside clicks -> Pop()
        _scrimButton = new Button
        {
            FocusMode = FocusModeEnum.None,
            MouseFilter = MouseFilterEnum.Stop
        };
        _scrimButton.SetAnchorsPreset(LayoutPreset.FullRect);

        var scrimStyle = new StyleBoxFlat
        {
            BgColor = ScrimColor,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 0,
            BorderWidthBottom = 0
        };
        _scrimButton.AddThemeStyleboxOverride("normal", scrimStyle);
        _scrimButton.AddThemeStyleboxOverride("hover", scrimStyle);
        _scrimButton.AddThemeStyleboxOverride("pressed", scrimStyle);
        _scrimButton.AddThemeStyleboxOverride("focus", scrimStyle);
        _scrimButton.Pressed += Pop;
        _scrimButton.GuiInput += OnBackInput;
        AddChild(_scrimButton);

        // Centered stage dynamically sized to the top card's fitted content footprint
        _stackStage = new Control
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -CardWidth * 0.5f,
            OffsetRight = CardWidth * 0.5f,
            OffsetTop = -140.0f,
            OffsetBottom = 140.0f,
            MouseFilter = MouseFilterEnum.Pass
        };
        AddChild(_stackStage);

        // Breadcrumb Navigation Bar pinned slightly above the card stack
        _breadcrumbBar = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.0f,
            AnchorBottom = 0.0f,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Begin,
            OffsetTop = -16.0f,
            OffsetBottom = -16.0f,
            Visible = false,
            MouseFilter = MouseFilterEnum.Stop
        };
        _breadcrumbBar.AddThemeStyleboxOverride(
            "panel",
            AstralPalette.MakePanelStyle(BreadcrumbBarBg, AstralPalette.PanelBorder, cornerRadius: 8, borderWidth: 1));
        _breadcrumbBar.GuiInput += OnBackInput;
        _stackStage.AddChild(_breadcrumbBar);

        var barMargin = new MarginContainer();
        barMargin.AddThemeConstantOverride("margin_left", 12);
        barMargin.AddThemeConstantOverride("margin_right", 12);
        barMargin.AddThemeConstantOverride("margin_top", 6);
        barMargin.AddThemeConstantOverride("margin_bottom", 6);
        _breadcrumbBar.AddChild(barMargin);

        var barRow = new HBoxContainer();
        barRow.AddThemeConstantOverride("separation", 10);
        barMargin.AddChild(barRow);

        _breadcrumbTrail = new HBoxContainer();
        _breadcrumbTrail.AddThemeConstantOverride("separation", 4);
        barRow.AddChild(_breadcrumbTrail);

        var sep = new VSeparator();
        barRow.AddChild(sep);

        var hintLabel = new Label
        {
            Text = "ESC / CLICK OUTSIDE TO BACK",
            VerticalAlignment = VerticalAlignment.Center
        };
        hintLabel.AddThemeFontSizeOverride("font_size", 10);
        hintLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
        barRow.AddChild(hintLabel);

        var closeAllBtn = MakeActionButton("CLOSE ALL [✕]", AstralPalette.EnemyAccent);
        closeAllBtn.Pressed += CloseAll;
        barRow.AddChild(closeAllBtn);

        // Stacked cards layer
        _cardsLayer = new Control
        {
            MouseFilter = MouseFilterEnum.Pass
        };
        _cardsLayer.SetAnchorsPreset(LayoutPreset.FullRect);
        _stackStage.AddChild(_cardsLayer);
    }

    private void OnKeywordOpened(string keywordId)
    {
        GlossaryEntry? entry = KeywordGlossary.FindById(keywordId);
        if (entry is null)
        {
            return;
        }

        BuildUiIfNeeded();

        string? previousTopId = _stack.Top?.KeywordId;
        long nowMs = (long)Time.GetTicksMsec();
        _stack.Push(entry.Id, nowMs);

        bool animateTop = !string.Equals(previousTopId, _stack.Top?.KeywordId, StringComparison.OrdinalIgnoreCase);
        RebuildVisuals(animateTop);
        Visible = !_stack.IsEmpty;
    }

    private void OnStackCloseAllRequested()
    {
        CloseAll();
    }

    private void Pop()
    {
        _stack.Pop();
        if (_stack.IsEmpty)
        {
            ClearVisuals();
            Visible = false;
            return;
        }

        RebuildVisuals(animateTop: false);
    }

    private void PopTo(int index)
    {
        _stack.PopTo(index);
        if (_stack.IsEmpty)
        {
            ClearVisuals();
            Visible = false;
            return;
        }

        RebuildVisuals(animateTop: false);
    }

    private void CloseAll()
    {
        _stack.Reset();
        ClearVisuals();
        Visible = false;
    }

    private void ClearVisuals()
    {
        _pushTween?.Kill();
        _pushTween = null;

        if (_cardsLayer is not null)
        {
            foreach (Node child in _cardsLayer.GetChildren())
            {
                _cardsLayer.RemoveChild(child);
                child.QueueFree();
            }
        }

        if (_breadcrumbTrail is not null)
        {
            foreach (Node child in _breadcrumbTrail.GetChildren())
            {
                _breadcrumbTrail.RemoveChild(child);
                child.QueueFree();
            }
        }

        if (_breadcrumbBar is not null)
        {
            _breadcrumbBar.Visible = false;
        }
    }

    private void RebuildVisuals(bool animateTop)
    {
        if (_cardsLayer is null || _breadcrumbBar is null || _breadcrumbTrail is null)
        {
            return;
        }

        ClearVisuals();

        IReadOnlyList<GlossaryStackState.GlossaryFrame> frames = _stack.Frames;
        if (frames.Count == 0)
        {
            Visible = false;
            return;
        }

        RebuildBreadcrumbs(frames);

        int visibleCount = Math.Min(MaxVisibleCards, frames.Count);
        int startIndex = frames.Count - visibleCount;
        Control? topCard = null;

        for (int i = startIndex; i < frames.Count; i++)
        {
            GlossaryEntry? entry = KeywordGlossary.FindById(frames[i].KeywordId);
            if (entry is null)
            {
                continue;
            }

            int depthFromTop = (frames.Count - 1) - i;
            PanelContainer card = BuildCard(entry, isTop: depthFromTop == 0);
            card.SetMeta("depth_from_top", depthFromTop);
            _cardsLayer.AddChild(card);

            if (depthFromTop > 0)
            {
                float scale = 1.0f - (0.045f * depthFromTop);
                card.Scale = new Vector2(scale, scale);
                card.Modulate = new Color(1.0f, 1.0f, 1.0f, MathF.Max(0.15f, 1.0f - (0.22f * depthFromTop)));
                SetMouseFilterRecursive(card, MouseFilterEnum.Ignore);
            }
            else
            {
                card.Scale = Vector2.One;
                card.Modulate = Colors.White;
                topCard = card;
            }
        }

        RefitAndCenterCards();
        CallDeferred(MethodName.RefitAndCenterCards);

        if (animateTop && topCard is not null)
        {
            PlayPushTween(topCard);
        }
    }

    private void RefitAndCenterCards()
    {
        if (_cardsLayer is null || _stackStage is null)
        {
            return;
        }

        float topCardHeight = 180.0f;
        float viewportHeight = GetViewportRect().Size.Y;
        float effectiveMaxHeight = viewportHeight > 220.0f
            ? MathF.Min(MaxCardHeight, viewportHeight - 180.0f)
            : MaxCardHeight;

        foreach (Node child in _cardsLayer.GetChildren())
        {
            if (child is not PanelContainer card)
            {
                continue;
            }

            int depthFromTop = card.HasMeta("depth_from_top") ? card.GetMeta("depth_from_top").AsInt32() : 0;

            // Lock card width first so RichTextLabel & wrapped labels calculate true wrapped height at CardWidth,
            // then collapse strictly to the fitted content height without stretching past the viewport.
            card.CustomMinimumSize = new Vector2(CardWidth, 0.0f);
            card.Size = new Vector2(CardWidth, 1.0f);

            float fittedHeight = MeasureFittedCardHeight(card, effectiveMaxHeight);
            card.Size = new Vector2(CardWidth, fittedHeight);
            card.PivotOffset = new Vector2(CardWidth * 0.5f, fittedHeight * 0.5f);

            if (depthFromTop > 0)
            {
                card.Position = new Vector2(14.0f * depthFromTop, -12.0f * depthFromTop);
            }
            else
            {
                card.Position = Vector2.Zero;
                topCardHeight = fittedHeight;
            }
        }

        float verticalBias = _breadcrumbBar is { Visible: true } ? 20.0f : 0.0f;
        float maxHalfHeight = viewportHeight > 220.0f ? (viewportHeight * 0.5f) - 48.0f : topCardHeight * 0.5f;
        float halfH = MathF.Min(topCardHeight * 0.5f, maxHalfHeight);
        _stackStage.OffsetTop = -halfH + verticalBias;
        _stackStage.OffsetBottom = halfH + verticalBias;
    }

    private static float MeasureFittedCardHeight(PanelContainer card, float maxHeight)
    {
        float minY = card.GetCombinedMinimumSize().Y;

        // If RichTextLabel has not yet inflated container minimum size, incorporate its rendered content height directly.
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

    private void RebuildBreadcrumbs(IReadOnlyList<GlossaryStackState.GlossaryFrame> frames)
    {
        if (_breadcrumbBar is null || _breadcrumbTrail is null)
        {
            return;
        }

        _breadcrumbBar.Visible = frames.Count > 1;
        if (frames.Count <= 1)
        {
            return;
        }

        for (int i = 0; i < frames.Count; i++)
        {
            if (i > 0)
            {
                var chevron = new Label
                {
                    Text = "›",
                    VerticalAlignment = VerticalAlignment.Center
                };
                chevron.AddThemeFontSizeOverride("font_size", 12);
                chevron.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
                _breadcrumbTrail.AddChild(chevron);
            }

            GlossaryEntry? entry = KeywordGlossary.FindById(frames[i].KeywordId);
            string title = entry?.Title ?? frames[i].KeywordId;
            Color accent = entry?.Accent ?? AstralPalette.PlayerAccent;
            bool isCurrent = i == frames.Count - 1;

            int targetIndex = i;
            Button pill = MakeBreadcrumbPill(title, accent, isCurrent);
            if (!isCurrent)
            {
                pill.Pressed += () => PopTo(targetIndex);
            }

            _breadcrumbTrail.AddChild(pill);
        }
    }

    private PanelContainer BuildCard(GlossaryEntry entry, bool isTop)
    {
        const float contentWidth = CardWidth - 40.0f; // 440 - (18 left + 18 right + 4 border)

        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(CardWidth, 0.0f),
            SizeFlagsVertical = SizeFlags.ShrinkBegin,
            ClipContents = true,
            MouseFilter = isTop ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore
        };

        if (isTop)
        {
            card.GuiInput += OnBackInput;
        }

        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            CardBgColor,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 18);
        card.AddThemeStyleboxOverride("panel", panelStyle);

        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkBegin
        };
        rootCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(rootCol);

        // Crisp 2px top architectural indicator strip
        rootCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f));

        // Clean matte header
        rootCol.AddChild(BuildCardHeader(entry, isTop));

        // Body content area (shrink-to-fit vertically so there is zero wasted empty height)
        var contentMargin = new MarginContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkBegin
        };
        contentMargin.AddThemeConstantOverride("margin_left", 18);
        contentMargin.AddThemeConstantOverride("margin_right", 18);
        contentMargin.AddThemeConstantOverride("margin_top", 12);
        contentMargin.AddThemeConstantOverride("margin_bottom", 16);
        rootCol.AddChild(contentMargin);

        var bodyCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkBegin
        };
        bodyCol.AddThemeConstantOverride("separation", 10);
        contentMargin.AddChild(bodyCol);

        // Meta subtitle in muted uppercase mono
        var metaLabel = new Label
        {
            Text = entry.Meta.ToUpperInvariant(),
            CustomMinimumSize = new Vector2(contentWidth, 0.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(metaLabel, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        bodyCol.AddChild(metaLabel);

        // Subtle neutral hairline divider
        var divider = new ColorRect
        {
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            Color = AstralPalette.Hairline,
            MouseFilter = MouseFilterEnum.Ignore
        };
        bodyCol.AddChild(divider);

        // Clickable glossary body sized cleanly to its wrapped text height
        var richBody = new GlossaryRichText
        {
            Name = "GlossaryBodyRichText",
            CustomMinimumSize = new Vector2(contentWidth, 0.0f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkBegin,
            MouseFilter = isTop ? MouseFilterEnum.Pass : MouseFilterEnum.Ignore
        };
        richBody.SetGlossaryText(
            entry.Body,
            fontSize: 13,
            baseColor: AstralPalette.TextPrimary,
            excludeKeywordId: entry.Id);
        bodyCol.AddChild(richBody);

        // "SEE ALSO" Related Keywords HFlowContainer
        List<GlossaryEntry> relatedEntries = ResolveRelatedEntries(entry);
        if (relatedEntries.Count > 0)
        {
            var seeAlsoSep = new ColorRect
            {
                CustomMinimumSize = new Vector2(0.0f, 1.0f),
                Color = new Color(AstralPalette.PanelBorder.R, AstralPalette.PanelBorder.G, AstralPalette.PanelBorder.B, 0.35f),
                MouseFilter = MouseFilterEnum.Ignore
            };
            bodyCol.AddChild(seeAlsoSep);

            var seeAlsoLabel = new Label
            {
                Text = "SEE ALSO"
            };
            seeAlsoLabel.AddThemeFontSizeOverride("font_size", 10);
            seeAlsoLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
            bodyCol.AddChild(seeAlsoLabel);

            var flow = new HFlowContainer
            {
                CustomMinimumSize = new Vector2(contentWidth, 0.0f),
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            flow.AddThemeConstantOverride("h_separation", 6);
            flow.AddThemeConstantOverride("v_separation", 6);
            bodyCol.AddChild(flow);

            for (int i = 0; i < relatedEntries.Count; i++)
            {
                GlossaryEntry related = relatedEntries[i];
                Button chip = MakeRelatedChip(related);
                if (isTop)
                {
                    string targetId = related.Id;
                    chip.Pressed += () => GlossaryHub.Open(targetId);
                }

                flow.AddChild(chip);
            }
        }

        return card;
    }

    private Control BuildCardHeader(GlossaryEntry entry, bool isTop)
    {
        var headerPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass
        };
        var hdrStyle = new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceElevated,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1
        };
        headerPanel.AddThemeStyleboxOverride("panel", hdrStyle);

        var headerMargin = new MarginContainer();
        headerMargin.AddThemeConstantOverride("margin_left", 18);
        headerMargin.AddThemeConstantOverride("margin_right", 14);
        headerMargin.AddThemeConstantOverride("margin_top", 12);
        headerMargin.AddThemeConstantOverride("margin_bottom", 12);
        headerPanel.AddChild(headerMargin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        headerMargin.AddChild(row);

        var titleCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        titleCol.AddThemeConstantOverride("separation", 3);
        row.AddChild(titleCol);

        var kindLabel = new Label
        {
            Text = entry.Kind.ToString().ToUpperInvariant(),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(kindLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        titleCol.AddChild(kindLabel);

        var titleLabel = new Label
        {
            Text = entry.Title,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(titleLabel, 20, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        titleCol.AddChild(titleLabel);

        // Close button [✕] -> Pop()
        var closeBtn = new Button
        {
            Text = "✕",
            CustomMinimumSize = new Vector2(28.0f, 28.0f),
            SizeFlagsVertical = SizeFlags.ShrinkBegin,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        StyleChipButton(closeBtn, AstralPalette.HairlineStrong, AstralPalette.SurfaceInset, AstralPalette.TextSecondary, 12);
        if (isTop)
        {
            closeBtn.Pressed += Pop;
        }

        row.AddChild(closeBtn);
        return headerPanel;
    }

    private void PlayPushTween(Control topCard)
    {
        _pushTween?.Kill();

        topCard.Scale = new Vector2(0.94f, 0.94f);
        topCard.Modulate = new Color(1.0f, 1.0f, 1.0f, 0.0f);

        _pushTween = CreateTween();
        _pushTween.SetParallel(true);
        _pushTween.TweenProperty(topCard, "scale", Vector2.One, 0.14)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
        _pushTween.TweenProperty(topCard, "modulate:a", 1.0f, 0.12)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);
    }

    private void OnBackInput(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
        {
            Pop();
            GetViewport().SetInputAsHandled();
        }
    }

    private static List<GlossaryEntry> ResolveRelatedEntries(GlossaryEntry entry)
    {
        var list = new List<GlossaryEntry>(entry.RelatedIds.Count);
        for (int i = 0; i < entry.RelatedIds.Count; i++)
        {
            GlossaryEntry? related = KeywordGlossary.FindById(entry.RelatedIds[i]);
            if (related is not null && !string.Equals(related.Id, entry.Id, StringComparison.OrdinalIgnoreCase))
            {
                list.Add(related);
            }
        }

        return list;
    }

    private static Button MakeRelatedChip(GlossaryEntry entry)
    {
        var btn = new Button
        {
            Text = entry.Title,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        StyleChipButton(btn, AstralPalette.HairlineStrong, ChipBgColor, AstralPalette.GlossaryLink, fontSize: 11);
        return btn;
    }

    private static Button MakeBreadcrumbPill(string title, Color accent, bool isCurrent)
    {
        var btn = new Button
        {
            Text = title,
            FocusMode = FocusModeEnum.None,
            Disabled = isCurrent,
            MouseDefaultCursorShape = isCurrent ? CursorShape.Arrow : CursorShape.PointingHand
        };

        Color bg = isCurrent ? AstralPalette.SurfaceElevated : ChipBgColor;
        Color border = isCurrent ? AstralPalette.AccentBrass : AstralPalette.Hairline;
        Color fg = isCurrent ? AstralPalette.TextPrimary : AstralPalette.TextSecondary;
        StyleChipButton(btn, border, bg, fg, fontSize: 11);
        return btn;
    }

    private static Button MakeActionButton(string text, Color accent)
    {
        var btn = new Button
        {
            Text = text,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        StyleChipButton(btn, AstralPalette.HairlineStrong, ChipBgColor, AstralPalette.TextSecondary, fontSize: 10);
        return btn;
    }

    private static void StyleChipButton(Button btn, Color border, Color bg, Color textColor, int fontSize)
    {
        StyleBoxFlat normal = AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 2, borderWidth: 1, shadowSize: 0);
        normal.ContentMarginLeft = 9;
        normal.ContentMarginRight = 9;
        normal.ContentMarginTop = 4;
        normal.ContentMarginBottom = 4;

        StyleBoxFlat hover = AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceHover, AstralPalette.AccentBrass, cornerRadius: 2, borderWidth: 1, shadowSize: 0);
        hover.ContentMarginLeft = 9;
        hover.ContentMarginRight = 9;
        hover.ContentMarginTop = 4;
        hover.ContentMarginBottom = 4;

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover", hover);
        btn.AddThemeStyleboxOverride("pressed", hover);
        btn.AddThemeStyleboxOverride("disabled", normal);
        btn.AddThemeStyleboxOverride("focus", normal);
        btn.AddThemeFontSizeOverride("font_size", fontSize);
        if (ArtRegistry.MonoFont is not null)
        {
            btn.AddThemeFontOverride("font", ArtRegistry.MonoFont);
        }
        btn.AddThemeColorOverride("font_color", textColor);
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrassBright);
        btn.AddThemeColorOverride("font_disabled_color", textColor);
    }

    private static void SetMouseFilterRecursive(Control control, MouseFilterEnum filter)
    {
        control.MouseFilter = filter;
        foreach (Node child in control.GetChildren())
        {
            if (child is Control childControl)
            {
                SetMouseFilterRecursive(childControl, filter);
            }
        }
    }
}
