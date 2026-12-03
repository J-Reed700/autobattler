using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Systems;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Each mode says whether a clash pulse can start now by the rule its start obeys: a tactical battle starts one from a
/// Command Phase while the battle is in progress, and a blitz, one endless clash, never starts one.
/// </summary>
public sealed class ClashPulseStartTests
{
    [Fact]
    public void ATacticalCommandPhaseCanStartAClashAndTheRunningClashCannotStartAnother()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        TacticalPulseModeController mode = Tactical();
        mode.Initialize(battle);

        Assert.True(mode.CanStartClashPulse(battle));
        Assert.True(mode.StartClashPulse(battle));

        Assert.Equal(BattlePhase.ClashPulse, battle.Phase);
        Assert.False(mode.CanStartClashPulse(battle));
        Assert.False(mode.StartClashPulse(battle));
    }

    [Fact]
    public void AnEndedTacticalBattleCannotStartAClash()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        TacticalPulseModeController mode = Tactical();
        mode.Initialize(battle);
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();

        Assert.False(mode.CanStartClashPulse(battle));
        Assert.False(mode.StartClashPulse(battle));
        Assert.Equal(BattlePhase.Ended, battle.Phase);
    }

    [Fact]
    public void ABlitzNeverStartsAClash()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        var mode = new RealtimeBlitzModeController(SystemsBattle.CardPlay(), SystemsBattle.TickService(), BattleAggregate.DefaultPulseDurationTicks);
        mode.Initialize(battle);

        Assert.False(mode.CanStartClashPulse(battle));
        Assert.False(mode.StartClashPulse(battle));
    }

    private static TacticalPulseModeController Tactical() =>
        new(SystemsBattle.CardPlay(), SystemsBattle.TickService(), BattleAggregate.DefaultPulseDurationTicks);
}
