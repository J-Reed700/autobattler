namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>A unit's row of the unit report and the verdict on its efficiency.</summary>
internal sealed record UnitVerdictRow(UnitTelemetryRow Row, string Flag);
