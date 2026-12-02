using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's mode and deck buttons.</summary>
/// <param name="Mode">The battle mode the run plays, e.g. "MODE: CLASH".</param>
/// <param name="Deck">The deck button.</param>
internal sealed record CommandButtonsModel(string Mode, DeckButtonReading Deck);
