using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>One module in the stash: the item and its place there, since the stash can hold an item more than once.</summary>
/// <param name="Item">The module's item.</param>
/// <param name="Index">The module's place in the stash.</param>
internal readonly record struct StashPick(ItemDefId Item, int Index);
