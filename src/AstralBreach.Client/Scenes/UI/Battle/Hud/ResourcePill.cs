using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>A clickable tactical resource pill: a mono readout in its accent, which opens its codex entry when clicked.</summary>
internal sealed class ResourcePill
{
    private const float FillOpacity = 0.20f;

    private readonly Label _value;

    /// <summary>Builds a hidden pill reading <paramref name="initialText"/> in <paramref name="accent"/>.</summary>
    /// <param name="initialText">What the pill reads until it is first shown.</param>
    /// <param name="accent">The pill's first accent.</param>
    /// <param name="glossaryId">The codex entry a click opens.</param>
    /// <param name="state">The screen's state, for the click's sound.</param>
    public ResourcePill(string initialText, Color accent, string glossaryId, BattleScreenState state)
    {
        Panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        Panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, FillOpacity, 2));
        PanelContainer panel = Panel;
        panel.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
            {
                state.Sfx?.PlayUiClick();
                GlossaryRequests.Open(panel, glossaryId);
                panel.AcceptEvent();
            }
        };

        _value = AddValue(panel, initialText, accent);
        panel.Visible = false;
    }

    public PanelContainer Panel { get; }

    /// <summary>Shows the pill as <paramref name="reading"/> says, or hides it when that is null.</summary>
    public void Show(PillReading? reading)
    {
        Panel.Visible = reading is not null;
        if (reading is null)
        {
            return;
        }

        Color accent = BattleScreenPalette.Of(reading.Tone);
        Panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, FillOpacity, 2));
        _value.Text = reading.Text;
        _value.AddThemeColorOverride("font_color", accent);
        Panel.TooltipText = reading.Tooltip;
    }

    private static Label AddValue(PanelContainer panel, string text, Color accent)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        panel.AddChild(margin);

        var value = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(value, 11, accent, bold: true, letterSpacing: 1);
        margin.AddChild(value);
        return value;
    }
}
