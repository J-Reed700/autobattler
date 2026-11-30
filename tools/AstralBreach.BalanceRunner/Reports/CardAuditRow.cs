namespace AstralBreach.BalanceRunner.Reports;

/// <summary>One row of the card audit: a card, its measured impact and the verdict on it.</summary>
internal sealed record CardAuditRow(AuditedCard Card, CardImpactMeasure Impact, string Flag);
