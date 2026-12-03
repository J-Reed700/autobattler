using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class UnitTelemetryRowsTests
{
    private static readonly UnitDefId Deployed = new("deployed");
    private static readonly UnitDefId Idle = new("idle");
    private static readonly UnitDefId Absent = new("absent");

    [Fact]
    public void ARowPerUnitInTheOrderOfTheUnitsGiven()
    {
        var units = new Dictionary<UnitDefId, UnitIdentity>
        {
            [Absent] = Identity("absent", cost: 1),
            [Deployed] = Identity("deployed", cost: 2),
            [Idle] = Identity("idle", cost: 3)
        };

        List<UnitTelemetryRow> rows = UnitTelemetryRows.Build(units, Ledger());

        Assert.Equal(["absent", "deployed", "idle"], rows.Select(r => r.Unit.UnitDefId));
    }

    [Fact]
    public void ADeployedUnitsAveragesAreItsTotalsOverItsDeployments()
    {
        List<UnitTelemetryRow> rows = UnitTelemetryRows.Build(
            new Dictionary<UnitDefId, UnitIdentity> { [Deployed] = Identity("deployed", cost: 2) },
            Ledger());

        UnitTelemetryRow row = Assert.Single(rows);
        Assert.Equal(4, row.Deploys);
        Assert.Equal(25.0, row.Averages.AvgDamage);
        Assert.Equal(12.5, row.Averages.DamagePerEnergy);
        Assert.Equal(3.0, row.Averages.AvgShieldHeal);
        Assert.Equal(2.5, row.Averages.AvgStatusStacks);
        Assert.Equal(0.5, row.Averages.AvgKills);
        Assert.Equal(75.0, row.Averages.SurvivalPercent);
        Assert.Equal(UnitEfficiency.Score(25.0, 3.0, 2.5, energyCost: 2), row.EfficiencyScore);
    }

    [Fact]
    public void AUnitThatNeverDeployedGetsAnAllZeroRow()
    {
        var units = new Dictionary<UnitDefId, UnitIdentity> { [Idle] = Identity("idle", cost: 3), [Absent] = Identity("absent", cost: 3) };

        List<UnitTelemetryRow> rows = UnitTelemetryRows.Build(units, Ledger());

        Assert.All(rows, row =>
        {
            Assert.Equal(0, row.Deploys);
            Assert.Equal(new UnitDeployAverages(0.0, 0.0, 0.0, 0.0, 0.0, 0.0), row.Averages);
            Assert.Equal(0.0, row.EfficiencyScore);
        });
    }

    [Fact]
    public void ADeployedUnitsSurvivalNeverGoesBelowZero()
    {
        var ledger = UnitTelemetryLedger.OfBattles(
        [
            new Dictionary<UnitDefId, UnitBattleTelemetry> { [Deployed] = Telemetry(Deployed, deployments: 2, deaths: 5) }
        ]);

        UnitTelemetryRow row = Assert.Single(UnitTelemetryRows.Build(new Dictionary<UnitDefId, UnitIdentity> { [Deployed] = Identity("deployed", 1) }, ledger));

        Assert.Equal(0.0, row.Averages.SurvivalPercent);
    }

    private static UnitBattleTelemetry Telemetry(UnitDefId unit, int deployments, int deaths)
    {
        var telemetry = new UnitBattleTelemetry(unit);
        telemetry.AddDeployments(deployments);
        telemetry.AddDeaths(deaths);
        return telemetry;
    }

    private static UnitBattleTelemetry DeployedTelemetry()
    {
        UnitBattleTelemetry telemetry = Telemetry(Deployed, deployments: 4, deaths: 1);
        telemetry.AddDamageDealt(100);
        telemetry.AddShieldGranted(8);
        telemetry.AddHealApplied(4);
        telemetry.AddStatusStacks(StatusType.Blight, 3);
        telemetry.AddStatusStacks(StatusType.Stasis, 2);
        telemetry.AddStatusStacks(StatusType.RiftBleed, 4);
        telemetry.AddStatusStacks(StatusType.PlasmaBurn, 1);
        telemetry.AddKills(2);
        return telemetry;
    }

    private static UnitIdentity Identity(string id, int cost) => new(id, "faction", UnitClass.Champion, cost);

    private static UnitTelemetryLedger Ledger() =>
        UnitTelemetryLedger.OfBattles(
        [
            new Dictionary<UnitDefId, UnitBattleTelemetry>
            {
                [Deployed] = DeployedTelemetry(),
                [Idle] = new(Idle)
            }
        ]);
}
