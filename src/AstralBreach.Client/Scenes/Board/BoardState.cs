using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Lighting;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// What the board keeps whether or not its scene is built, so that what the battle screen sets before then shows once
/// it is: the player's interaction, the bound battle, the polarity lighting, and the camera's motion.
/// </summary>
internal sealed class BoardState
{
    public BoardInteraction Interaction { get; } = new();

    public BoundBattle Battle { get; } = new();

    public PolarityLighting Lighting { get; } = new();

    public CameraMotion CameraMotion { get; } = new();
}
