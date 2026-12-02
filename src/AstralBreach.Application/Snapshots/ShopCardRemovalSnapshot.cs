namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The Void Market's card purge: its price, whether this visit has used it, and whether the deck is above its minimum
/// size, so it has a card to lose.
/// </summary>
public sealed record ShopCardRemovalSnapshot(ShopPriceSnapshot Price, bool Used, bool DeckCanLoseCard);
