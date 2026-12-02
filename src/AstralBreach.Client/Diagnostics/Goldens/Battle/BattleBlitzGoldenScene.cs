using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The root of Diagnostics/Goldens/BattleBlitzGolden.tscn: a real <see cref="Scenes.UI.BattleScreen"/>, placed as
/// GameApp places it, driven by real input through one battle switched between the modes and lost in real time. See
/// tools/client-goldens.sh.
/// </summary>
public sealed partial class BattleBlitzGoldenScene : Node
{
    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, recording => BattleGoldenRun.Start(
            this,
            recording,
            new NewRunRequest(new CommanderDefId("solarius"), BattleModeKind.TacticalClash, 3, 0),
            stage => new BlitzScenario(stage).Play()));
    }

    public override void _Process(double delta) => _host.Advance(delta);
}
