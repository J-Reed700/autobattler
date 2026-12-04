using AstralBreach.Client.Scenes.UI.Parts;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>One slot's shelf of cosmetics.</summary>
/// <param name="Header">The shelf's heading, with how many of its cosmetics are unlocked.</param>
/// <param name="Trophies">The slot's cosmetics, in the wardrobe's order.</param>
internal sealed record WardrobeShelfModel(string Header, IReadOnlyList<CosmeticCardModel> Trophies);
