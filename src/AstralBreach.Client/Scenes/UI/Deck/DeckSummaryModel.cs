namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The header's counts, in three groups set apart by rules.</summary>
/// <param name="Deck">The deck's size.</param>
/// <param name="Types">The deck's cards of each type.</param>
/// <param name="Holdings">The stash's modules and the relics.</param>
internal sealed record DeckSummaryModel(SummaryCellModel Deck, IReadOnlyList<SummaryCellModel> Types, IReadOnlyList<SummaryCellModel> Holdings);
