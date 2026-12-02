namespace AstralBreach.Application.Snapshots;

/// <summary>A price the Void Market asks, in Salvage, and whether the run's Salvage covers it.</summary>
public sealed record ShopPriceSnapshot(int Amount, bool IsAffordable);
