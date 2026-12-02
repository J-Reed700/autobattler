namespace AstralBreach.Client.Presentation;

/// <summary>A top bar's deck button.</summary>
/// <param name="Text">The deck's size, and the gear waiting in the stash when there is any, e.g. "DECK (14 · 2 GEAR)".</param>
/// <param name="HasGear">Whether gear waits in the stash, which lights the button in brass.</param>
/// <param name="Tooltip">What the button opens, and how much gear waits in the stash.</param>
public sealed record DeckButtonReading(string Text, bool HasGear, string Tooltip);
