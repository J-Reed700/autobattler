using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Vfx;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>The board's floating texts, each drawn over a soft shadow and fading as it rises.</summary>
internal sealed class FloatingTextLayer : IOverlayLayer
{
    // Each text is centred in a column this wide.
    private const float TextWidth = 240.0f;

    private readonly ActiveVfx<FloatingTextVfx> _texts;

    public FloatingTextLayer(ActiveVfx<FloatingTextVfx> texts)
    {
        _texts = texts;
    }

    public void Paint(OverlayFrame frame)
    {
        foreach (FloatingTextVfx text in _texts.Items)
        {
            if (!frame.TryProject(text.Position, out Vector2 px))
            {
                continue;
            }

            float alpha = text.Opacity;
            Color shadow = AstralPalette.WithAlpha(Colors.Black, alpha * 0.9f);
            Color col = AstralPalette.WithAlpha(text.Color, alpha);
            ShadowedText.Draw(frame, px + new Vector2(-TextWidth * 0.5f, 0.0f), text.Text, TextWidth, text.FontSize, col, shadow);
        }
    }
}
