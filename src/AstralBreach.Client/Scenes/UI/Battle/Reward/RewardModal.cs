using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>
/// The BREACH SPOILS modal: a centered panel over the battle, under a brass accent strip, whose rows are rebuilt each
/// time the reward is shown.
/// </summary>
internal sealed class RewardModal
{
    private static readonly Color ScrimColor = new(0.015f, 0.018f, 0.028f, 0.82f);

    private readonly Control _overlay;
    private readonly ScrollContainer _scroll;
    private readonly ColorRect _topStrip;

    /// <summary>Builds the hidden modal on top of <paramref name="screen"/>.</summary>
    public RewardModal(Control screen)
    {
        _overlay = CreateOverlay(screen);
        _overlay.AddChild(CreateScrim());
        _scroll = CreateScroll();
        _overlay.AddChild(_scroll);

        PanelContainer card = CreateCard(_scroll);
        var outer = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        outer.AddThemeConstantOverride("separation", 0);
        card.AddChild(outer);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        outer.AddChild(_topStrip);

        Content = AddContent(outer);
    }

    private static Control CreateOverlay(Control screen)
    {
        var overlay = new Control
        {
            Name = "RewardModalOverlay",
            Visible = false,
            ZIndex = 100,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.AddChild(overlay);
        return overlay;
    }

    private static ColorRect CreateScrim()
    {
        var scrim = new ColorRect
        {
            Color = ScrimColor,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        return scrim;
    }

    private static ScrollContainer CreateScroll()
    {
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        return scroll;
    }

    private static PanelContainer CreateCard(ScrollContainer scroll)
    {
        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        scroll.AddChild(center);

        var outerMargin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        outerMargin.AddThemeConstantOverride("margin_left", 24);
        outerMargin.AddThemeConstantOverride("margin_right", 24);
        outerMargin.AddThemeConstantOverride("margin_top", 24);
        outerMargin.AddThemeConstantOverride("margin_bottom", 24);
        center.AddChild(outerMargin);

        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(790, 440),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceBase,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 22);
        style.ContentMarginLeft = 1.0f;
        style.ContentMarginRight = 1.0f;
        style.ContentMarginTop = 1.0f;
        style.ContentMarginBottom = 1.0f;
        card.AddThemeStyleboxOverride("panel", style);
        outerMargin.AddChild(card);
        return card;
    }

    /// <summary>Whether the modal is showing.</summary>
    public bool IsOpen => _overlay.Visible;

    /// <summary>Where the reward's rows go.</summary>
    public VBoxContainer Content { get; }

    /// <summary>Empties the modal for the reward's rows.</summary>
    public void Clear()
    {
        NodeChildren.Clear(Content);
        _topStrip.Color = AstralPalette.AccentBrass;
    }

    public void Open()
    {
        _scroll.ScrollVertical = 0;
        _overlay.Visible = true;
    }

    public void Close() => _overlay.Visible = false;

    private static VBoxContainer AddContent(VBoxContainer outer)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 24);
        margin.AddThemeConstantOverride("margin_right", 24);
        margin.AddThemeConstantOverride("margin_top", 20);
        margin.AddThemeConstantOverride("margin_bottom", 20);
        outer.AddChild(margin);

        var content = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        content.AddThemeConstantOverride("separation", 14);
        margin.AddChild(content);
        return content;
    }
}
