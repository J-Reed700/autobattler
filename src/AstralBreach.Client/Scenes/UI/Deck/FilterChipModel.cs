namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>One filter chip.</summary>
/// <param name="Filter">The filter the chip applies.</param>
/// <param name="Label">The chip's label, with the count it would show, e.g. "UNITS [5]".</param>
/// <param name="Active">Whether the chip's filter is the one applied.</param>
internal sealed record FilterChipModel(DeckFilter Filter, string Label, bool Active);
