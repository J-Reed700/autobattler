using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// The root of Diagnostics/Goldens/RunEndGolden.tscn: a real <see cref="RunEndScreen"/>, placed and shown as GameApp
/// does, over a seeded run lost in its second act, driven through synthesized mouse and key input and recorded at fixed
/// frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class RunEndGoldenScene : Node
{
    private static readonly Guid PinnedStamp = new("c3000000-0000-4000-8000-000000000001");
    private static readonly DateTimeOffset RecordedAt = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        LostRun lost = LostRun.Play(catalog);
        lost.Meta.RecordFinishedRun(lost.Enter(), RecordedAt);
        RunPerformanceSnapshot basePerf = lost.Meta.GetSnapshot().RecentRuns[0].Telemetry.Performance;
        var screen = new RunEndScreen(new ArtLibrary()) { Name = "RunEndScreen" };
        var wardrobe = new RoomWardrobe(lost.Meta, catalog, screen.RefreshHeroCosmetics);
        var log = new LastBattleLog(lost.KillingBlowSummary, lost.CommanderBlows);

        // GameApp's sync of a finished run: ShowMetaProgress redraws the screen's cosmetics, then the summary shows
        // with the log of the run's last battle and its evaluated standing.
        var stage = new RoomStage(this, screen, lost, RunPhase.Defeat, snapshot =>
        {
            wardrobe.Redraw();
            (RunSnapshot pinnedRun, RunStandingSnapshot standing) =
                RunEndSnapshots.ResolveStanding(snapshot, basePerf, catalog, PinnedStamp);
            screen.ShowSummary(
                pinnedRun,
                catalog,
                wardrobe.Cosmetics,
                log.KillingBlowSummary,
                log.CommanderBlows,
                standing,
                masteryUnlocks: []);
        });
        Listen(screen, stage, wardrobe, new GoldenEvents(recording));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var pointer = new PointerSteps(new RoomPointer(GetViewport()));
        var scenario = new RunEndScenario(screen, stage, new RoomSteps(stage), pointer, wardrobe, log, catalog);
        var dump = new NodeTreeDump();
        return new GoldenSceneRunner(recording, scenario.Play(), () => dump.Capture(this));
    }

    // Each event is written down, then answered as GameApp answers it: a new run or the title, either of which hides
    // the screen; an equip, then the screen's cosmetics redrawn.
    private static void Listen(RunEndScreen screen, RoomStage stage, RoomWardrobe wardrobe, GoldenEvents events)
    {
        screen.PlayAgainRequested += events.Of(nameof(RunEndScreen.PlayAgainRequested));
        screen.ReturnToTitleRequested += events.Of(nameof(RunEndScreen.ReturnToTitleRequested));
        screen.OpenLeaderboardRequested += events.Of<RunId>(nameof(RunEndScreen.OpenLeaderboardRequested));
        screen.EquipCosmeticRequested +=
            events.Of<CommanderDefId, CosmeticSlot, CosmeticDefId?>(nameof(RunEndScreen.EquipCosmeticRequested));
        screen.PlayAgainRequested += stage.Leave;
        screen.ReturnToTitleRequested += stage.Leave;
        screen.EquipCosmeticRequested += wardrobe.Dress;
    }
}
