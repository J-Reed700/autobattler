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

    /// <summary>
    /// The coordinate space of the bound battle's board. A board is built before any battle is bound to it, and until a
    /// battle on another layout is, it lays out the standard board every encounter is fought on by default.
    /// </summary>
    public BoardSpace Space { get; private set; } = BoardGeometry.Standard;

    public BoardInteraction Interaction { get; } = new();

    public BoundBattle Battle { get; } = new();

    public PolarityLighting Lighting { get; }

    public CameraMotion CameraMotion { get; } = new();

    /// <summary>Whether the battle screen has frozen combat simulation so the player can inspect units mid-clash.</summary>
    public bool SimulationPaused { get; private set; }

    /// <summary>Marks whether the running clash is frozen.</summary>
    public void SetSimulationPaused(bool paused) => SimulationPaused = paused;

    /// <summary>Updates the board's coordinate space and camera framing for <paramref name="board"/>.</summary>
    public void SetBoard(BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Space = new BoardSpace(board);
        CameraMotion.FrameFor(board);
    }
}
