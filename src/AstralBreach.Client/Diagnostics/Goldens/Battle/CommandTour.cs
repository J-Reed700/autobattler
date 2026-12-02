using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The first command phase of the command golden's opening battle, card by card: a unit hovered, selected, aimed where
/// it can't go and deployed; a second unit aimed at the first, kept selected through a right press over the board and
/// cleared with Escape; a banner refused on a held hex then raised; an augment refused off an ally then fitted; and an
/// order the energy left can't pay for.
/// </summary>
internal sealed class CommandTour
{
    private const string Drone = "card_forge_ember_drone";
    private const string Smith = "card_forge_anvil_smith";
    private const string Anvil = "card_forge_world_anvil";
    private const string Plate = "card_arm_gilded_plate";
    private const string Promotion = "card_field_promotion";

    private readonly BattleStage _stage;

    public CommandTour(BattleStage stage)
    {
        _stage = stage;
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(Deploy, HeldSelection, Banner, Augment, Unaffordable);

    private IEnumerable<GoldenCue> Deploy() => RoomSteps.InOrder(
        () => In.Hover(In.Card(Drone), "hovering the ember drone card"),
        () => In.Click(In.Card(Drone), "the ember drone selected"),
        () => In.HoverHex(Enemy().Position, "hovering an enemy with the drone selected"),
        () => In.ClickHex(BeyondDeployZone(), "the drone aimed at an empty hex beyond the deploy zone"),
        () => In.ClickHex(Commander().Position, "the drone aimed at the commander"),
        () => In.ClickHex(Target(Drone), "the drone deployed"),
        () => BoardWatch.Frames("the drone landing", 30));

    private IEnumerable<GoldenCue> HeldSelection() => RoomSteps.InOrder(
        () => In.Click(In.Card(Smith), "the anvil smith selected"),
        () => In.ClickHex(Ally().Position, "the smith aimed at the drone"),
        () => In.ClickAt(In.Pointer.Over(Ally().Position), MouseButton.Right, "a right press over the board, smith still selected"),
        () => In.Key(Key.Escape, "Escape clears the selection"));

    private IEnumerable<GoldenCue> Banner() => RoomSteps.InOrder(
        () => In.Click(In.Card(Anvil), "the world anvil selected"),
        () => In.ClickHex(Ally().Position, "the anvil aimed at the drone's hex"),
        () => In.ClickHex(Target(Anvil), "the anvil raised"),
        () => BoardWatch.Frames("the anvil landing", 30));

    private IEnumerable<GoldenCue> Augment() => RoomSteps.InOrder(
        () => In.Click(In.Card(Plate), "the gilded plate selected"),
        () => In.ClickHex(OpenDeployHex(), "the plate aimed at an empty deploy hex"),
        () => In.ClickHex(Enemy().Position, "the plate aimed at an enemy"),
        () => In.ClickHex(Ally().Position, "the plate fitted to the drone"),
        () => BoardWatch.Frames("the plate fitting", 20));

    private IEnumerable<GoldenCue> Unaffordable() => RoomSteps.InOrder(
        () => In.Click(In.Card(Promotion), "field promotion clicked with too little energy"));

    private HexCoord Target(string cardId) =>
        BoardTargets.For(_stage.Battle, _stage.Snapshot, BoardHexes.Card(_stage.Snapshot, cardId))
        ?? throw new InvalidOperationException($"{cardId} has nowhere to go.");

    private UnitSnapshot Enemy() => BoardHexes.Unit(_stage.Snapshot, "an enemy", unit => unit.Faction == Faction.Enemy);

    private UnitSnapshot Commander() =>
        BoardHexes.Unit(_stage.Snapshot, "the commander", unit => unit.Profile.UnitClass == UnitClass.Commander);

    private UnitSnapshot Ally() => BoardHexes.Unit(
        _stage.Snapshot, "an ally", unit => unit.Faction == Faction.Player && unit.Profile.UnitClass != UnitClass.Commander);

    private HexCoord BeyondDeployZone() => BoardHexes.First(
        "an empty hex beyond the deploy zone",
        hex => BoardHexes.IsEmpty(_stage.Snapshot, hex) && !BattleFactory.Board.IsInStartingZone(Faction.Player, hex));

    private HexCoord OpenDeployHex() => BoardHexes.First(
        "an empty deploy hex", hex => BoardHexes.IsEmpty(_stage.Snapshot, hex) && _stage.Battle.IsValidPlayerDeployHex(hex));
}
