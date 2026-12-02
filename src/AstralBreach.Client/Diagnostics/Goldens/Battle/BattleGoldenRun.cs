using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Startup;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Sets up a battle golden scene: the game's content, a seeded run on a staged battle screen, the unhandled-input
/// sentinel added last, and the scenario followed by the shader-parameter guard's own check.
/// </summary>
internal static class BattleGoldenRun
{
    public static GoldenSceneRunner Start(
        Node scene,
        GoldenRecording recording,
        NewRunRequest request,
        Func<BattleStage, IEnumerable<GoldenCue>> scenario)
    {
        IContentCatalog catalog = GameContent.Load();
        var overlay = new BattleBoardOverlay();
        BattleStage stage = BattleStage.StartRun(scene, recording, overlay, catalog, request);
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        scene.AddChild(sentinel);
        var guard = new ShaderParameterGuard(scene, new BattleCapture(scene, overlay).Capture);
        return new GoldenSceneRunner(recording, scenario(stage).Concat(guard.MetAVector3()), guard.Capture);
    }
}
