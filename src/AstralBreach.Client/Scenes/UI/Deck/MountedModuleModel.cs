using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>An item a card or the commander carries, whose button unequips it.</summary>
/// <param name="Item">The item.</param>
/// <param name="Label">The button's label, e.g. "⚙ Servo Plating  [×]".</param>
/// <param name="Tooltip">The button's tooltip: the item's name, rarity and description.</param>
internal sealed record MountedModuleModel(ItemDefId Item, string Label, string Tooltip);
