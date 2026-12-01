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
    private readonly PanelContainer _overlay;
    private readonly ColorRect _topStrip;

    /// <summary>Builds the hidden modal on top of <paramref name="screen"/>.</summary>
    public RewardModal(Control screen)
    {
        _overlay = new PanelContainer
        {
            Visible = false,
            ZIndex = 100
        };
        _overlay.SetAnchorsPreset(Control.LayoutPreset.Center);
        _overlay.CustomMinimumSize = new Vector2(790, 440);
        _overlay.GrowHorizontal = Control.GrowDirection.Both;
        _overlay.GrowVertical = Control.GrowDirection.Both;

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
        _overlay.AddThemeStyleboxOverride("panel", style);
        screen.AddChild(_overlay);

        var outer = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        outer.AddThemeConstantOverride("separation", 0);
        _overlay.AddChild(outer);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        outer.AddChild(_topStrip);

        Content = AddContent(outer);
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

    public void Open() => _overlay.Visible = true;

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
