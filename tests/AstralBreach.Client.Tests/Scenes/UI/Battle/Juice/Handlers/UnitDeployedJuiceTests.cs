using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice.Handlers;

public sealed class UnitDeployedJuiceTests
{
    private static readonly UnitDefId Seraphina = new("seraphina_solar_vanguard");
    private static readonly UnitDefId Railgunner = new("railgunner");
    private static readonly UnitDefId Warden = new("obsidian_warden");

    private readonly Juices _juices = new();

    [Fact]
    public void ADeployedHeroIsToastedAndHeralded()
    {
        JuicePlan plan = Deploy(Seraphina, Faction.Player, tick: 0);

        Assert.Equal<string>(["HERO DEPLOYED: Seraphina, Solar Vanguard"], plan.Toasts);
        Assert.Equal<SfxCueId>([SfxCueId.HeroDeploy], plan.Sounds);
    }

    [Fact]
    public void AnOrdinaryDeployIsLeftToTheCardsCue()
    {
        JuicePlan plan = Deploy(Railgunner, Faction.Player, tick: 3);

        Assert.Empty(plan.Toasts);
        Assert.Empty(plan.Sounds);
    }

    [Fact]
    public void TheOpeningEnemiesArriveQuietly()
    {
        Assert.Empty(Deploy(Warden, Faction.Enemy, tick: 0).Sounds);
    }

    [Fact]
    public void ALaterEnemyWaveSoundsTheHorn()
    {
        JuicePlan plan = Deploy(Railgunner, Faction.Enemy, tick: 120);

        Assert.Equal<SfxCueId>([SfxCueId.WaveHorn], plan.Sounds);
        Assert.Null(plan.BossTaunt);
    }

    [Fact]
    public void ABossInAWaveIsCalledOutAndTaunts()
    {
        JuicePlan plan = DeployIn(TestBattle.BossFight(Warden, PromotionStage.Base), Warden, Faction.Enemy, tick: 120);

        Assert.Equal(new BossArrival(Warden, "Obsidian Warden", PromotionStage.Base), plan.BossTaunt);
        Assert.Equal(new MomentCue("BOSS CONTACT", BattleTone.EnemyAccent), plan.Callout);
        Assert.Equal<SfxCueId>([SfxCueId.WaveHorn], plan.Sounds);
    }

    // The content names every unit a battle fields, so a unit it doesn't know is a broken battle, not one to play quietly.
    [Fact]
    public void AnEnemyTheContentDoesntKnowIsAnError()
    {
        Assert.Throws<KeyNotFoundException>(() => Deploy(new UnitDefId("no_such_unit"), Faction.Enemy, tick: 120));
    }

    private JuicePlan Deploy(UnitDefId unit, Faction faction, int tick) => DeployIn(TestBattle.With(), unit, faction, tick);

    private JuicePlan DeployIn(BattleSnapshot battle, UnitDefId unit, Faction faction, int tick) =>
        _juices.Plan(battle, new UnitDeployedEvent(tick, new UnitId(7), unit, faction, new HexCoord(5, 1)));
}
