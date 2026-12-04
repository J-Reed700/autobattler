using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Combat;
using AstralBreach.Domain.Tests.Run;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// The commander enters a battle with the HP and Max HP the run has given it, and the sector scales those, so a run whose
/// Max HP has grown past the commander's own keeps the HP it fights with in any sector.
/// </summary>
public sealed class CommanderRunHpTests
{
    private const int OwnMaxHp = 100;
    private const int RunMaxHp = 140;
    private const int RunHp = 130;
    private const int Attack = 20;
    private const int Flux = 40;

    [Fact]
    public void UnderAFluxSurgeTheCommanderEntersWithTheRunsHpAndMaxHpAndBoostedOffense()
    {
        Unit commander = BattleAt(SectorModifier.FluxSurge, RunHp, RunMaxHp).PlayerCommander;

        Assert.Equal(RunMaxHp, commander.Stats.MaxHp);
        Assert.Equal(RunHp, commander.CurrentHp);
        // 1.15 times its 20 attack and 40 flux.
        Assert.Equal(23, commander.Stats.Offense.Attack);
        Assert.Equal(46, commander.Stats.Offense.Flux);
    }

    [Fact]
    public void InAPlainSectorTheCommanderEntersWithTheRunsHpAndMaxHpAndItsOwnOffense()
    {
        Unit commander = BattleAt(SectorModifier.None, RunHp, RunMaxHp).PlayerCommander;

        Assert.Equal(RunMaxHp, commander.Stats.MaxHp);
        Assert.Equal(RunHp, commander.CurrentHp);
        Assert.Equal(Attack, commander.Stats.Offense.Attack);
        Assert.Equal(Flux, commander.Stats.Offense.Flux);
    }

    [Fact]
    public void ARunKeepsItsHpThroughAFluxSurgeBattleItsCommanderWinsUntouched()
    {
        RunAggregate run = RestoreFixture.Restore(
            RestoreFixture.InBattle().WithResources(static resources => resources with { MaxHp = RunMaxHp, CurrentHp = RunHp }),
            RestoreFixture.Map);
        BattleAggregate battle = BattleAt(SectorModifier.FluxSurge, run.CurrentHp, run.MaxHp);
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.EvaluateOutcome();

        Assert.Equal(RunOperationError.None, run.CompleteBattle(battle.Outcome, battle.PlayerCommander.CurrentHp, TestRuns.NoCosmetics));

        Assert.Equal(RunHp, run.CurrentHp);
        Assert.Equal(RunMaxHp, run.MaxHp);
    }

    private static BattleAggregate BattleAt(SectorModifier modifier, int commanderHp, int runMaxHp) =>
        new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder()
                .Named(BattleBuilder.CommanderId, "Net Commander")
                .OfClass(UnitClass.Commander)
                .WithMaxHp(OwnMaxHp)
                .WithAttack(Attack)
                .WithFlux(Flux)
                .Build())
            .WithCommanderHp(commanderHp, runMaxHp)
            .AtSector(1, 0, 0, modifier)
            .Build();
}
