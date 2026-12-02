using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>A card and what it did in the gauntlet of the commander it was audited with, before it is flagged against that commander's other cards.</summary>
internal sealed record MeasuredCard(CommanderDefId Commander, AuditedCard Card, CardImpactMeasure Impact);
