using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// The first half of the act map golden's script, on the first map of a new run: the map placed and opened, every kind
/// of sector's dossier and every hazard the map holds, the legend's spotlights, the sketch pen and its inks, the
/// header's mode pill and deck button, and a click on a sector out of reach.
/// </summary>
internal sealed class ActMapTour
{
    private readonly ActMapStage _stage;
    private readonly PointerSteps _steps;
    private readonly ChartControls _chart;

    public ActMapTour(ActMapStage stage, PointerSteps steps, ChartControls chart)
    {
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(chart);
        _stage = stage;
        _steps = steps;
        _chart = chart;
    }

    public IEnumerable<GoldenCue> Play() =>
        Opening().Concat(CombatDossiers()).Concat(RoomDossiers()).Concat(Spotlights()).Concat(Sketching()).Concat(Header());

    private IEnumerable<GoldenCue> Opening() => RoomSteps.InOrder(
        () => [GoldenCue.Checkpoint("placed as GameApp places it: built and hidden, before any run")],
        () => RoomSteps.Call(() => _stage.Begin(0), "a new run's first map: act 1, the first floor's skirmishes in reach"));

    private IEnumerable<GoldenCue> CombatDossiers() => RoomSteps.InOrder(
        () => _steps.Hover(Medallion(_stage.Map.Route.ReachableNodeIds[0]), "a skirmish in reach: its dossier, and every route on from it"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.ReinforcedPerimeter)), "a skirmish out of reach behind a reinforced perimeter"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.GravityWell)), "a skirmish in a gravity well"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.IonStorm)), "a skirmish in an ion storm"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.Overclocked)), "an overclocked elite, the apex of the act"),
        () => _steps.Hover(Medallion(_stage.Map.BossNodeId), "the act's boss: its sanctum, nameplate and squad"));

    private IEnumerable<GoldenCue> RoomDossiers() => RoomSteps.InOrder(
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.ForgeCamp)), "a forge camp"),
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.VoidMarket)), "a void market"),
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.AnomalyShrine)), "an anomaly shrine, its anomaly named"),
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.TreasureVault)), "a reliquary vault"),
        () => _steps.Hover(Medallion(FirstOf(MapNodeType.ArmoryRelay)), "an armory relay"),
        () => _steps.MoveTo(_chart.Margin(0.1f), "the pointer off every sector: the dossier hides and the routes settle"));

    private IEnumerable<GoldenCue> Spotlights() => RoomSteps.InOrder(
        () => _steps.Hover(_chart.Pill("ELITE"), "the legend's elite pill under the pointer: the elites spotlit"),
        () => _steps.Click(_chart.Pill("ELITE"), "the elite pill clicked: the spotlight pinned"),
        () => _steps.MoveTo(_chart.Margin(0.1f), "the pointer off the legend: the elites stay spotlit"),
        () => _steps.Hover(Medallion(FirstUnder(SectorModifier.Overclocked)), "an elite hovered under the pinned spotlight"),
        () => _steps.Hover(_chart.Pill("◆ HAZARD"), "the hazard pill under the pointer: the hazards spotlit over the pinned elites"),
        () => _steps.Click(_chart.Pill("◆ HAZARD"), "the hazard pill clicked: the hazards pinned instead"),
        () => _steps.Click(_chart.Pill("◆ HAZARD"), "clicked again: unpinned, the hazards still lit under the pointer"),
        () => _steps.MoveTo(_chart.Margin(0.1f), "the pointer off the legend: nothing spotlit"));

    // The strokes run along the folio's top margin, above every sector.
    private IEnumerable<GoldenCue> Sketching() => RoomSteps.InOrder(
        () => _steps.Drag(MouseButton.Right, _chart.MarginStroke(0.15f, 0.30f, 6), "a right-drag inks a stroke, the pen off: undo and clear wake"),
        () => _steps.Click(_chart.SketchPen(), "the sketch pen on: the chart takes left-drags"),
        () => _steps.Click(_chart.Swatch(2), "the third ink chosen"),
        () => _steps.Drag(MouseButton.Left, _chart.MarginStroke(0.62f, 0.78f, 6), "a left-drag inks a stroke in the third ink"),
        () => _steps.Drag(MouseButton.Right, _chart.MarginStroke(0.80f, 0.92f, 6), "a right-drag with the pen on: a dot, and the stroke after it"),
        () => _steps.Click(_chart.UndoStroke(), "undo takes back the last stroke"),
        () => _steps.Click(_chart.ClearStrokes(), "clear wipes the rest: undo and clear sleep"),
        () => _steps.Click(_chart.SketchPen(), "the sketch pen off"),
        () => _steps.ClickAt(_chart.Margin(0.25f), MouseButton.Right, "a right-click without a drag inks a dot"));

    private IEnumerable<GoldenCue> Header() => RoomSteps.InOrder(
        () => _steps.Click(_chart.ModePill(), "the mode pill: the run switches to blitz, and the map is synced"),
        () => _steps.Click(_chart.ModePill(), "and back to clash"),
        () => _steps.Click(_chart.DeckButton(), "the deck button: GameApp opens the deck viewer over the map, which stays as it was"),
        () => _steps.Click(Medallion(FirstUnder(SectorModifier.ReinforcedPerimeter)), "a click on a sector out of reach: nothing"));

    private Control Medallion(MapNodeId node) => _chart.Medallion(node);

    private MapNodeId FirstOf(MapNodeType type) => _stage.Map.Nodes.First(node => node.NodeType == type).Id;

    private MapNodeId FirstUnder(SectorModifier hazard) => _stage.Map.Nodes.First(node => node.Threat.Modifier == hazard).Id;
}
