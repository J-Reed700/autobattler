using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The board bound afresh to a battle on the Colossal 9x7 board, the way BattleScreen starts a battle: its slabs,
/// camera and standees laid out for nine columns and seven rows, with the enemy's intent arcs and the badges of its
/// breaches, which open on a column the standard board doesn't have; the pointer over the far corner, a hex only this
/// board has; a unit card aimed at a deploy hex and played there; and the unit it deployed dragged over a free hex and
/// dropped.
/// </summary>
internal sealed class BoardColossal
{
    private readonly BoardStage _first;

    public BoardColossal(BoardStage first)
    {
        _first = first;
    }

    public IEnumerable<GoldenCue> Play()
    {
        var stage = new BoardStage(_first.Board, _first.Overlays, _first.Catalog, BoardBattle.CreateColossal(_first.Catalog));
        stage.Board.SetActTheme(stage.Catalog.Encounters[BoardBattle.ColossalEncounter].ActNumber);
        stage.DiscardPendingEvents();
        stage.RefreshAfresh();
        yield return GoldenCue.Checkpoint("the board bound afresh to a battle on the Colossal 9x7 board");

        BattleBoardSnapshot board = stage.Session.Board;
        HexCoord corner = HexCoord.FromOffset(board.Columns - 1, board.Rows - 1);
        stage.Pointer.Hover(corner);
        yield return GoldenCue.Checkpoint($"the pointer over the Colossal board's far corner {corner}");

        CardSnapshot unitCard = stage.Snapshot.Deck.Hand.FirstOrDefault(card => card.Profile.Targeting.CardType == CardType.Unit)
            ?? throw new InvalidOperationException("The hand holds no unit card to deploy on the Colossal board.");
        foreach (GoldenCue cue in new BoardPlays(stage).ByClick(
            unitCard.DefId.Value,
            _ => BoardHexes.FirstOn(board, "deploy hex", stage.Session.IsValidPlayerDeployHex)))
        {
            yield return cue;
        }

        UnitSnapshot deployed = BoardHexes.Ally(stage.Snapshot, "unit deployed on the Colossal board");
        HexCoord free = BoardHexes.FreeMove(stage.Session, deployed.Id);
        stage.Pointer.Press(stage.Pointer.Over(deployed.Position), MouseButton.Left);
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in BoardDrags.DragTo(stage, deployed, free, $"dragging the unit deployed on the Colossal board over {free}"))
        {
            yield return cue;
        }
    }
}
