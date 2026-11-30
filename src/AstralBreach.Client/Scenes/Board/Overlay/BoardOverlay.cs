using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>The Control the tactical overlay draws on, filling the board above its 3D viewport.</summary>
internal sealed class BoardOverlay
{
    private readonly Control _control;

    private BoardOverlay(Control control)
    {
        _control = control;
    }

    /// <summary>
    /// Adds the overlay Control to <paramref name="board"/>, painted by <paramref name="painter"/> each draw onto the
    /// canvas <paramref name="canvasFor"/> makes for it.
    /// </summary>
    public static BoardOverlay AddTo(Control board, OverlayPainter painter, Func<CanvasItem, IBoardCanvas> canvasFor)
    {
        var control = new Control
        {
            Name = "TacticalOverlay2D",
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        control.Draw += () => painter.Paint(canvasFor(control));
        board.AddChild(control);
        return new BoardOverlay(control);
    }

    /// <summary>Asks for the overlay to be painted again on the next frame.</summary>
    public void Redraw() => _control.QueueRedraw();
}
