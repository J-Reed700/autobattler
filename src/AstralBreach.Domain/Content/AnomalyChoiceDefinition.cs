namespace AstralBreach.Domain.Content;

/// <summary>
/// One choice an anomaly offers: what it is called, what it says once taken, and what it changes about the run's
/// resources, deck and loadout. The default of each change changes nothing.
/// </summary>
/// <param name="Label">What the choice is called.</param>
/// <param name="ResultText">What the choice says once taken.</param>
/// <param name="Resources">What the choice changes about the run's HP and Salvage.</param>
/// <param name="Deck">What the choice changes about the run's deck.</param>
/// <param name="Loadout">What the choice adds to the run's relics and stash.</param>
public sealed record AnomalyChoiceDefinition(
    string Label,
    string ResultText,
    AnomalyResourceChange Resources = default,
    AnomalyDeckChange Deck = default,
    AnomalyLoadoutChange Loadout = default);
