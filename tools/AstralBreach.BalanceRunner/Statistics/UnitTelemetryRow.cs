namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One row of the unit report: a unit, how often it deployed, what it averaged and how efficient that makes it.</summary>
internal sealed record UnitTelemetryRow(UnitIdentity Unit, int Deploys, UnitDeployAverages Averages, double EfficiencyScore);
