using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Frosted cyan tactical-freeze frame and top-center pill shown over the board while the player pauses a clash to
/// inspect live units or step tick by tick. Draws nothing while the clash is running.
/// </summary>
internal sealed class TacticalFreezeLayer : IOverlayLayer
{
    private const float FrameInset = 2.0f;
    private const float FrameWidth = 2.0f;
    private const float PillWidth = 310.0f;
    private const float PillHeight = 24.0f;
    private const float PillTopMargin = 10.0f;
    private const float PillTextDrop = 16.0f;
    private const int PillFontSize = 11;
    private const string BannerText = "TACTICAL PAUSE  ·  SPACE: RESUME  ·  .: +1 TICK";

    private readonly Control _board;
    private readonly BoardState _state;

    public TacticalFreezeLayer(Control board, BoardState state)
    {
        _board = board;
        _state = state;
    }

    public void Paint(OverlayFrame frame)
    {
        if (!_state.SimulationPaused)
        {
            return;
        }

        Vector2 size = _board.Size;
        if (size.X <= 0.0f || size.Y <= 0.0f)
        {
            return;
        }

        Color cyan = AstralPalette.ShieldCyan;
        var border = new Rect2(FrameInset, FrameInset, size.X - (FrameInset * 2.0f), size.Y - (FrameInset * 2.0f));
        frame.Canvas.DrawRect(border, new Color(cyan.R, cyan.G, cyan.B, 0.55f), filled: false, FrameWidth);

        float pillX = (size.X - PillWidth) * 0.5f;
        var pill = new Rect2(pillX, PillTopMargin, PillWidth, PillHeight);
        frame.Canvas.DrawRect(pill, new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.94f));
        frame.Canvas.DrawRect(pill, new Color(cyan.R, cyan.G, cyan.B, 0.85f), filled: false, 1.2f);
        frame.Canvas.DrawString(frame.Font, new Vector2(pillX, PillTopMargin + PillTextDrop), BannerText, HorizontalAlignment.Center, PillWidth, PillFontSize, cyan);
    }
}
