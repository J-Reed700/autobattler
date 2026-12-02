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
            new Dictionary<UnitDefId, UnitBattleTelemetry> { [Deployed] = new(Deployed) { Deployments = 2, Deaths = 5 } }
        ]);

        UnitTelemetryRow row = Assert.Single(UnitTelemetryRows.Build(new Dictionary<UnitDefId, UnitIdentity> { [Deployed] = Identity("deployed", 1) }, ledger));

        Assert.Equal(0.0, row.Averages.SurvivalPercent);
    }

    private static UnitIdentity Identity(string id, int cost) => new(id, "faction", UnitClass.Champion, cost);

    private static UnitTelemetryLedger Ledger() =>
        UnitTelemetryLedger.OfBattles(
        [
            new Dictionary<UnitDefId, UnitBattleTelemetry>
            {
                [Deployed] = new(Deployed)
                {
                    Deployments = 4,
                    TotalDamageDealt = 100,
                    TotalShieldGranted = 8,
                    TotalHealApplied = 4,
                    TotalBlightApplied = 3,
                    TotalStasisApplied = 2,
                    TotalRiftBleedApplied = 4,
                    TotalBurnApplied = 1,
                    TotalKills = 2,
                    Deaths = 1
                },
                [Idle] = new(Idle)
            }
        ]);
}
