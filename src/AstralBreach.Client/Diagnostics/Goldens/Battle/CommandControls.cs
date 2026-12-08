using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The second command phase of the opening battle: the speed, sound, deck and menu buttons; a star-paid order refused
/// off an enemy then cast on one; a targetless order cast by clicking its card again; the rest of the hand played
/// greedily; then the commander's step aimed with its button and Space pressed. No battle button takes the focus, so
/// the key reaches the shortcuts: the clash starts and drops the aim.
/// </summary>
internal sealed class CommandControls
{
    private const string Hammer = "card_hammer_of_dawn";
    private const string Stoke = "card_stoke_the_forge";

    private readonly BattleStage _stage;

    public CommandControls(BattleStage stage)
    {
        _stage = stage;
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(
        Buttons,
        StarOrder,
        TargetlessOrder,
        () => new GreedyHand(_stage).PlayHand("the second command phase"),
        SpaceWithTheStepAimed);

    private IEnumerable<GoldenCue> Buttons() => RoomSteps.InOrder(
        () => In.Click(In.Button("1x"), "the speed button: double speed"),
        () => In.Click(In.Button("SFX ON"), "the sound button: muted"),
        () => In.Click(In.Button("SFX OFF"), "the sound button: unmuted"),
        () => In.Click(In.ButtonStarting("DECK ("), "the deck button"),
        () => In.Click(In.Button("MENU"), "the menu button"),
        () => In.Key(Key.Escape, "Escape with nothing selected"));

    private IEnumerable<GoldenCue> StarOrder() => RoomSteps.InOrder(
        () => In.Click(In.Card(Hammer), "the hammer of dawn selected"),
        () => In.ClickHex(EmptyHex(), "the hammer aimed at an empty hex"),
        () => In.ClickHex(Enemy().Position, "the hammer cast on an enemy"),
        () => BoardWatch.Frames("the hammer striking", 30));

    private IEnumerable<GoldenCue> TargetlessOrder() => RoomSteps.InOrder(
        () => In.Click(In.Card(Stoke), "stoke the forge selected"),
        () => In.Click(In.Card(Stoke), "stoke the forge clicked again: cast"),
        () => BoardWatch.Frames("the forge stoked", 20));

    private IEnumerable<GoldenCue> SpaceWithTheStepAimed() => RoomSteps.InOrder(
        () => In.Click(In.Button("STEP COMMANDER (M)"), "the step button toggles the commander step"),
        () => In.Key(Key.Space, "Space with the step aimed: the clash starts and drops the aim"),
        () => BattleWatch.Pulse(_stage, "the second pulse over"));

    private UnitSnapshot Enemy() => BoardHexes.Unit(_stage.Snapshot, "an enemy", unit => unit.Faction == Faction.Enemy);

    private HexCoord EmptyHex() => BoardHexes.FirstOn(_stage.Battle.Board, "an empty hex", hex => BoardHexes.IsEmpty(_stage.Snapshot, hex));
}
