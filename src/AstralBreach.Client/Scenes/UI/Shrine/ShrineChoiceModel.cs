namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>One choice the anomaly offers, as its card shows it.</summary>
/// <param name="Index">The choice's place among the anomaly's choices, which choosing it reports.</param>
/// <param name="Label">What the choice is called.</param>
/// <param name="Affordable">Whether the run holds the Salvage the choice costs; a card the run can't afford is greyed out and can't be chosen.</param>
/// <param name="Button">The card's button: "CHOOSE", or the Salvage the choice needs, e.g. "NEED 30 ◈".</param>
/// <param name="Tokens">What the choice changes, in the summary line's order; empty for a choice changing nothing.</param>
internal sealed record ShrineChoiceModel(
    int Index,
    string Label,
    bool Affordable,
    string Button,
    IReadOnlyList<ShrineTokenModel> Tokens);
