using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The root of Diagnostics/Goldens/BattleCommandGolden.tscn: a real <see cref="Scenes.UI.BattleScreen"/>, placed as
/// GameApp places it, driven by real input through two battles of a seeded tactical run. See tools/client-goldens.sh.
/// </summary>
public sealed partial class BattleCommandGoldenScene : BattleGoldenScene
{
    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, recording => BattleGoldenRun.Start(
            this,
            recording,
            new NewRunRequest(new CommanderDefId("solarius"), BattleModeKind.TacticalClash, 113, 0),
            stage => new CommandScenario(stage).Play()));
    }

    public override void _Process(double delta) => _host.Advance(delta);
}
