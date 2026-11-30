using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>The card a row of the card audit measures.</summary>
internal sealed record AuditedCard(string CardId, string Faction, CardType Type, CardRarity Rarity, string CostLabel);
