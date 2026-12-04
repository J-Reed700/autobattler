namespace AstralBreach.Domain.Content;

/// <summary>What a relic changes about the run outside battle; the default changes nothing.</summary>
/// <param name="ShopDiscountPercent">The share, from 0 to 1, taken off the Void Market's prices.</param>
/// <param name="UpgradeDraftedUnits">Whether the Unit and Banner cards the player drafts join the deck upgraded.</param>
public readonly record struct RelicRunModifiers(double ShopDiscountPercent = 0.0, bool UpgradeDraftedUnits = false);
