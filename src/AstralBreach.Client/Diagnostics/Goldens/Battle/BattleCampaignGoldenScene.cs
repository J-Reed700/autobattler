using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The root of Diagnostics/Goldens/BattleCampaignGolden.tscn: a real <see cref="Scenes.UI.BattleScreen"/>, placed as
/// GameApp places it, driven by real input through the battles and spoils of a seeded run's first act. See
/// tools/client-goldens.sh.
/// </summary>
public sealed partial class BattleCampaignGoldenScene : BattleGoldenScene
{
    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, recording => BattleGoldenRun.Start(
            this,
            recording,
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, 1, 0),
            stage => new CampaignScenario(stage).Play()));
    }

    public override void _Process(double delta) => _host.Advance(delta);
}
