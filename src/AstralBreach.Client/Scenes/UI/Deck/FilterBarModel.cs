namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The deck tab's filter chips, which only the deck tab shows.</summary>
/// <param name="Shown">Whether the chips show, which they do on the deck tab.</param>
/// <param name="Chips">The chips in order; none when they don't show.</param>
internal sealed record FilterBarModel(bool Shown, IReadOnlyList<FilterChipModel> Chips);
