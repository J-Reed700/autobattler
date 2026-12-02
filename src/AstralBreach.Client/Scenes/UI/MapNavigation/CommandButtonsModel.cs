namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's mode and deck buttons.</summary>
/// <param name="Mode">The battle mode the run plays, e.g. "MODE: CLASH".</param>
/// <param name="Deck">The deck's size, and the gear waiting in the stash when there is any, e.g. "DECK (14 · 2 GEAR)".</param>
/// <param name="DeckHasGear">Whether gear waits in the stash, which lights the deck button in brass.</param>
/// <param name="DeckTooltip">What the deck button opens, and how much gear waits in the stash.</param>
internal sealed record CommandButtonsModel(string Mode, string Deck, bool DeckHasGear, string DeckTooltip);
