using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A tab or filter chip of the deck viewer's navigation: a flat, compact button in the mono bold face, which
/// <see cref="AstralUiKit.ApplySegmentedState"/> lights while it is active.
/// </summary>
internal static class SegmentedNavButton
{
    /// <summary>A button reading <paramref name="text"/> that calls <paramref name="onPressed"/> when pressed.</summary>
    public static Button Create(string text, Action onPressed)
    {
        var btn = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(0f, 34f),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 11);
        if (ClientFonts.MonoBoldFont is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation
            {
                BaseFont = ClientFonts.MonoBoldFont,
                SpacingGlyph = 1
            });
        }
        btn.Pressed += onPressed;
        return btn;
    }
}
