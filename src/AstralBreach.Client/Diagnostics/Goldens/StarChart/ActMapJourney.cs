using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// The second half of the act map golden's script: the run walked from its first map to the third act's, the map
/// shown on each return from a room; the news toast shown, dismissed and shown again; the smoke test's hooks; the run
/// saved from the menu and continued; then the made states, and new runs at deeper breaches. Long walks between the
/// states shown are travelled in one step each, the map synced on every return but checked only at the end.
/// </summary>
internal sealed class ActMapJourney
{
    // As wide as the game's window and taller: the stretch keeps its scale at one and gives the screens the extra height.
    private static readonly Vector2I TallerWindow = new(1440, 1000);

    private readonly ActMapScreen _screen;
    private readonly ActMapStage _stage;
    private readonly PointerSteps _steps;
    private readonly ChartControls _chart;
    private readonly IContentCatalog _catalog;

    public ActMapJourney(ActMapScreen screen, ActMapStage stage, PointerSteps steps, ChartControls chart, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(chart);
        ArgumentNullException.ThrowIfNull(catalog);
        _screen = screen;
        _stage = stage;
        _steps = steps;
        _chart = chart;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() =>
        FirstFloors().Concat(News()).Concat(FirstBoss()).Concat(LaterActs()).Concat(Hooks()).Concat(Menu()).Concat(MadeStates())
            .Concat(Depths());

    private IEnumerable<GoldenCue> FirstFloors() => RoomSteps.InOrder(
        () => _steps.Click(Medallion(_stage.NextTowardBoss()), "a skirmish in reach picked: the run enters its battle, and GameApp hides the map"),
        () => RoomSteps.Call(_stage.PassRoom, "the battle won and its reward taken: back on the map, standing on the first floor"),
        () => _steps.Hover(Medallion(_stage.NextTowardBoss()), "a sector in reach of where the run stands: the leg to it lit"),
        () => _steps.Click(Medallion(_stage.NextTowardBoss()), "that anomaly shrine picked: the map hidden again"),
        () => RoomSteps.Call(_stage.PassRoom, "the shrine's first offer taken: its news in the toast, and a second relic"));

    private IEnumerable<GoldenCue> News() => RoomSteps.InOrder(
        () => _steps.Hover(Medallion(_stage.Map.Route.VisitedNodeIds[0]), "a cleared sector behind the run"),
        () => _steps.Hover(Medallion(Standing()), "the sector the run stands on"),
        () => _steps.Click(_chart.ToastDismiss(), "the toast dismissed"),
        () => _steps.Click(_chart.ModePill(), "the map synced on the same news: the toast stays dismissed"),
        () => _steps.Click(_chart.ModePill(), "and back to clash"),
        () => RoomSteps.Call(() => _stage.WalkToFloor(6), "travelled to floor 6's reliquary vault: its news shows the toast again"),
        () => RoomSteps.Call(() => _stage.WalkToFloor(7), "the next floor's battle won: no news, so the toast hides"));

    private IEnumerable<GoldenCue> FirstBoss() => RoomSteps.InOrder(
        () => _steps.Drag(MouseButton.Right, _chart.MarginStroke(0.15f, 0.30f, 6), "a stroke inked before the boss"),
        () => RoomSteps.Call(() => _stage.WalkToFloor(10), "travelled to floor 10, the last before the boss"),
        () => _steps.Click(Medallion(_stage.NextTowardBoss()), "the boss picked: the map hidden for its battle"),
        () => RoomSteps.Call(_stage.BeatBossAndMoveOn, "the boss beaten and a relic of the transition's taken: act 2, the stroke wiped"));

    private IEnumerable<GoldenCue> LaterActs() => RoomSteps.InOrder(
        () => _steps.Hover(Medallion(_stage.Map.BossNodeId), "act 2's boss"),
        () => RoomSteps.Call(() => _stage.WalkToFloor(10), "travelled to act 2's floor 10"),
        () => RoomSteps.Call(() => _screen.SmokeSelectNode(_stage.NextTowardBoss()), "the smoke test's node pick, on the boss: the map hidden"),
        () => RoomSteps.Call(_stage.BeatBossAndMoveOn, "act 2's boss beaten: act 3, with seven relics"),
        () => _steps.Hover(Medallion(_stage.Map.BossNodeId), "act 3's boss"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.BountySignal)), "a skirmish with a bounty signal, a hazard of act 3's map alone"));

    private IEnumerable<GoldenCue> Hooks() => RoomSteps.InOrder(
        () => RoomSteps.Call(
            () => _screen.SmokeSelectNode(FirstUnder(SectorModifier.BountySignal)),
            "the smoke test's node pick, on a sector out of reach: raised, and refused by the run"),
        () => RoomSteps.Call(_screen.SmokeToggleMode, "the smoke test's mode switch: blitz"),
        () => RoomSteps.Call(_screen.SmokeToggleMode, "and back to clash"),
        () => RoomSteps.Call(_screen.SmokeOpenDeck, "the smoke test's deck: GameApp opens the deck viewer over the map"),
        () => RoomSteps.Call(_screen.SmokeSaveAndReturnToTitle, "the smoke test's save and return: the run saved, the map hidden"),
        () => RoomSteps.Call(_stage.Continue, "continued from the title: the saved run's map"));

    private IEnumerable<GoldenCue> Menu() => RoomSteps.InOrder(
        () => _steps.Click(_chart.MenuButton(), "the menu: the run saved, and the title hides the map"),
        () => RoomSteps.Call(_stage.Continue, "continued from the title once more"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _stage.Show(ActMapSnapshots.NoRelics(_stage.Run.GetSnapshot())), "made: no relic at all"),
        () => RoomSteps.Call(
            () => _stage.Show(ActMapSnapshots.RelicOfEveryRarity(_stage.Run.GetSnapshot(), _catalog)), "made: a relic of every rarity"),
        () => RoomSteps.Call(
            () => _stage.Show(ActMapSnapshots.UnderFluxSurge(_stage.Run.GetSnapshot(), _stage.Map.Route.ReachableNodeIds[0])),
            "made: a skirmish in reach in a flux surge, a hazard no map of the run holds"),
        () => _steps.Hover(Medallion(_stage.Map.Route.ReachableNodeIds[0]), "its dossier"));

    private IEnumerable<GoldenCue> Depths() => RoomSteps.InOrder(
        () => RoomSteps.Call(() => _stage.Begin(2), "a new run at breach depth 2: the depth readout in brass"),
        () => RoomSteps.Call(() => _stage.Begin(3), "a new run at depth 3: the readout turns red"),
        () => RoomSteps.Call(() => _stage.Begin(5), "a new run at depth 5, the deepest: every depth rule in the readout's tip"),
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.Elite)), "an elite whose last wave lands on pulse 3, which depth 5 hastens"),
        () => RoomSteps.Call(_stage.MountStashOnCommander, "the stash's gear mounted from the deck viewer: the deck button counts no gear"),
        () => RoomSteps.Call(() => _stage.StretchWindow(TallerWindow), "the window made taller: the chart laid out afresh in the bigger folio"));

    private Control Medallion(MapNodeId node) => _chart.Medallion(node);

    private MapNodeId Standing() =>
        _stage.Map.Route.CurrentNodeId ?? throw new InvalidOperationException("The golden run stands on no sector yet.");

    private MapNodeId FirstOf(MapNodeType type) => _stage.Map.Nodes.First(node => node.NodeType == type).Id;

    private MapNodeId FirstUnder(SectorModifier hazard) => _stage.Map.Nodes.First(node => node.Threat.Modifier == hazard).Id;
}
