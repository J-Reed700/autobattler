using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Interaction;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Paints the 2D tactical overlay over the projected 3D board, layer by layer, once a battle is bound and the camera
/// can project.
/// </summary>
internal sealed class OverlayPainter
{
    private readonly BoundBattle _battle;
    private readonly Func<BoardSpace> _currentSpace;
    private readonly BoardProjection _projection;
    private readonly BoardClock _clock;
    private readonly ImmutableArray<IOverlayLayer> _layers;

    public OverlayPainter(
        BoundBattle battle,
        Func<BoardSpace> currentSpace,
        BoardProjection projection,
        BoardClock clock,
        ImmutableArray<IOverlayLayer> layers)
    {
        _battle = battle;
        _currentSpace = currentSpace;
        _projection = projection;
        _clock = clock;
        _layers = layers;
    }

    /// <summary>
    /// Paints onto <paramref name="canvas"/>: the overlay Control's own canvas in play, and a recorder in the board
    /// golden, since a headless run keeps no canvas commands to read back.
    /// </summary>
    public void Paint(IBoardCanvas canvas)
    {
        if (_battle.Snapshot is not BattleSnapshot snapshot || !_projection.CanProject)
        {
            return;
        }

        var frame = new OverlayFrame(canvas, ClientFonts.MonoBoldFont, snapshot, _currentSpace(), _projection, _clock.Elapsed);
        foreach (IOverlayLayer layer in _layers)
        {
            layer.Paint(frame);
        }
    }
}
