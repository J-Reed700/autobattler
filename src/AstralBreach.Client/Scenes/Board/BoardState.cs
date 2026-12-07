using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Lighting;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// What the board keeps whether or not its scene is built, so that what the battle screen sets before then shows once
/// it is: the player's interaction, the bound battle, the board's coordinate space, the polarity lighting, and the
/// camera's motion.
/// </summary>
internal sealed class BoardState
{
    /// <summary>Starts the polarity lighting as <paramref name="theme"/> lights the board.</summary>
    public BoardState(ActTheme theme) => Lighting = new PolarityLighting(theme);

    public BoardSpace Space { get; private set; } = BoardGeometry.Standard;

    public BoardInteraction Interaction { get; } = new();

    public BoundBattle Battle { get; } = new();

    public PolarityLighting Lighting { get; }

    public CameraMotion CameraMotion { get; } = new();

    /// <summary>Updates the board's coordinate space and camera framing for <paramref name="board"/>.</summary>
    public void SetBoard(BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Space = new BoardSpace(board);
        CameraMotion.FrameFor(board);
    }
}
