using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice.Handlers;

public sealed class AttackExecutedJuiceTests
{
    private static readonly UnitId Attacker = new(1);
    private static readonly UnitId Target = new(2);

    private readonly Juices _juices = new();

    [Fact]
    public void APlainAttackSoundsAsAnAttack()
    {
        JuicePlan plan = _juices.Plan(TestBattle.With(), new AttackExecutedEvent(5, Attacker, Target, 6, IsCritical: false));

        Assert.Equal<SfxCueId>([SfxCueId.Attack], plan.Sounds);
        Assert.Null(plan.Bark);
    }

    [Fact]
    public void ACritByThePlayersSideIsABigHit()
    {
        JuicePlan plan = _juices.Plan(Fielding(Faction.Player), new AttackExecutedEvent(5, Attacker, Target, 14, IsCritical: true));

        Assert.Equal<SfxCueId>([SfxCueId.CriticalHit], plan.Sounds);
        Assert.Equal(BarkTrigger.BigHit, plan.Bark);
    }

    [Fact]
    public void ACritByTheEnemyIsNoBigHit()
    {
        JuicePlan plan = _juices.Plan(Fielding(Faction.Enemy), new AttackExecutedEvent(5, Attacker, Target, 14, IsCritical: true));

        Assert.Equal<SfxCueId>([SfxCueId.CriticalHit], plan.Sounds);
        Assert.Null(plan.Bark);
    }

    private static BattleSnapshot Fielding(Faction attackerSide) =>
        TestBattle.With(TestBattle.Unit(Attacker.Value, attackerSide, new HexCoord(2, 2)));
}
