namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>One choice the anomaly offers, as its card shows it.</summary>
/// <param name="Index">The choice's place among the anomaly's choices, which choosing it reports.</param>
/// <param name="Label">What the choice is called.</param>
/// <param name="CanChoose">Whether the Domain allows taking the choice right now; a blocked card is greyed out and disabled.</param>
/// <param name="Button">The card's button: "CHOOSE", the Salvage needed (e.g. "NEED 30 ◈"), or "ALL UPGRADED".</param>
/// <param name="Tokens">What the choice changes, in the summary line's order; empty for a choice changing nothing.</param>
internal sealed record ShrineChoiceModel(
    int Index,
    string Label,
    bool CanChoose,
    string Button,
    IReadOnlyList<ShrineTokenModel> Tokens);
