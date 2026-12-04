namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>One count in the header.</summary>
/// <param name="Eyebrow">What it counts, e.g. "UNITS".</param>
/// <param name="Value">The count.</param>
/// <param name="Tone">How the count is colored.</param>
internal sealed record SummaryCellModel(string Eyebrow, string Value, SummaryTone Tone);
