using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Which fight a row of the encounter matrix measures: a commander in a mode against an encounter.</summary>
internal sealed record EncounterCell(string CommanderId, string ModeLabel, int ActNumber, string EncounterId, EncounterTier Tier);
