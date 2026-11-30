using AstralBreach.Client.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A second board given its theme, polarity, selection and cosmetics before it enters the tree, which a board must
/// keep until it builds its scene there, then freed.
/// </summary>
internal sealed class BoardSecondBoard
{
    private readonly BoardStage _stage;

    public BoardSecondBoard(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        HexBoard3DView board = _stage.Overlays.Build("SecondBoard");
        board.SetActTheme(3);
        board.SetPolarityTheme(BattlePolarity.Umbral, active: true, instant: true);
        board.SetInteractionState(null, commanderStepMode: false, cardOriginGlobal: null, pickedUpUnitId: null);
        board.SetPlayerCommanderCosmetics([]);
        board.TriggerCameraPunch(0.3f);
        _stage.Board.GetParent().AddChild(board);
        yield return GoldenCue.Checkpoint("a second board, set up before it entered the tree, beside the first");
        board.QueueFree();
        yield return GoldenCue.Checkpoint("the second board freed");
    }
}
