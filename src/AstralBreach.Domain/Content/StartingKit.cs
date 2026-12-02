using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>What a run with a commander starts with: the commander's starting relic and its starter deck.</summary>
/// <param name="RelicId">The relic the run starts with.</param>
/// <param name="DeckCardIds">The cards of the deck the run starts with, a card listed once per copy.</param>
public sealed record StartingKit(RelicDefId RelicId, IReadOnlyList<CardDefId> DeckCardIds);
