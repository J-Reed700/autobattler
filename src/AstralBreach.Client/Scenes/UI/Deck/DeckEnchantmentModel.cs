namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The enchantment a deck card carries.</summary>
/// <param name="Name">Its name in capitals.</param>
/// <param name="Description">Its description, with its glossary terms; null when it has none.</param>
internal sealed record DeckEnchantmentModel(string Name, string? Description);
