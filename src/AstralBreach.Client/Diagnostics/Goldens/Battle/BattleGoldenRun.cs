using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Startup;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Sets up a battle golden scene: the game's content, a seeded run on a staged battle screen, the unhandled-input
/// sentinel added last, and the scenario followed by the shader-parameter guard's own check.
/// </summary>
internal static class BattleGoldenRun
{
    public static GoldenSceneRunner Start(
        BattleGoldenScene scene,
        GoldenRecording recording,
        NewRunRequest request,
        Func<BattleStage, IEnumerable<GoldenCue>> scenario)
    {
        IContentCatalog catalog = GameContent.Load();
        var art = new ArtLibrary();
        var overlay = new BattleBoardOverlay(art);
        BattleStage stage = BattleStage.StartRun(art, scene, recording, overlay, catalog, request);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        scene.AddChild(sentinel);
        var guard = new ShaderParameterGuard(scene, new BattleCapture(scene, overlay).Capture);
        return new GoldenSceneRunner(recording, scenario(stage).Concat(guard.MetAVector3()), guard.Capture);
    }
}
