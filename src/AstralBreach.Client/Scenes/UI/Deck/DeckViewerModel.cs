namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>What the deck viewer shows around its open tab's page.</summary>
/// <param name="Summary">The header's counts of the deck, the stash and the relics.</param>
/// <param name="InBattle">Whether a battle is under way, which the header notes since gear changes wait for the next one.</param>
/// <param name="Tabs">The tabs' labels and which one is open.</param>
/// <param name="Filters">The deck tab's filter chips.</param>
/// <param name="ArmedReadout">The armed module's name and description; null when no module is armed.</param>
internal sealed record DeckViewerModel(
    DeckSummaryModel Summary,
    bool InBattle,
    ManifestTabsModel Tabs,
    FilterBarModel Filters,
    string? ArmedReadout);
