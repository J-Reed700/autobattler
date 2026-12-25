using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// What the board keeps whether or not its scene is built, so that what the battle screen sets before then shows once
/// it is: the player's interaction, the bound battle, the board's coordinate space, the act theme and polarity lighting,
/// the commander's cosmetics, and the camera's motion.
/// </summary>
internal sealed class BoardState
{
    /// <summary>Starts the polarity lighting as <paramref name="theme"/> lights the board.</summary>
    public BoardState(ActTheme theme)
    {
        ActTheme = theme;
        Lighting = new PolarityLighting(theme);
    }

    public ActTheme ActTheme { get; private set; }

    public IReadOnlyList<HeroCosmeticDefinition> CommanderCosmetics { get; private set; } = [];

    public CommanderVfxAccent? CommanderVfxAccent { get; private set; }

    public ActiveCosmeticSetSnapshot? CommanderSet { get; private set; }

    /// <summary>
    /// The coordinate space of the bound battle's board. A board is built before any battle is bound to it, and until a
    /// battle on another layout is, it lays out the standard board every encounter is fought on by default.
    /// </summary>
    public BoardSpace Space { get; private set; } = BoardGeometry.Standard;

    public BoardInteraction Interaction { get; } = new();

    public BoundBattle Battle { get; } = new();

    public PolarityLighting Lighting { get; }

    public CameraMotion CameraMotion { get; } = new();

    public void SetActTheme(ActTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ActTheme = theme;
    }

    public void SetCommanderCosmetics(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        CommanderCosmetics = cosmetics;
        CommanderVfxAccent = CommanderCosmeticAccents.VfxAccentOf(cosmetics);
    }

    public void SetCommanderSet(ActiveCosmeticSetSnapshot? activeSet) => CommanderSet = activeSet;

    /// <summary>Updates the board's coordinate space and camera framing for <paramref name="board"/>.</summary>
    public void SetBoard(BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Space = new BoardSpace(board);
        CameraMotion.FrameFor(board);
    }
}
