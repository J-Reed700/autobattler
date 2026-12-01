namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The tabs' labels, each with its count, and the open tab.</summary>
/// <param name="Open">The open tab.</param>
/// <param name="Deck">The deck tab's label, e.g. "DECK (12)".</param>
/// <param name="Armory">The armory tab's label, with the stash's count.</param>
/// <param name="Relics">The relics tab's label, with the relics' count.</param>
/// <param name="Wardrobe">The wardrobe tab's label, with the cosmetics unlocked out of all of them.</param>
internal sealed record ManifestTabsModel(ManifestTab Open, string Deck, string Armory, string Relics, string Wardrobe);
