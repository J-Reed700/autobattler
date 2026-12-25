using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What starting a Clash Pulse does, in its order, and that an ended battle starts none.</summary>
public sealed class PulseStartTests
{
    [Fact]
    public void AnEndedBattleStartsNoClashPulse()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(BattleOutcome.Victory, battle.Outcome);
        Assert.Equal(BattlePhase.Ended, battle.Phase);
        Assert.Equal(0, battle.PulseNumber);
    }

    [Fact]
    public void AWaveArrivingAsTheSpireEscalatesIsEscalatedToo()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 1, SpawnPulse: 4, StartingTier: PromotionTiers.Base))
            .Build();

        for (int pulse = 1; pulse <= 4; pulse++)
        {
            battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        }

        IReadOnlyList<Unit> enemies = battle.GetAliveUnits(Faction.Enemy);
        Assert.Equal(2, enemies.Count);
        Assert.All(enemies, enemy => Assert.Equal(1.15, enemy.EscalationMultiplier));
    }

    /// <summary>
    /// Entering real time starts its one long clash, which brings the Forge synergy's Stars for a pulse: here the
    /// commander and an ally, two different Forge units, reach the synergy's first tier.
    /// </summary>
    [Fact]
    public void EnteringRealTimeGrantsTheForgeSynergysPulseStars()
    {
        UnitDefId allyId = new("unit_net_forge_ally");
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .WithTraits(UnitTrait.Forge)
            .Build();
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(commander)
            .WithUnit(new UnitDefinitionBuilder().Named(allyId, "Net Forge Ally").WithTraits(UnitTrait.Forge).Build())
            .Build();
        Assert.NotNull(battle.TryDeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1), DeployedCardLoadouts.Plain));
        int stars = battle.Embers;
        int pulseStars = battle.SynergiesOf(Faction.Player).ForgePulseEmbers;
        Assert.True(pulseStars > 0);

        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);

        Assert.Equal(stars + pulseStars, battle.Embers);
    }
}
