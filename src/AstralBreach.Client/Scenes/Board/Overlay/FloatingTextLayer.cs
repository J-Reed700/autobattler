using AstralBreach.Client.Scenes.Board.Vfx;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>The board's floating texts, each drawn over a soft shadow and fading as it rises.</summary>
internal sealed class FloatingTextLayer : IOverlayLayer
{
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
            Color shadow = new(0.0f, 0.0f, 0.0f, alpha * 0.9f);
            Color col = new(text.Color.R, text.Color.G, text.Color.B, alpha);
            frame.Canvas.DrawString(frame.Font, px + new Vector2(-119.0f, 1.0f), text.Text, HorizontalAlignment.Center, 240.0f, text.FontSize, shadow);
            frame.Canvas.DrawString(frame.Font, px + new Vector2(-120.0f, 0.0f), text.Text, HorizontalAlignment.Center, 240.0f, text.FontSize, col);
        }
    }
}
