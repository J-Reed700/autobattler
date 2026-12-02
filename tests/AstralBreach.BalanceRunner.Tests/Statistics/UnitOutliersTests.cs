using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class UnitOutliersTests
{
    [Fact]
    public void UnitsAreJudgedAgainstTheMedianOfTheirClassAndListedMostEfficientFirst()
    {
        UnitTelemetryRow[] rows =
        [
            Row("champ_mid", UnitClass.Champion, deploys: 4, score: 10.0),
            Row("champ_top", UnitClass.Champion, deploys: 4, score: 20.0),
            Row("champ_low", UnitClass.Champion, deploys: 4, score: 5.0),
            Row("swarm_only", UnitClass.Swarm, deploys: 2, score: 3.0)
        ];

        UnitReport report = UnitOutliers.Judge(rows);

        Assert.Equal([(UnitClass.Champion, 10.0), (UnitClass.Swarm, 3.0)], report.ClassMedians.Select(m => (m.Class, m.EfficiencyScore)));
        Assert.Equal(
            [("champ_top", "**OP**"), ("champ_mid", "OK"), ("champ_low", "**WEAK**"), ("swarm_only", "OK")],
            report.Units.Select(u => (u.Row.Unit.UnitDefId, u.Flag)));
    }

    [Fact]
    public void AUnitThatNeverDeployedHasNoBasisForComparisonAndDoesNotMoveTheMedian()
    {
        UnitTelemetryRow[] rows =
        [
            Row("champ_a", UnitClass.Champion, deploys: 3, score: 8.0),
            Row("champ_never", UnitClass.Champion, deploys: 0, score: 0.0)
        ];

        UnitReport report = UnitOutliers.Judge(rows);

        Assert.Equal(8.0, Assert.Single(report.ClassMedians).EfficiencyScore);
        Assert.Equal("NO DATA", report.Units.Single(u => u.Row.Unit.UnitDefId == "champ_never").Flag);
    }

    [Fact]
    public void UnitsOfEqualEfficiencyAreListedByOrdinalId()
    {
        UnitTelemetryRow[] rows =
        [
            Row("b", UnitClass.Banner, deploys: 1, score: 2.0),
            Row("B", UnitClass.Banner, deploys: 1, score: 2.0),
            Row("a", UnitClass.Banner, deploys: 1, score: 2.0)
        ];

        Assert.Equal(["B", "a", "b"], UnitOutliers.Judge(rows).Units.Select(u => u.Row.Unit.UnitDefId));
    }

    [Fact]
    public void NoUnitsMakeAnEmptyReport()
    {
        UnitReport report = UnitOutliers.Judge([]);

        Assert.Empty(report.ClassMedians);
        Assert.Empty(report.Units);
    }

    private static UnitTelemetryRow Row(string id, UnitClass unitClass, int deploys, double score) =>
        new(
            new UnitIdentity(id, "faction", unitClass, Cost: 2),
            deploys,
            new UnitDeployAverages(0.0, 0.0, 0.0, 0.0, 0.0, 0.0),
            score);
}
