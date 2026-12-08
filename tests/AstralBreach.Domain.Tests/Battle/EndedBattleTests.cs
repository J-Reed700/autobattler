using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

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

    [Fact]
    public void ABossEncounterWithAPendingBossWaveIsNotWonUntilTheReinforcementBossFalls()
    {
        var bossId = new UnitDefId("unit_net_boss");
        UnitDefinition boss = new UnitDefinitionBuilder().Named(bossId, "Net Boss").OfClass(UnitClass.Boss).Build();
        BattleAggregate battle = new BattleBuilder()
            .InEncounter(EncounterTier.Boss)
            .WithUnit(boss)
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(bossId, 5, 1, SpawnPulse: 2, StartingTier: PromotionTiers.Base))
            .Build();

        Unit vanguard = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, vanguard.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();

        Assert.Equal(BattleOutcome.InProgress, battle.Outcome);
        Assert.Equal(BattlePhase.Command, battle.Phase);

        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Unit arrivedBoss = Assert.Single(battle.GetAliveUnits(Faction.Enemy), unit => unit.IsBoss);

        battle.DealDamage(null, arrivedBoss.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();

        Assert.Equal(BattleOutcome.Victory, battle.Outcome);
    }
}
