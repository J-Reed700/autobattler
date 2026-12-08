using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The command phase before the first pulse: two units deployed by click, the promote cue, then every way of moving a
/// unit placed this round, by click and by drag, accepted, unchanged, cancelled and refused.
/// </summary>
internal sealed class BoardPlacement
{
    private const string BulwarkCard = "card_aegis_bulwark";
    private const string BatteryCard = "card_flux_battery";

    private readonly BoardStage _stage;
    private readonly BoardPlays _plays;
    private CardSnapshot _bulwarkCard = null!;

    public BoardPlacement(BoardStage stage)
    {
        _stage = stage;
        _plays = new BoardPlays(stage);
    }

    public IEnumerable<GoldenCue> Play() =>
        Deploy().Concat(ClickToMove()).Concat(RightPressDrops()).Concat(new BoardDrags(_stage, () => Bulwark, () => Battery).Play());

    private UnitSnapshot Bulwark => BoardHexes.Unit(_stage.Snapshot, "aegis bulwark", u => u.Profile.DefId.Value == "aegis_bulwark");

    private UnitSnapshot Battery => BoardHexes.Unit(_stage.Snapshot, "flux battery", u => u.Profile.DefId.Value == "flux_battery");

    private IEnumerable<GoldenCue> Deploy()
    {
        _bulwarkCard = BoardHexes.Card(_stage.Snapshot, BulwarkCard);
        foreach (GoldenCue cue in _plays.ByClick(BulwarkCard, _ => BoardHexes.FirstOn(_stage.Session.Board, "deploy hex", _stage.Session.IsValidPlayerDeployHex)))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in _plays.ByClick(BatteryCard, _ => BoardHexes.FirstOn(_stage.Session.Board, "deploy hex", _stage.Session.IsValidPlayerDeployHex)))
        {
            yield return cue;
        }

        // The played bulwark card, still selected as BattleScreen would hold a second copy, over the bulwark it would promote.
        _stage.Select(_bulwarkCard);
        _stage.Pointer.Hover(Bulwark.Position);
        yield return GoldenCue.Checkpoint("a bulwark card over the bulwark it would promote");
        _stage.Select(null);
        yield return GoldenCue.Checkpoint("nothing selected, pointer over a unit placed this round");
    }

    private IEnumerable<GoldenCue> ClickToMove()
    {
        // A quick click on a unit placed this round raises HexClicked for its hex on release, and BattleScreen picks it up.
        foreach (GoldenCue cue in QuickClick(Bulwark))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a quick click picked the bulwark up");
        HexCoord free = BoardHexes.FreeMove(_stage.Session, Bulwark.Id);
        _stage.Pointer.Hover(free);
        yield return GoldenCue.Checkpoint("picked up, pointer over a free hex");
        _stage.Pointer.Hover(Battery.Position);
        yield return GoldenCue.Checkpoint("picked up, pointer over the battery it would swap with");
        _stage.Pointer.Hover(BoardHexes.EmptyIn(_stage.Session, Faction.Enemy));
        yield return GoldenCue.Checkpoint("picked up, pointer over a hex it can't go to");

        // A press on another hex raises HexClicked there, and BattleScreen moves the picked-up unit to it.
        UnitId bulwark = Bulwark.Id;
        foreach (GoldenCue cue in _stage.Pointer.ClickHex(free, () => _stage.Execute(session => session.Execute(new RepositionUnitCommand(bulwark, free)))))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in BoardWatch.Frames("moved by click", 30))
        {
            yield return cue;
        }

        // A press on the picked-up unit's own hex leaves it where it is, and BattleScreen clears the selection.
        foreach (GoldenCue cue in QuickClick(Battery).Concat(_stage.Pointer.ClickHex(Battery.Position, _stage.ClearSelection)))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a click on its own hex left the battery where it was");
    }

    // A right press drops a picked-up unit, and the board says so.
    private IEnumerable<GoldenCue> RightPressDrops()
    {
        foreach (GoldenCue cue in QuickClick(Bulwark))
        {
            yield return cue;
        }

        _stage.Pointer.Press(_stage.Pointer.Over(Bulwark.Position), MouseButton.Right);
        _stage.NotePickup(null);
        yield return GoldenCue.Checkpoint("a right press dropped the picked-up bulwark");
        _stage.Pointer.Release(_stage.Pointer.Over(Bulwark.Position), MouseButton.Right);
        yield return GoldenCue.Checkpoint("the right button released");
    }

    // A quick click on a unit placed this round: the press only marks it, and the release raises HexClicked for its
    // hex, on which BattleScreen picks it up.
    private IEnumerable<GoldenCue> QuickClick(UnitSnapshot unit)
    {
        _stage.Pointer.PressHex(unit.Position);
        yield return GoldenCue.Wait(1);
        _stage.Pointer.ReleaseOver(unit.Position);
        _stage.PickUp(unit.Id);
    }
}
