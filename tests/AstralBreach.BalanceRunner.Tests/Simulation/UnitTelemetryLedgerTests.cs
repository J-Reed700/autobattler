using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class UnitTelemetryLedgerTests
{
    private static readonly UnitDefId Unit = new("unit_a");
    private static readonly UnitDefId Other = new("unit_b");

    [Fact]
    public void EveryBattleOfALedgerAddsToTheUnitsItDeployed()
    {
        UnitTelemetryLedger ledger = UnitTelemetryLedger.OfBattles(
        [
            Battle((Unit, deployments: 1, damage: 10)),
            Battle((Unit, deployments: 2, damage: 5), (Other, deployments: 1, damage: 7))
        ]);

        Assert.Equal((3, 15L), Totals(ledger, Unit));
        Assert.Equal((1, 7L), Totals(ledger, Other));
    }

    [Fact]
    public void AUnitNoBattleDeployedHasNoTelemetry()
    {
        UnitTelemetryLedger ledger = UnitTelemetryLedger.OfBattles([Battle((Unit, 1, 10))]);

        Assert.Null(ledger.Find(Other));
    }

    [Fact]
    public void ALedgerNeverSharesATotalWithTheBattleItWasBuiltFrom()
    {
        Dictionary<UnitDefId, UnitBattleTelemetry> battle = Battle((Unit, 1, 10));

        UnitTelemetryLedger.OfBattles([battle, battle]);

        Assert.Equal(1, battle[Unit].Deployments);
    }

    [Fact]
    public void TheSumHoldsEveryLedgerNotJustTheLast()
    {
        UnitTelemetryLedger first = UnitTelemetryLedger.OfBattles([Battle((Unit, 1, 10))]);
        UnitTelemetryLedger second = UnitTelemetryLedger.OfBattles([Battle((Unit, 2, 20), (Other, 1, 4))]);
        UnitTelemetryLedger third = UnitTelemetryLedger.OfBattles([Battle((Unit, 4, 40))]);

        UnitTelemetryLedger sum = UnitTelemetryLedger.Sum([first, second, third]);

        Assert.Equal((7, 70L), Totals(sum, Unit));
        Assert.Equal((1, 4L), Totals(sum, Other));
    }

    [Fact]
    public void SummingLeavesTheLedgersItWasGivenAsTheyWere()
    {
        UnitTelemetryLedger first = UnitTelemetryLedger.OfBattles([Battle((Unit, 1, 10))]);

        UnitTelemetryLedger.Sum([first, first]);

        Assert.Equal((1, 10L), Totals(first, Unit));
    }

    [Fact]
    public void ARealBattlesTelemetryIsCountedOncePerBattle()
    {
        var battle = RealBattle.Fought().Telemetry.UnitTelemetry;
        UnitDefId commander = RealBattle.Vaelis.UnitDefId;

        UnitTelemetryLedger ledger = UnitTelemetryLedger.OfBattles([battle, battle, battle]);

        Assert.Equal(3 * battle[commander].Deployments, ledger.Find(commander)!.Deployments);
    }

    private static (int Deployments, long Damage) Totals(UnitTelemetryLedger ledger, UnitDefId unit)
    {
        UnitBattleTelemetry total = ledger.Find(unit)!;
        return (total.Deployments, total.TotalDamageDealt);
    }

    private static Dictionary<UnitDefId, UnitBattleTelemetry> Battle(params (UnitDefId Unit, int deployments, long damage)[] units) =>
        units.ToDictionary(
            u => u.Unit,
            u =>
            {
                var telemetry = new UnitBattleTelemetry(u.Unit);
                telemetry.AddDeployments(u.deployments);
                telemetry.AddDamageDealt(u.damage);
                return telemetry;
            });
}
