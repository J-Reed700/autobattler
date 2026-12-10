using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The rest of the opening command phase: the trait tracker and the stars pill hovered and clicked; the commander's
/// step toggled with M and refused, cancelled, toggled by clicking the commander and taken; the drone picked up and
/// put back, refused a hex, then dragged to a free one; and the clash started with Space, with a card clicked while
/// it runs.
/// </summary>
internal sealed class CommandMoves
{
    private readonly BattleStage _stage;

    public CommandMoves(BattleStage stage)
    {
        _stage = stage;
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(Tracker, Step, Pickup, Drag, Clash);

    private IEnumerable<GoldenCue> Tracker() => RoomSteps.InOrder(
        () => In.Hover(TraitRow(), "hovering the first trait row"),
        () => In.Click(TraitRow(), "the first trait row clicked"),
        () => In.Hover(StarsPill(), "hovering the stars pill"),
        () => In.Click(StarsPill(), "the stars pill clicked"));

    private IEnumerable<GoldenCue> Step() => RoomSteps.InOrder(
        () => In.Key(Key.M, "M toggles the commander step"),
        () => In.ClickHex(FarFromCommander(), "the commander sent to a far hex"),
        () => In.Key(Key.M, "M cancels the commander step"),
        () => In.ClickHex(Commander().Position, "the commander clicked, stepping again"),
        () => In.ClickHex(StepHex(), "the commander stepped"),
        () => BoardWatch.Frames("the commander moving", 30));

    private IEnumerable<GoldenCue> Pickup() => RoomSteps.InOrder(
        () => In.ClickHex(Ally().Position, "the drone picked up"),
        () => In.ClickHex(Ally().Position, "the drone put back where it stood"),
        () => In.ClickHex(Ally().Position, "the drone picked up again"),
        () => In.ClickHex(FarFromCommander(), "the drone sent beyond the deploy zone"));

    // A press on the drone, a move short of a drag, then a drag to a free hex and a drop there.
    private IEnumerable<GoldenCue> Drag()
    {
        UnitSnapshot drone = Ally();
        Vector2 start = In.Pointer.Over(drone.Position);
        In.Pointer.Press(start, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        In.Pointer.MoveTo(start + new Vector2(3.0f, 0.0f));
        yield return GoldenCue.Checkpoint("pressed on the drone, moved less than a drag");
        HexCoord free = BoardHexes.FreeMove(_stage.Battle, drone.Id);
        In.Pointer.Hover(free);
        yield return GoldenCue.Checkpoint("dragging the drone over a free hex");
        In.Pointer.ReleaseOver(free);
        foreach (GoldenCue cue in BoardWatch.Frames("the drone dropped on the free hex", 30))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> Clash() => RoomSteps.InOrder(
        () => In.Key(Key.Space, "Space starts the clash"),
        () => In.Click(In.Card(_stage.Snapshot.Deck.Hand[0]), "a card clicked while the clash runs"),
        () => BattleWatch.Pulse(_stage, "the first pulse over"));

    private PanelContainer TraitRow()
    {
        string trait = BadgeText.For(_stage.Snapshot.Battlefield.ActiveTraits[0].Trait);
        return In.PanelHolding($"the {trait} trait row", text => text == trait);
    }

    private PanelContainer StarsPill() => In.PanelHolding("the ember pill", text => text.EndsWith(" EMBER", StringComparison.Ordinal) || text.EndsWith(" EMBERS", StringComparison.Ordinal));

    private UnitSnapshot Commander() => BoardHexes.Commander(_stage.Snapshot);

    private UnitSnapshot Ally() => BoardHexes.Ally(_stage.Snapshot, "an ally");

    private HexCoord FarFromCommander() => BoardHexes.FirstOn(
        _stage.Battle.Board,
        "an empty hex far from the commander",
        hex => BoardHexes.IsEmpty(_stage.Snapshot, hex) && hex.DistanceTo(Commander().Position) > 3);

    private HexCoord StepHex() => BoardHexes.FirstOn(
        _stage.Battle.Board,
        "a hex the commander can step to", hex => hex != Commander().Position && _stage.Battle.CanMoveCommanderTo(hex));
}
