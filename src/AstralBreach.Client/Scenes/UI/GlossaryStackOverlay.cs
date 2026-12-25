using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Global BG3 / Downsample-inspired multi-depth stacked keyword tooltip overlay.
/// Displays up to 4 visually stacked cards with breadcrumb navigation, related keyword chips,
/// and recursive clickable glossary links.
/// </summary>
public sealed partial class GlossaryStackOverlay : Control
{
    private readonly GlossaryStackState _stack = new();
    private GlossaryStageView? _stage;
    private Tween? _pushTween;
    private bool _viewportResizeWired;

    public override void _Ready()
    {
        EnsureStageBuilt();

        if (!_viewportResizeWired && GetViewport() is Viewport vp)
        {
            _viewportResizeWired = true;
            vp.SizeChanged += OnViewportSizeChanged;
        }
    }

    public override void _ExitTree()
    {
        if (_viewportResizeWired && GetViewport() is Viewport vp)
        {
            _viewportResizeWired = false;
            vp.SizeChanged -= OnViewportSizeChanged;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        bool isBackKey = @event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape;
        bool isBackClick = @event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right;
        if (isBackKey || isBackClick)
        {
            Pop();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>Opens the entry <paramref name="keywordId"/> names on top of the stack.</summary>
    public void Open(string keywordId)
    {
        GlossaryEntry entry = GlossaryLookup.Get(keywordId);
        EnsureStageBuilt();

        string? previousTopId = _stack.Top?.KeywordId;
        _stack.Push(entry.Id, (long)Time.GetTicksMsec());

        bool animateTop = !string.Equals(previousTopId, _stack.Top?.KeywordId, StringComparison.OrdinalIgnoreCase);
        RebuildVisuals(animateTop);
        Visible = !_stack.IsEmpty;
    }

    /// <summary>Closes every card and hides the overlay.</summary>
    public void CloseAll()
    {
        _stack.Reset();
        ClearVisuals();
        Visible = false;
    }

    private void OnViewportSizeChanged()
    {
        if (Visible && !_stack.IsEmpty)
        {
            CallDeferred(MethodName.RefitAndCenterCards);
        }
    }

    private void EnsureStageBuilt()
    {
        if (_stage is not null)
        {
            return;
        }

        ZIndex = 300;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        Visible = false;
        _stage = new GlossaryStageView(this, Pop, CloseAll, OnBackInput);
    }

    private void Pop()
    {
        _stack.Pop();
        SyncAfterPop();
    }

    private void PopTo(int index)
    {
        _stack.PopTo(index);
        SyncAfterPop();
    }

    private void SyncAfterPop()
    {
        if (_stack.IsEmpty)
        {
            ClearVisuals();
            Visible = false;
            return;
        }

        RebuildVisuals(animateTop: false);
    }

    private void ClearVisuals()
    {
        _pushTween?.Kill();
        _pushTween = null;
        _stage?.ClearVisuals();
    }

    private void RebuildVisuals(bool animateTop)
    {
        if (_stage is null)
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

        _stage.RebuildBreadcrumbs(frames, PopTo);
        Control? topCard = BuildVisibleCards(_stage.CardsLayer, frames);
        RefitAndCenterCards();
        CallDeferred(MethodName.RefitAndCenterCards);

        if (animateTop && topCard is not null)
        {
            PlayPushTween(topCard);
        }
    }

    private Control? BuildVisibleCards(Control cardsLayer, IReadOnlyList<GlossaryStackState.GlossaryFrame> frames)
    {
        int visibleCount = Math.Min(GlossaryPalette.MaxVisibleCards, frames.Count);
        int startIndex = frames.Count - visibleCount;
        Control? topCard = null;

        for (int i = startIndex; i < frames.Count; i++)
        {
            int depthFromTop = (frames.Count - 1) - i;
            bool isTop = depthFromTop == 0;
            PanelContainer card = GlossaryCardBuilder.Build(
                GlossaryLookup.Get(frames[i].KeywordId),
                isTop,
                OnBackInput,
                Pop,
                Open);
            card.SetMeta("depth_from_top", depthFromTop);
            cardsLayer.AddChild(card);
            ApplyDepthStyle(card, depthFromTop);
            if (isTop)
            {
                topCard = card;
            }
        }

        return topCard;
    }

    private static void ApplyDepthStyle(PanelContainer card, int depthFromTop)
    {
        if (depthFromTop <= 0)
        {
            card.Scale = Vector2.One;
            card.Modulate = Colors.White;
            return;
        }

        float scale = 1.0f - (0.045f * depthFromTop);
        card.Scale = new Vector2(scale, scale);
        card.Modulate = AstralPalette.WithAlpha(Colors.White, MathF.Max(0.15f, 1.0f - (0.22f * depthFromTop)));
        GlossaryWidgets.SetMouseFilterRecursive(card, MouseFilterEnum.Ignore);
    }

    private void RefitAndCenterCards() => _stage?.RefitAndCenterCards(GetViewportRect().Size.Y);

    private void PlayPushTween(Control topCard)
    {
        _pushTween?.Kill();
        topCard.Scale = new Vector2(0.94f, 0.94f);
        topCard.Modulate = AstralPalette.WithAlpha(Colors.White, 0.0f);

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
        if (Visible && @event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
        {
            Pop();
            GetViewport().SetInputAsHandled();
        }
    }
}
