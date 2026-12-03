using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>A battle that has ended moves on to no further phase or pulse.</summary>
public sealed class EndedBattleTests
{
    [Fact]
    public void AnEndedBattleBeginsNoCommandPhase()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Win(battle);

        battle.BeginCommandPhase();

        Assert.Equal(BattlePhase.Ended, battle.Phase);
    }

    [Fact]
    public void AnEndedBattleEndsNoClashPulse()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Win(battle);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.EndClashPulse();

        Assert.Empty(events.Events.OfType<PulseEndedEvent>());
        Assert.Equal(BattlePhase.Ended, battle.Phase);
    }

    [Fact]
    public void AnEndedRealtimeBattleAdvancesNoWave()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);
        Win(battle);

        battle.AdvanceRealtimeWavePulse();

        Assert.Equal(1, battle.PulseNumber);
    }

    /// <summary>An outcome is decided once: a commander falling after the win neither turns it into a defeat nor reports a second end.</summary>
    [Fact]
    public void AWonBattleStaysWonWhenItsCommanderFallsAfterwards()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Win(battle);
        battle.EventBus.Flush();
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.DealDamage(null, battle.PlayerCommanderId, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();
        battle.EventBus.Flush();

        Assert.Equal(BattleOutcome.Victory, battle.Outcome);
        Assert.Empty(events.Events.OfType<BattleEndedEvent>());
    }

    private static void Win(BattleAggregate battle)
    {
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();
        Assert.Equal(BattleOutcome.Victory, battle.Outcome);
    }
}
