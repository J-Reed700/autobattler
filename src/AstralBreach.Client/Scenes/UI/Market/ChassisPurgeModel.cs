namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The Chassis Purge: its tray's status and toggle, and the deck its picker lists.</summary>
/// <param name="Status">The tray's status line.</param>
/// <param name="Toggle">The label of the toggle that opens the picker.</param>
/// <param name="ToggleEnabled">Whether the toggle can be pressed.</param>
/// <param name="Used">Whether this market's purge is used, which keeps the picker shut.</param>
/// <param name="Deck">Every deck card, as the picker lists them.</param>
internal sealed record ChassisPurgeModel(
    string Status,
    string Toggle,
    bool ToggleEnabled,
    bool Used,
    IReadOnlyList<PurgeDeckCardModel> Deck);
