using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The wardrobe tab: what the commander wears in each slot, and each slot's shelf of cosmetics.</summary>
/// <param name="Commander">The commander the wardrobe dresses.</param>
/// <param name="Title">The tab's heading, with the commander's name.</param>
/// <param name="HasNewUnlocks">Whether any cosmetics were newly unlocked during the current run.</param>
/// <param name="Worn">What the commander wears in each slot.</param>
/// <param name="Shelves">Each slot's cosmetics, a slot to a shelf.</param>
internal sealed record WardrobePageModel(
    CommanderDefId Commander,
    string Title,
    bool HasNewUnlocks,
    IReadOnlyList<WornCellModel> Worn,
    IReadOnlyList<WardrobeShelfModel> Shelves);
