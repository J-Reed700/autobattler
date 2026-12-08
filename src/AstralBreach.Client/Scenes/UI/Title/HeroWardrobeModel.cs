using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What the hero wardrobe shows the selected commander.</summary>
/// <param name="Commander">The commander being customized.</param>
/// <param name="Subtitle">Who is being dressed, the slots they fill, and the trophies unlocked.</param>
/// <param name="Slots">A shelf for each cosmetic slot, in slot order.</param>
internal sealed record HeroWardrobeModel(CommanderDefId Commander, string Subtitle, IReadOnlyList<WardrobeSlotModel> Slots);
