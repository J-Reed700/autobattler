using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The blitz golden's run: Solarius on seed 3, its first battle the Void Choir, bound tactical. The mode button turns
/// it to blitz, which restarts it in real time; a hovered card slows the clock to bullet time, and a unit is deployed
/// while it runs; Space, which has no pulse to start, changes nothing. The mode button then turns it back to tactical
/// and to blitz again, and the battle, left to run with no plays, is lost, which ends the run.
/// </summary>
internal sealed class BlitzScenario
{
    private const int BattleNode = 1;
    private const string Drone = "card_forge_ember_drone";
    private const int Watch = 30;

    private readonly BattleStage _stage;

    public BlitzScenario(BattleStage stage)
    {
        _stage = stage;
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(
        Enter,
        () => In.Click(In.Button(BattleModeText.TopBarReading(BattleModeKind.TacticalClash)), "the mode button: blitz"),
        () => BoardWatch.Frames("the battle restarted in blitz", Watch),
        RealtimePlay,
        () => In.Click(In.Button(BattleModeText.TopBarReading(BattleModeKind.RealtimeBlitz)), "the mode button: tactical"),
        () => BoardWatch.Frames("the battle restarted tactical", Watch),
        () => In.Click(In.Button(BattleModeText.TopBarReading(BattleModeKind.TacticalClash)), "the mode button: blitz again"),
        () => BattleWatch.End(_stage, "the battle lost in real time"),
        () => _stage.Readouts("the battle's readouts"));

    private IEnumerable<GoldenCue> Enter() => BattleWatch.Entered(_stage, BattleNode, "the battle bound tactical");

    private IEnumerable<GoldenCue> RealtimePlay() => RoomSteps.InOrder(
        () => In.Hover(In.Card(Drone), "hovering the drone card: bullet time"),
        () => BoardWatch.Frames("the clock in bullet time", Watch),
        () => In.Click(In.Card(Drone), "the drone selected while the battle runs"),
        () => In.ClickHex(Target(), "the drone deployed in real time"),
        () => BoardWatch.Frames("the clock back to speed", Watch),
        () => In.Key(Key.Space, "Space in blitz: no pulse to start"));

    private Domain.Primitives.HexCoord Target() =>
        BoardTargets.For(_stage.Battle, _stage.Snapshot, BoardHexes.Card(_stage.Snapshot, Drone))
        ?? throw new InvalidOperationException("The drone has nowhere to go.");
}
