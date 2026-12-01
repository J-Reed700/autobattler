using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// The hover of a choice card the run can afford: its panel lights up while the pointer is over the card or over its
/// button, and settles back once it is over neither.
/// </summary>
internal sealed class ShrineCardHover
{
    private readonly PanelContainer _card;
    private readonly StyleBoxFlat _normalStyle;
    private readonly StyleBoxFlat _hoverStyle;
    private bool _cardHovered;
    private bool _buttonHovered;

    private ShrineCardHover(PanelContainer card, StyleBoxFlat normalStyle)
    {
        _card = card;
        _normalStyle = normalStyle;
        _hoverStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceHover,
            AstralPalette.AccentBrass,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 8);
    }

    /// <summary>Lights <paramref name="card"/>, panelled in <paramref name="normalStyle"/>, while it or <paramref name="button"/> is hovered.</summary>
    public static void Track(PanelContainer card, StyleBoxFlat normalStyle, Button button)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(normalStyle);
        ArgumentNullException.ThrowIfNull(button);
        var hover = new ShrineCardHover(card, normalStyle);
        card.MouseEntered += () =>
        {
            hover._cardHovered = true;
            hover.Sync();
        };
        card.MouseExited += () =>
        {
            hover._cardHovered = false;
            hover.Sync();
        };
        button.MouseEntered += () =>
        {
            hover._buttonHovered = true;
            hover.Sync();
        };
        button.MouseExited += () =>
        {
            hover._buttonHovered = false;
            hover.Sync();
        };
    }

    private void Sync() =>
        _card.AddThemeStyleboxOverride("panel", (_cardHovered || _buttonHovered) ? _hoverStyle : _normalStyle);
}
