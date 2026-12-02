using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The armed module, offered to a card or the commander with a free slot.</summary>
/// <param name="Item">The armed module's item.</param>
/// <param name="Tooltip">The button's tooltip: what it equips onto whom.</param>
internal sealed record MountOfferModel(ItemDefId Item, string Tooltip);
